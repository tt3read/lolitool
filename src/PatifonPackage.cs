using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Drawing;
using System.Windows.Forms;
partial class LoliTool{
 const int MaxPackage=128*1024*1024;
 static readonly UTF8Encoding StrictText=new UTF8Encoding(false,true);
 Dictionary<string,byte[]> assets=new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase);
 bool packaged;
 Label packageLabel;
 static bool MediaName(string name){
 return Regex.IsMatch(name,@"\A[\p{L}\p{N}_-][\p{L}\p{N}_. -]{0,110}\.(?:wav|mp3|mp4)\z",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant)&&!name.Contains("..");
 }
 static bool HasMedia(string s){return s.StartsWith("VIDEO ")||s.StartsWith("STARTSOUND ")||s.StartsWith("VIDEOCORDINATE ");}
 static bool Extra(string s){
 if(s.Length>500||Regex.IsMatch(s,@"[\p{Cc}\p{Cf}\p{Zl}\p{Zp}]"))return false;
 if(s.StartsWith("VIDEO ")||s.StartsWith("STARTSOUND ")){
 string name=s.Substring(s.IndexOf(' ')+1);
 return MediaName(name)&&s.StartsWith("VIDEO ")==name.EndsWith(".mp4",StringComparison.OrdinalIgnoreCase);
 }
 if(s.StartsWith("VIDEOCORDINATE ")){VideoArea(s);return true;}
 if(s.StartsWith("SHELL ")||s.StartsWith("ROOT "))return true;
 if(s.StartsWith("ADB "))return Regex.IsMatch(s,@"\AADB (?:devices(?: -l)?|version|help|get-state|get-serialno|get-devpath|reboot(?: recovery| bootloader)?|unroot|shell .+|logcat -d)\z");
 return false;
 }
 static Rectangle VideoArea(string s){
 var a=s.Split(' ');
 if(a.Length!=5||!Regex.IsMatch(s,@"\AVIDEOCORDINATE(?: [0-9]{1,4}){4}\z"))throw new Exception("Формат: VIDEOCORDINATE X Y ширина высота");
 var r=new Rectangle(int.Parse(a[1]),int.Parse(a[2]),int.Parse(a[3]),int.Parse(a[4]));
 if(r.Width<16||r.Height<16||r.Width>8192||r.Height>8192)throw new Exception("Размер видео — от 16 до 8192 пикселей.");
 return r;
 }
 static void CheckAssets(List<string> steps,bool isPackage,Dictionary<string,byte[]> media){
 foreach(var s in steps){
 if(!HasMedia(s))continue;
 if(!isPackage)throw new Exception("Медиа работают только в .PSZ. Нажмите «В пакет» и добавьте файлы.");
 if(!s.StartsWith("VIDEOCORDINATE ")&&!media.ContainsKey(s.Substring(s.IndexOf(' ')+1)))throw new Exception("Нет файла в PSZ: "+s);
 }}
 static byte[] ReadEntry(ZipArchiveEntry entry,int limit){
 if(entry.Length<1||entry.Length>limit)throw new Exception("Пустой или слишком большой файл.");
 byte[] data=new byte[(int)entry.Length];int pos=0;
 using(var source=entry.Open()){
 while(pos<data.Length){int n=source.Read(data,pos,data.Length-pos);if(n==0)throw new InvalidDataException();pos+=n;}
 if(source.ReadByte()!=-1)throw new InvalidDataException();}
 return data;
 }
 static string ReadPack(string path,out Dictionary<string,byte[]> media){
 media=new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase);
 if(new FileInfo(path).Length>MaxPackage+1048576)throw new Exception("Размер PSZ превышает лимит.");
 string source=null;int left=MaxPackage;
 using(var z=ZipFile.OpenRead(path)){
 if(z.Entries.Count>33)throw new Exception("Лимит — 32 медиафайла.");
 foreach(var e in z.Entries){
 if(e.FullName.Equals("script.LPS",StringComparison.OrdinalIgnoreCase)){
 if(source!=null)throw new InvalidDataException("Два сценария в архиве.");
 source=StrictText.GetString(ReadEntry(e,32768)).TrimStart('\uFEFF');continue;
 }
 if(!MediaName(e.FullName)||media.ContainsKey(e.FullName))throw new InvalidDataException("Недопустимый путь, тип или повтор имени в PSZ.");
 byte[] bytes=ReadEntry(e,left);left-=bytes.Length;media.Add(e.FullName,bytes);
 }}
 if(source==null)throw new InvalidDataException("Нужен script.LPS в корне PSZ.");
 CheckAssets(Parse(source),true,media);return source;
 }
 static void WritePack(string path,string source,Dictionary<string,byte[]> media){
 CheckAssets(Parse(source),true,media);
 if(StrictText.GetByteCount(source)>32768)throw new Exception("Лимит сценария — 32 КБ.");
 string tmp=path+"."+Guid.NewGuid().ToString("N")+".part";
 try{
 using(var z=ZipFile.Open(tmp,ZipArchiveMode.Create)){
 using(var w=new StreamWriter(z.CreateEntry("script.LPS").Open(),StrictText))w.Write(source);
 foreach(var kv in media)using(var st=z.CreateEntry(kv.Key,CompressionLevel.NoCompression).Open())st.Write(kv.Value,0,kv.Value.Length);
 }
 if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
 }finally{if(File.Exists(tmp))File.Delete(tmp);}
 }
 void PackStatus(){packageLabel.Text=packaged?"PSZ   /   сценарий + "+assets.Count+" медиа     •     "+string.Join(", ",assets.Keys):"LPS   /   Для видео и звука соберите пакет .PSZ";}
 void LoadScript(){
 if(playing)return;
 using(var d=new OpenFileDialog{Filter="Патифон|*.lps;*.psz"})if(d.ShowDialog()==DialogResult.OK)try{
 bool pack=Path.GetExtension(d.FileName).Equals(".psz",StringComparison.OrdinalIgnoreCase);
 var next=new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase);
 if(!pack&&new FileInfo(d.FileName).Length>32768)throw new Exception("Лимит сценария — 32 КБ.");
 var source=pack?ReadPack(d.FileName,out next):File.ReadAllText(d.FileName,StrictText);
 StopMedia();script.Text=source.Replace("\r","").Replace("\n","\r\n");assets=next;packaged=pack;PackStatus();lpsNote.Text="Открыт "+Path.GetFileName(d.FileName)+". Проверьте команды перед запуском.";
 }catch(Exception e){lpsNote.Text=e.Message;}
 }
 void SaveScript(bool add){
 if(playing)return;
 try{
 var files=new Dictionary<string,byte[]>(assets,StringComparer.OrdinalIgnoreCase);
 if(add&&(Parse(script.Text).Exists(HasMedia)||assets.Count>0)){
 using(var open=new OpenFileDialog{Multiselect=true,Title="Выберите все MP4, WAV и MP3 для нового PSZ",Filter="Медиа|*.mp4;*.mp3;*.wav"}){
 if(open.ShowDialog()!=DialogResult.OK)return;
 files.Clear();long left=MaxPackage;
 foreach(string path in open.FileNames){
 string name=Path.GetFileName(path);long size=new FileInfo(path).Length;
 if(size<1||size>left||files.Count>=32||!MediaName(name)||files.ContainsKey(name))throw new Exception("До 32 файлов, всего до 128 МБ. Проверьте имена и размеры.");
 files.Add(name,File.ReadAllBytes(path));left-=size;
 }
 }}
 bool pack=add||packaged;var steps=Parse(script.Text);CheckAssets(steps,pack,files);
 if(StrictText.GetByteCount(script.Text)>32768)throw new Exception("Лимит сценария — 32 КБ.");
 using(var d=new SaveFileDialog{Filter=pack?"Patifon Server Zip|*.psz":"LoliTool Patifon Script|*.lps",FileName=pack?"Patifon.PSZ":"script.LPS"}){
 if(d.ShowDialog()!=DialogResult.OK)return;
 if(!d.FileName.EndsWith(pack?".psz":".lps",StringComparison.OrdinalIgnoreCase))throw new Exception("Проверьте расширение файла.");
 if(pack)WritePack(d.FileName,script.Text,files);else File.WriteAllText(d.FileName,script.Text,StrictText);
 packaged=pack;assets=files;PackStatus();lpsNote.Text="Сохранено: "+Path.GetFileName(d.FileName)+(pack?"   •   Друзьям достаточно отправить этот .PSZ.":"");
 }
 }catch(Exception e){lpsNote.Text=e.Message;}
 }
}



