using System;
using System.IO;
using System.Net;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Text.RegularExpressions;
using System.Collections.Generic;
partial class LoliTool {
 public class BuildInfo{
 public string filename{get;set;} public string url{get;set;} public string download{get;set;} public string sha256{get;set;} public long size{get;set;}
 public override string ToString(){return filename+"     ·     "+(size/1048576)+" МБ";}
 }
 public class Nightly{public BuildInfo[] files{get;set;}}
 public class Cr{public BuildInfo[] response{get;set;}}


 class Http:WebClient{
 public Http(){Encoding=Encoding.UTF8;Headers["User-Agent"]="LoliTool/3.0";}
 protected override WebRequest GetWebRequest(Uri uri){var r=base.GetWebRequest(uri);r.Timeout=18000;return r;}
 }
 static async Task<T> Json<T>(string addr){
 using(var h=new Http())return new JavaScriptSerializer().Deserialize<T>(await h.DownloadStringTaskAsync(addr));
 }
 static string Family(string device){
 switch(device){case "curtana":case "joyeuse":case "excalibur":case "gram":return "miatoll";default:return device;}
 }
 static async Task<List<BuildInfo>> Fetch(string code,bool lineage){
 var list=new List<BuildInfo>();
 try{
 if(lineage){
 var data=await Json<Nightly[]>("https://download.lineageos.org/api/v2/devices/"+code+"/builds");
 foreach(var release in data)foreach(var f in release.files)if(f.filename.EndsWith("-signed.zip")&&list.Count<3)list.Add(f);
 }else{
 var data=await Json<Cr>("https://raw.githubusercontent.com/crdroidandroid/android_vendor_crDroidOTA/HEAD/"+code+".json");
 foreach(var f in data.response){f.url=f.download;
 if(f.url!=null&&f.url.StartsWith("https://sourceforge.net/projects/crdroid/files/"))f.url=f.url.Replace("https://sourceforge.net/projects/crdroid/files/","https://downloads.sourceforge.net/project/crdroid/");
 if(f.url!=null&&f.url.EndsWith("/download"))f.url=f.url.Substring(0,f.url.Length-9);
 list.Add(f);}
 }
 }catch(WebException e){var resp=e.Response as HttpWebResponse;if(resp==null||resp.StatusCode!=HttpStatusCode.NotFound)throw;}
 list.RemoveAll(f=> (f.filename??"").IndexOf("-"+code+"-",StringComparison.OrdinalIgnoreCase)<0 ||!Regex.IsMatch(f.filename??"",@"^[\w.-]+\.zip$")||!Regex.IsMatch(f.sha256??"","^[0-9a-fA-F]{64}$")||!(f.url??"").StartsWith("https://"));
 return list;
 }
 Picker builds=new Picker();
 Label catalog;
 string deviceCode="";
 int generation;
 void ClearCatalog(){
 generation++;deviceCode="";if(builds.SelectedItem!=null){url.Clear();hash.Clear();}builds.Items.Clear();catalog.Text="Выберите ZIP на ПК или вставьте HTTPS-ссылку.";
 }
 async Task Lookup(){
 if(training||!AllowAdvanced())return;int id;
 if(!Regex.IsMatch(deviceCode,@"^[A-Za-z0-9_-]+$")){catalog.Text="Для поиска подключите телефон.";return;}
 builds.Items.Clear();url.Clear();hash.Clear();id=++generation;
 string family=Family(deviceCode);
 catalog.Text="Ищем сборки для "+family+"…";
 var jobs=new[]{Fetch(family,true),Fetch(family,false)};
 int errors=0;
 foreach(var task in jobs){
 try{var data=await task;if(id==generation&&!IsDisposed)foreach(var item in data)builds.Items.Add(item);}
 catch{errors++;}
 }
 if(id!=generation||IsDisposed)return;
 catalog.Text=deviceCode+(deviceCode==family?"":" / "+family)+"   ·   Сборок найдено: "+builds.Items.Count+(errors>0?"   ·   Недоступно каталогов: "+errors:"");
 if(builds.Items.Count>0)builds.SelectedIndex=0;else if(errors==0)catalog.Text=family+"   ·   Сборок нет. Можно вставить свою ссылку ниже.";
 }
 void CatalogUI(Control p){
 L(p,"Своя прошивка",0,0,324,52,22,true);if(!training)HelpLink(p);
 Drop(builds,p,0,61,576);
 B(p,"Найти по модели",588,61,202,async delegate{await Lookup();});
 catalog=L(p,"Выберите ZIP на ПК или вставьте HTTPS-ссылку.",0,104,790,30);
 url=Field(p,144,607);
 B(p,"Выбрать ZIP",619,145,171,delegate{using(var d=new OpenFileDialog{Filter="Прошивка ZIP|*.zip"})if(d.ShowDialog()==DialogResult.OK){url.Text=d.FileName;hash.Clear();}});
 L(p,"SHA-256 от разработчика    /    необязательно для своих файлов",0,191,790,30);
 hash=Field(p,225,790);
 bool filling=false;
 builds.SelectedIndexChanged+=delegate{if(training)return;var f=builds.SelectedItem as BuildInfo;if(f!=null){filling=true;url.Text=f.url;hash.Text=f.sha256;filling=false;}hash.ReadOnly=f!=null;};
 url.TextChanged+=delegate{if(training)return;if(!filling){generation++;builds.SelectedIndex=-1;hash.Clear();catalog.Text="Свой файл    /    ZIP или прямая HTTPS-ссылка";}};
 B(p,"Скачать ZIP",0,282,164,async delegate{await Download();},true);
 B(p,"Проверить ZIP",176,282,174,async delegate{await Local(false,false);});
 B(p,"На телефон",362,282,167,async delegate{await Local(false,true);});
 B(p,"Отмена",541,282,113,delegate{if(client!=null)client.CancelAsync();});
 Put(p,bar,669,296,121,13);
 progress=L(p,"«На телефон» копирует локальный ZIP в Download. Установка прошивки не запускается.",0,334,790,99);
 }
}



