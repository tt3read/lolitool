using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Net;
using System.Security.Cryptography;
using System.Collections.Generic;

partial class LoliTool:Form {
 internal static Color bg=Color.FromArgb(0,0,0),card=Color.FromArgb(26,26,32),accent=Color.FromArgb(255,60,78),muted=Color.FromArgb(169,170,184);
 Panel body=new Panel(); readonly Panel[] pages=new Panel[6];
 List<Button> tabs=new List<Button>();
 Label status,info,progress;
 Picker devices=new Picker(),mode=new Picker();
 TextBox log,cmd,url,hash;
 ProgressBar bar=new ProgressBar();
 string adb="",config=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"LoliTool","adb.txt");
 Process active;
 WebClient client;
 bool busy;
 static Font F(float size,bool bold=false){return new Font(size>=16?"Bahnschrift":bold?"Segoe UI Semibold":"Segoe UI",size>=16?size:size+0.5f,size>=16?FontStyle.Bold:FontStyle.Regular);}
 T Put<T>(Control parent,T c,int x,int y,int w,int h) where T:Control{
 c.SetBounds(x,y,(parent.Parent==body?Math.Min(w,790-x):w),h);parent.Controls.Add(c);return c;
 }
 Label L(Control p,string s,int x,int y,int w,int h,float size=10,bool bold=false){
 return Put(p,new Label{Text=s,Font=F(size,bold),ForeColor=bold?Color.White:muted,TextAlign=ContentAlignment.MiddleLeft},x,y,w,h);
 }
 Button B(Control p,string s,int x,int y,int w,EventHandler click,bool primary=false){
 Button b=Put(p,new Tile{Text=s,FlatStyle=FlatStyle.Flat,BackColor=primary?accent:card,ForeColor=primary?bg:Color.White,Font=F(10,true),Cursor=Cursors.Hand},x,y,w,40);
 b.FlatAppearance.BorderSize=0;if(primary)primaries.Add(b);if(!training)b.Click+=click;else b.Click+=delegate{PracticeClick(b);};return b;
 }
 TextBox Tbox(Control p,int y,int width){
 return Put(p,new TextBox{Font=new Font("Consolas",12),BackColor=card,ForeColor=Color.White,BorderStyle=BorderStyle.FixedSingle},0,y,width,30);
 }
 void Drop(Picker c,Control p,int x,int y,int w){c.BackColor=card;c.ForeColor=Color.White;c.Font=F(10.5f,true);c.placeholder=c==devices?"Выберите устройство":"Выберите сборку";Put(p,c,x,y,w,40);} void Open(string s){try{Process.Start(new ProcessStartInfo(s){UseShellExecute=true});}catch(Exception e){MessageBox.Show(e.Message);}}
 Candy art,home;
 Label model;
 int current=0;
 List<Button> primaries=new List<Button>();
 string prefs=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"LoliTool","style.txt");
 CheckBox animate,skip;
 Slider density,speed;
 void StyleAll(bool save){
 foreach(var b in primaries)b.BackColor=accent;
 model.ForeColor=accent;
 foreach(Candy c in new[]{art,home}){
 c.ink=accent;c.density=density.Value;c.speed=speed.Value;c.motion=animate.Checked;c.Build();}
 Page(current);body.Invalidate(true);
 if(save)try{Directory.CreateDirectory(Path.GetDirectoryName(prefs));File.WriteAllLines(prefs,new[]{accent.ToArgb().ToString(),density.Value.ToString(),speed.Value.ToString(),animate.Checked.ToString(),skip.Checked.ToString(),enableLps.Checked.ToString()});}catch(Exception e){MessageBox.Show(e.Message);}
 }
 void Page(int n){
 if(!training&&(n==1||n==2||n==5)&&!AllowAdvanced())return; if(n<0||n>=pages.Length||pages[n]==null)return; body.SuspendLayout(); current=n;
 for(int i=0;i<tabs.Count;i++){pages[i].Visible=i==n;tabs[i].ForeColor=i==n?accent:muted;tabs[i].BackColor=i==n?card:bg;((Tile)tabs[i]).selected=i==n;tabs[i].Invalidate();} pages[n].BringToFront();body.ResumeLayout(true);if(Visible){body.Refresh();foreach(var tab in tabs)tab.Update();}
 }
 LoliTool(bool practice=false){training=practice;
 Text="LoliTool 3.1 Beta 6";BackColor=bg;Font=F(10);ClientSize=new Size(1180,680);FormBorderStyle=FormBorderStyle.None;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
 L(this,"lolitool",32,15,190,57,24,true).Font=new Font("Bahnschrift",27,FontStyle.Bold);
 L(this,"3.1 β6",198,26,95,38,10,true);
 Put(this,new Panel{BackColor=Color.FromArgb(42,42,45)},309,0,1,680);
 Put(this,new Panel{BackColor=Color.FromArgb(42,42,45)},310,590,870,1);
 model=L(this,"Нет устройства",10,95,289,41,15,true);model.TextAlign=ContentAlignment.MiddleCenter;
 art=Put(this,new Candy(false,accent),5,143,298,373);
 B(this,"Обновить список",27,590,255,async delegate{await Scan();});
 Drop(devices,this,27,539,255);
 safetyBadge=L(this,training?"●    ТРЕНАЖЁР":"●    ANDROID",348,28,170,34,10,true);safetyBadge.ForeColor=training?accent:Color.FromArgb(153,154,166);
 status=L(this,"",514,22,526,46);
 Put(this,new Panel{BackColor=card},348,87,794,1);
 Put(this,body,348,127,824,450);
 string[] names={"Телефон","Прошивки","Root","Консоль","Настройки","Патифон"};
 string[] icons={"\uE8EA","\uE896","\uE785","\uE756","\uE713","\uE8D6"};
 for(int i=0;i<6;i++){int j=i;Button nav=B(this,names[i],326+167*i,601,162,delegate{Page(j);});
 nav.Height=66;nav.TextAlign=ContentAlignment.BottomCenter;nav.Padding=new Padding(0,0,0,7);
 ((Tile)nav).icon=icons[j];
 tabs.Add(nav);pages[i]=Put(body,new Panel{Visible=false,Name=names[i]},0,0,824,450);}
 Control p=pages[0];
 Dashboard(p);if(training){CatalogUI(pages[1]);InitPractice();return;}
 devices.SelectedIndexChanged+=async delegate{ResetPhone();if(!busy){status.Text=devices.Text.EndsWith("  •  device")?"Подключено    /    "+Serial():"Проверьте подключение и разрешение отладки";if(devices.Text.EndsWith("  •  device"))await Details();else ConnectionHint();}};
 CatalogUI(pages[1]);RootUI(pages[2]);Patifon(pages[5]);
 p=pages[3];
 Terminal(p); p=pages[4];
 L(p,"Настройки",0,0,330,48,20,true); settingsLesson=B(p,"Урок прошивки",323,4,255,delegate{Lesson();},true); B(p,"Соглашение",594,4,196,delegate{Agreement();});
 L(p,"Цвет частиц и элементов управления",0,59,465,34);devMode=B(p,"mode super-dev   •   ВЫКЛ",513,53,277,delegate{ToggleDev();});
 int offset=0;
 foreach(Color col in new[]{Color.FromArgb(255,60,78),Color.FromArgb(255,133,190),Color.FromArgb(184,148,255),Color.FromArgb(103,201,255),Color.FromArgb(108,235,191),Color.White}){
 Color choice=col;Button sw=B(p,"",offset,101,64,delegate{accent=choice;StyleAll(true);});sw.BackColor=choice;offset+=74;}
 B(p,"Свой цвет…",456,101,155,delegate{using(var dlg=new ColorDialog{FullOpen=true,Color=accent})if(dlg.ShowDialog()==DialogResult.OK){if(dlg.Color.GetBrightness()<.36f){MessageBox.Show("Выберите более светлый оттенок для чёрного фона.");return;}accent=dlg.Color;StyleAll(true);}});
 L(p,"Плотность частиц",0,160,310,36);L(p,"Скорость движения",385,160,350,36);
 density=Put(p,new Slider{Minimum=35,Maximum=200,Value=105},0,208,334,44);
 speed=Put(p,new Slider{Minimum=40,Maximum=160,Value=100},385,208,334,44);
 animate=Put(p,new Switch{Text="Анимация и реакция на курсор",Checked=true,ForeColor=Color.White},0,267,340,36);
 skip=Put(p,new Switch{Text="Пропускать меню при запуске",ForeColor=Color.White},385,267,380,36);
 B(p,"Стартовое меню",0,335,212,delegate{StartScreen();},true);
 B(p,"Сбросить настройки",228,335,222,delegate{consentSerial="";UpdateProtection();accent=Color.FromArgb(255,60,78);density.Value=105;speed.Value=100;skip.Checked=false;enableLps.Checked=false;animate.Checked=true;StyleAll(true);});
 B(p,"Выбрать adb.exe",0,389,190,async delegate{
 if(busy)return;
 using(var d=new OpenFileDialog{Filter="Android Debug Bridge|adb.exe"}){
 if(d.ShowDialog()!=DialogResult.OK)return;
 adb=d.FileName;devices.Items.Clear();
 try{Directory.CreateDirectory(Path.GetDirectoryName(config));File.WriteAllText(config,adb);}catch(Exception ex){MessageBox.Show(ex.Message);}
 await Scan();}
 });
 B(p,"Platform-Tools ↗",205,389,207,delegate{Open("https://developer.android.com/tools/releases/platform-tools");});
 enableLps=Put(p,new Switch{Text="Включить Патифон (.LPS)",ForeColor=Color.White},483,335,300,40);
 B(p,"Вернуть встроенный ADB",427,389,270,async delegate{if(busy)return;if(!File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"platform-tools","adb.exe"))){MessageBox.Show("Поместите папку platform-tools рядом с LoliTool.exe или выберите adb.exe.");return;}adb=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"platform-tools","adb.exe");try{Directory.CreateDirectory(Path.GetDirectoryName(config));File.WriteAllText(config,adb);}catch(Exception e){MessageBox.Show(e.Message);}await Scan();});
 home=Put(this,new Candy(true,accent),0,0,1180,680);home.BringToFront();
 WindowControls(home);WindowControls(this);DragZone(this);DragZone(status);DragZone(home);foreach(Control item in Controls)if(item is Label&&item!=status)DragZone(item);home.BringToFront(); Button start=Welcome(); try{var lines=File.ReadAllLines(prefs);density.Value=int.Parse(lines[1]);speed.Value=int.Parse(lines[2]);animate.Checked=bool.Parse(lines[3]);skip.Checked=bool.Parse(lines[4]);accent=Color.FromArgb(int.Parse(lines[0]));enableLps.Checked=lines.Length>5&&lines[5]=="True";}catch{}
 density.Scroll+=delegate{StyleAll(true);};speed.Scroll+=delegate{StyleAll(true);};animate.CheckedChanged+=delegate{StyleAll(true);};skip.CheckedChanged+=delegate{StyleAll(true);};
 Navigation();enableLps.CheckedChanged+=delegate{Navigation();StyleAll(true);};StyleAll(false);home.Visible=!skip.Checked||!Accepted();art.Visible=skip.Checked&&Accepted();
 adb=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"platform-tools","adb.exe");
 try{if(File.Exists(config)&&File.Exists(File.ReadAllText(config)))adb=File.ReadAllText(config);}catch{}
 if(!File.Exists(adb))adb=File.Exists(@"C:\platform-tools\adb.exe")?@"C:\platform-tools\adb.exe":"";
 Shown+=async delegate{if(!skip.Checked||!Accepted()){StartScreen();start.Focus();}else await Scan();};
 FormClosing+=delegate(object o,FormClosingEventArgs e){if(installing||playing){cancelLps=true;e.Cancel=true;return;}if(client!=null){client.CancelAsync();e.Cancel=true;progress.Text="Отмена загрузки…";}else Stop();};
 }
 void Stop(){try{if(active!=null&&!active.HasExited)active.Kill();}catch{}}
 static string Q(string s){return "\""+Regex.Replace(s,"(\\\\*)\"",m=>m.Groups[1].Value+m.Value.Insert(m.Value.Length-1,"\\" )).ReplaceEnd()+"\"";}
 static string Shell(string s){return "'"+s.Replace("'","'\\''")+"'";}
 string Serial(){return devices.SelectedIndex<0?"":devices.Text.Split(' ')[0];}
 string Target(){if(Serial()==""||!devices.Text.EndsWith("  •  device"))throw new Exception("Выберите доступный телефон со статусом device.");return "-s "+Q(Serial())+" ";}
 async Task<string> Exec(string args,bool echo=false){
 if(training)throw new InvalidOperationException("Симуляция без ADB");if(adb=="")throw new Exception("Выберите adb.exe в настройках.");
 using(var proc=new Process()){
 proc.StartInfo=new ProcessStartInfo(adb,args){UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true,StandardOutputEncoding=Encoding.UTF8,StandardErrorEncoding=Encoding.UTF8};
 proc.Start();active=proc;proc.StandardInput.Close();
 try{
 var stdout=Read(proc.StandardOutput,echo);var stderr=Read(proc.StandardError,echo);
 await Task.WhenAll(stdout,stderr);await Task.Run(()=>proc.WaitForExit());
 if(proc.ExitCode!=0)throw new Exception("ADB завершился с кодом "+proc.ExitCode+(echo?"":" "+stderr.Result));
 return stdout.Result.Trim();
 }finally{active=null;}
 }}
 async Task<string> Read(StreamReader r,bool echo){
 var result=new StringBuilder();char[] buf=new char[4096];int n;
 while((n=await r.ReadAsync(buf,0,buf.Length))>0){string s=new string(buf,0,n);if(result.Length<65536)result.Append(s);if(echo){if(log.TextLength>160000)log.Clear();log.AppendText(s);log.SelectionStart=log.TextLength;log.ScrollToCaret();}}
 return result.ToString();
 }
 void ConnectionHint(){
 if(devices.SelectedIndex<0||devices.Text.EndsWith("  •  device"))return;
 string state=devices.Text.Substring(devices.Text.LastIndexOf(' ')+1);
 status.Text=Serial()+"    /    "+state;
 info.Text=state=="unauthorized"?"Разблокируйте телефон, разрешите отладку для этого ПК и обновите список.":state=="offline"?"Нет связи с телефоном. Проверьте USB-кабель и обновите список.":"Для обзора загрузите Android в обычном режиме и обновите список.";
 }
 async Task Scan(){
 if(busy||client!=null)return;busy=true;status.Text="Поиск устройств…";devices.Items.Clear();ResetPhone();
 try{
 foreach(string line in (await Exec("devices")).Split('\n')){
 var m=Regex.Match(line,@"^(\S+)\s+(device|unauthorized|offline|recovery|sideload)\s*$");
 if(m.Success)devices.Items.Add(m.Groups[1].Value+"  •  "+m.Groups[2].Value);}
 if(devices.Items.Count>0){devices.SelectedIndex=0;if(devices.Text.EndsWith("  •  device")){busy=false;await Details();}}
 status.Text=devices.Items.Count==0?"Ожидание подключения":devices.Text.EndsWith("  •  device")?"Подключено    /    "+Serial():"Проверьте состояние устройства";ConnectionHint();
 }catch(Exception e){status.Text=e.Message;}finally{busy=false;}
 }
 async Task Run(string s,int kind){
 if(busy||s=="")return;if(Restricted&&!Diagnostic(s,kind)){AllowAdvanced();log.AppendText("\r\nТолько диагностика ADB. Примеры: devices -l, shell getprop, shell dumpsys battery.\r\n");return;}
 string binary="su";if(kind==2)try{binary=SuName(su.Text);}catch(Exception e){MessageBox.Show(e.Message);return;}if(kind==2&&MessageBox.Show("Запустить через "+binary+" на "+Serial()+"?\n"+s,"Root",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
 busy=true;devices.Enabled=false;Page(3);status.Text="Выполнение команды…";
 try{
 string args=kind==1?Regex.Replace(s,@"^adb(?:\.exe)?\s+","",RegexOptions.IgnoreCase):"shell "+Q(kind==2?binary+" -c "+Shell(s):s);
 if(kind!=1||!Regex.IsMatch(args,@"^(devices|version|help|start-server|kill-server)(\s|$)"))args=Target()+args;
 log.AppendText("\r\n> adb "+args+"\r\n");
 string output=await Exec(args,true);
 status.Text=kind==2&&s=="id"?(Regex.IsMatch(output,@"\buid=0\b")?"Root-доступ подтверждён":"Root-доступ не подтверждён"):"Команда выполнена";
 }catch(Exception e){status.Text=e.Message;log.AppendText("\r\n"+e.Message+"\r\n");}finally{busy=false;devices.Enabled=true;}
 }
 async Task Download(){
 if(client!=null||busy||!AllowAdvanced())return;
 Uri u;string expected=hash.Text.Trim();
 if(!Uri.TryCreate(url.Text.Trim(),UriKind.Absolute,out u)||u.Scheme!="https"){progress.Text="Нужна прямая HTTPS-ссылка.";return;}
 if(builds.SelectedItem!=null)expected=((BuildInfo)builds.SelectedItem).sha256;if(expected!=""&&!Regex.IsMatch(expected,"^[0-9a-fA-F]{64}$")){progress.Text="SHA-256 должен содержать 64 шестнадцатеричных символа.";return;}
 using(var dlg=new SaveFileDialog{Filter="ZIP|*.zip",FileName=builds.SelectedItem!=null&&url.Text==((BuildInfo)builds.SelectedItem).url?((BuildInfo)builds.SelectedItem).filename:"rom.zip"}){
 if(dlg.ShowDialog()!=DialogResult.OK)return;
 string dest=dlg.FileName,tmp=dest+"."+Guid.NewGuid().ToString("N")+".part";
 devices.Enabled=false;client=new Http();bar.Value=0;progress.Text="Подключение…";
 client.DownloadProgressChanged+=delegate(object sender,DownloadProgressChangedEventArgs e){bar.Value=e.TotalBytesToReceive>0?(int)Math.Min(100,100.0*e.BytesReceived/e.TotalBytesToReceive):0;progress.Text=String.Format("Загружено {0:N1} МБ",e.BytesReceived/1048576.0);};
 try{
 await client.DownloadFileTaskAsync(u,tmp);
 progress.Text="Проверка ZIP и расчёт SHA-256…";
 string digest=await Task.Run(()=>Digest(tmp));
 if(expected!=""&&!digest.Equals(expected,StringComparison.OrdinalIgnoreCase))throw new Exception("SHA-256 не совпадает. Файл отклонён.");
 if(File.Exists(dest))File.Replace(tmp,dest,null);else File.Move(tmp,dest);
 if(url.Text.Trim()==u.OriginalString){url.Text=dest;hash.Text=expected;}bar.Value=100;progress.Text=(expected==""?"Сохранено без сверки с источником":"SHA-256 совпадает")+"\r\n"+digest;
 }catch(Exception e){bar.Value=0;progress.Text=e is OperationCanceledException?"Загрузка отменена":e.Message;}
 finally{client.Dispose();client=null;devices.Enabled=true;try{File.Delete(tmp);}catch{}}
 }}
 static string Digest(string f){
 using(var zip=System.IO.Compression.ZipFile.OpenRead(f)){if(zip.Entries.Count==0)throw new Exception("Пустой ZIP");}
 using(var stream=File.OpenRead(f))using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","").ToLowerInvariant();
 }
 [STAThread] static void Main(string[] args){ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;Application.EnableVisualStyles();Application.Run(new LoliTool(Array.IndexOf(args,"--tutorial")>=0));}
}
static class QuoteHelper{
 public static string ReplaceEnd(this string s){return Regex.Replace(s,@"\\+$",m=>m.Value+m.Value);}
}

















