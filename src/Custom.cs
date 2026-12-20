using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
partial class LoliTool{
 TextBox su,apk,apkSum;
 string settingsDir{get{return Path.GetDirectoryName(prefs);}}
 void HelpLink(Control p){
 var h=L(p,"нужна идея/программа? нажми чтобы узнать список!",335,8,454,38,9);
 h.TextAlign=ContentAlignment.MiddleRight;h.Cursor=Cursors.Hand;h.Font=new Font(h.Font,FontStyle.Underline);
 h.Click+=delegate{ShowGuide();};
 }
 string Guide(){
 string path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"safelymodule.md");
 if(File.Exists(path))return File.ReadAllText(path);
 using(var reader=new StreamReader(typeof(LoliTool).Assembly.GetManifestResourceStream("safelymodule.md")))return reader.ReadToEnd();
 }
 void ShowGuide(){
 using(var f=new Form{Text="safelymodule.md",BackColor=bg,ClientSize=new Size(710,589),StartPosition=FormStartPosition.CenterParent,MaximizeBox=false,FormBorderStyle=FormBorderStyle.None}){
 DragZone(f);DragZone(L(f,"safelymodule.md",20,10,490,48,17,true));B(f,"Закрыть",555,13,135,delegate{f.Close();});var t=Put(f,new RichTextBox{ReadOnly=true,DetectUrls=true,BackColor=card,ForeColor=Color.White,Font=F(11),BorderStyle=BorderStyle.None},20,69,670,500);
 try{t.Text=Guide();}catch(Exception e){t.Text=e.Message;}
 t.LinkClicked+=delegate(object o,LinkClickedEventArgs e){if(e.LinkText.StartsWith("https://",StringComparison.OrdinalIgnoreCase))Open(e.LinkText);};
 f.ShowDialog(this);}
 }
 static string SuName(string raw){
 string s=raw.Trim();
 if(!Regex.IsMatch(s,@"\A(?:[A-Za-z0-9_][A-Za-z0-9._-]*|(?:/[A-Za-z0-9_][A-Za-z0-9._-]*)+)\z"))throw new Exception("Укажите имя или абсолютный путь без параметров.");
 return s;
 }
 TextBox Field(Control p,int y,int width){
 var parent=Put(p,new Surface{BackColor=card},0,y,width,42);
 var field=Tbox(parent,10,width-28);field.Left=14;field.BorderStyle=BorderStyle.None;field.Font=new Font("Consolas",11);return field;
 }
 void RootUI(Control p){
 L(p,"Свой root",0,0,326,52,23,true);HelpLink(p);
 L(p,"Команда su на Android    /    имя или полный путь",0,57,750,26);
 su=Field(p,87,474);su.Text="su";
 try{su.Text=SuName(File.ReadAllText(Path.Combine(settingsDir,"su.txt")));}catch{}
 B(p,"Сохранить",486,88,142,delegate{try{string s=SuName(su.Text);Directory.CreateDirectory(settingsDir);File.WriteAllText(Path.Combine(settingsDir,"su.txt"),s);rootNote.Text="Сохранено для root-консоли и проверки прав. Команда применяется ко всем устройствам.";}catch(Exception e){rootNote.Text=e.Message;}});
 B(p,"Проверить su",640,88,150,async delegate{await Run("id",2);});
 L(p,"Менеджер root    /    локальный APK",0,137,740,26);
 apk=Field(p,167,610);apk.ReadOnly=true;
 B(p,"Выбрать APK",622,168,168,delegate{using(var d=new OpenFileDialog{Filter="Android APK|*.apk"})if(d.ShowDialog()==DialogResult.OK){apk.Text=d.FileName;apkSum.Clear();}});
 L(p,"SHA-256 от разработчика    /    необязательно",0,216,780,26);
 apkSum=Field(p,246,790);
 B(p,"Установить APK",0,304,194,async delegate{await Local(true,true);},true);
 B(p,"Root-консоль",206,304,178,delegate{mode.SelectedIndex=2;Page(3);cmd.Focus();});
 B(p,"Включить ADB root",396,304,203,async delegate{await Root();});
 rootNote=L(p,"Установка APK добавит менеджер. Для получения постоянного root могут понадобиться дополнительные действия. ADB root доступен на отладочных сборках.",0,351,790,84,10);
 }
 static async Task<string> ValidateFile(string path,string expected){
 if(!File.Exists(path))throw new Exception("Сначала выберите локальный файл.");
 if(expected!=""&&!Regex.IsMatch(expected,@"\A[0-9A-Fa-f]{64}\z"))throw new Exception("Проверьте длину и формат SHA-256.");
 var actual=await Task.Run(()=>Digest(path));
 if(expected!=""&&!actual.Equals(expected,StringComparison.OrdinalIgnoreCase))throw new Exception("SHA-256 не совпадает. Операция отменена.");
 return actual;
 }
 async Task Local(bool package,bool transfer){
 if(busy||client!=null||!AllowAdvanced())return;
 var label=package?rootNote:progress;
 busy=true;devices.Enabled=false;
 try{
 string path=(package?apk:url).Text.Trim(),expected=(package?apkSum:hash).Text.Trim();
 if(!path.EndsWith(package?".apk":".zip",StringComparison.OrdinalIgnoreCase)||!File.Exists(path))throw new Exception(package?"Выберите APK с компьютера.":"Выберите локальный ZIP.");
 string target=transfer?Target():"";
 label.Text="Проверка архива и расчёт SHA-256…";
 using(var guard=File.Open(path,FileMode.Open,FileAccess.Read,FileShare.Read)){
 string digest=await ValidateFile(path,expected);
 label.Text=(expected==""?"SHA-256 без сверки с источником":"SHA-256 совпадает")+"\r\n"+digest;
 if(!transfer)return;
 string dest="/sdcard/Download/LoliTool-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".zip";
 if(MessageBox.Show((package?"Установить APK на ":"Скопировать в "+dest+" на ")+Serial()+"?\r\n"+Path.GetFileName(path)+"\r\n"+label.Text,"LoliTool",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
 installing=true;label.Text=package?"Подтвердите установку на телефоне.":"Передача ZIP…";
 string output=await Exec(target+(package?"install -r "+Q(path):"push "+Q(path)+" "+Q(dest)));
 if(package&&!output.Contains("Success"))throw new Exception("Установка не подтверждена.");
 label.Text=package?"APK установлен. Проверьте права через su.":"Скопировано в "+dest+". Установка не запускалась.";
 }
 }catch(Exception e){label.Text=e.Message;}finally{installing=false;busy=false;devices.Enabled=true;}
 }
}


