using System;
using System.IO;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Drawing;
partial class LoliTool {
 CheckBox enableLps;
 bool cancelLps,playing,installing;
 TextBox script;
 Label rootNote,lpsNote;
 async Task Root(bool magisk){
 if(busy)return;
 busy=true;devices.Enabled=false;
 string apk=null;
 try{
 var target=Target();
 if(!magisk){
 if(await Exec(target+"shell getprop ro.debuggable")!="1")throw new Exception("Эта сборка не разрешает adb root. Для постоянного root потребуется образ вашей сборки и Magisk.");
 if(MessageBox.Show("Перезапустить ADB с правами root на "+Serial()+"? После работы отключите через adb unroot.","ADB root",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
 rootNote.Text=await Exec(target+"root");
 for(int i=0;i<8;i++){await Task.Delay(900);try{if((await Exec(target+"shell id")).StartsWith("uid=0(")){rootNote.Text="Подтверждён uid=0. Используйте Android shell. Для возврата обычных прав выполните adb unroot в консоли ADB.";return;}}catch{}}
 throw new Exception("Не удалось подтвердить root. "+rootNote.Text);
 }
 if(MessageBox.Show("Скачать стабильный APK из topjohnwu/Magisk, проверить SHA-256 и установить на "+Serial()+"? Это установит приложение для подготовки образа. Права root на этом этапе не выдаются.","Установка Magisk",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
 installing=true;
 rootNote.Text="Получаем стабильную версию Magisk…";
 var release=await Json<Release>("https://api.github.com/repos/topjohnwu/Magisk/releases/latest");
 var a=Array.Find(release.assets,x=>Regex.IsMatch(x.name,@"^Magisk-v[\d.]+\.apk$"));
 if(a==null||!Regex.IsMatch(a.digest??"","^sha256:[a-f0-9]{64}$")||!a.browser_download_url.StartsWith("https://github.com/topjohnwu/Magisk/releases/download/"))throw new Exception("Проверяемый релиз не найден.");
 apk=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N")+".apk");
 using(var h=new Http())await h.DownloadFileTaskAsync(a.browser_download_url,apk);
 if(await Task.Run(()=>Digest(apk))!=a.digest.Substring(7))throw new Exception("Ошибка SHA-256");
 rootNote.Text="Подтвердите установку на телефоне, если появится запрос.";
 if(!(await Exec(target+"install -r "+Q(apk))).Contains("Success"))throw new Exception("Установка не подтверждена.");
 rootNote.Text="Magisk установлен. Для постоянного root обработайте в Magisk образ именно этой сборки и следуйте инструкции для устройства.";
 }catch(Exception e){rootNote.Text=e.Message;}
 finally{installing=false;devices.Enabled=true;busy=false;if(apk!=null)try{File.Delete(apk);}catch{}}
 }
 void RootUI(Control p){
 L(p,"Root-доступ",0,0,700,54,24,true);
 L(p,"На отладочных сборках можно включить root для ADB. На заводских прошивках постоянный root требует подготовки загрузочного образа.",0,62,772,67,11);
 B(p,"Включить ADB root",0,149,207,async delegate{await Root(false);},true);
 B(p,"Установить Magisk",219,149,210,async delegate{await Root(true);});
 B(p,"Инструкция Magisk ↗",441,149,216,delegate{Open("https://topjohnwu.github.io/Magisk/install.html");});
 rootNote=L(p,"Перед изменением загрузочного образа создайте резервную копию. LoliTool не разблокирует загрузчик и не записывает разделы памяти.",0,217,790,114,11);
 rootNote.BackColor=card;rootNote.Padding=new Padding(20,0,20,0);
 B(p,"Проверить su",0,359,181,async delegate{await Run("id",2);});
 B(p,"Root-консоль",193,359,178,delegate{mode.SelectedIndex=2;Page(3);cmd.Focus();});
 }
 static List<string> Parse(string source){
 var steps=new List<string>();int time=0,line=0;
 foreach(string raw in source.Split('\n')){
 line++;string s=raw.Trim();if(s==""||s.StartsWith("#"))continue;
 if(!Regex.IsMatch(s,@"^(HOME|PLAY|NEXT|PREV|PING|WAIT [0-9]{1,4}|NOTE [\p{L}\p{N} .,!?-]{1,72})$"))throw new Exception("Ошибка LPS в строке "+line);
 if(s.StartsWith("WAIT "))time+=int.Parse(s.Substring(5));
 steps.Add(s);if(steps.Count>40||time>30000)throw new Exception("Лимит — 40 действий и 30 секунд ожидания.");
 }
 if(steps.Count==0)throw new Exception("Сценарий пуст.");return steps;
 }
 async Task Play(){
 if(!enableLps.Checked||busy)return;
 busy=playing=true;devices.Enabled=false;cancelLps=false;
 try{
 var steps=Parse(script.Text);var target=Target();
 if(MessageBox.Show("Выполнить на "+Serial()+"?\r\n\r\n"+string.Join("\r\n",steps),"Патифон  /  LPS",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
 int i=0;
 foreach(string s in steps){
 if(cancelLps||!enableLps.Checked)break;
 lpsNote.Text=(++i)+" / "+steps.Count+"   "+s;
 if(s.StartsWith("WAIT ")){for(int n=int.Parse(s.Substring(5));n>0&&!cancelLps;n-=100)await Task.Delay(Math.Min(n,100));continue;}
 string action=s.StartsWith("NOTE ")?"cmd notification post -t LoliTool patifon "+Shell(s.Substring(5)):
 s=="PING"?"cmd vibrator_manager synced oneshot 180":"input keyevent "+(s=="PLAY"?"85":s=="NEXT"?"87":s=="PREV"?"88":"3");
 await Exec(target+"shell "+Q(action));await Task.Delay(180);
 }
 lpsNote.Text=cancelLps?"Остановлено":"Команды отправлены";
 }catch(Exception e){lpsNote.Text=e.Message;}finally{playing=busy=false;devices.Enabled=true;}
 }
 void Patifon(Control p){
 L(p,"Патифон",0,0,700,54,24,true);
 L(p,"LoliTool Patifon Scripts    /    .LPS",0,53,780,35,11);
 script=Tbox(p,99,405);script.Multiline=true;script.Height=203;script.ScrollBars=ScrollBars.Vertical;
 string file=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"script.LPS");
 try{script.Text=File.ReadAllText(file).Replace("\r","").Replace("\n","\r\n");}catch{script.Text="NOTE Привет!";}
 L(p,"NOTE текст     Уведомление\r\nPING                Короткая вибрация\r\nWAIT 500         Пауза в миллисекундах\r\nPLAY                Воспроизведение или пауза\r\nNEXT / PREV   Переключение трека\r\nHOME              Домашний экран",428,98,362,202,10);
 B(p,"Запустить",0,324,152,async delegate{await Play();},true);
 B(p,"Стоп",164,324,100,delegate{cancelLps=true;});
 B(p,"Открыть .LPS",276,324,166,delegate{using(var d=new OpenFileDialog{Filter="LPS|*.lps"})if(d.ShowDialog()==DialogResult.OK)try{if(new FileInfo(d.FileName).Length>32768)throw new Exception("Слишком большой файл");script.Text=File.ReadAllText(d.FileName);}catch(Exception e){lpsNote.Text=e.Message;}});
 B(p,"Сохранить",454,324,156,delegate{using(var d=new SaveFileDialog{Filter="LPS|*.lps",FileName="script.LPS"})if(d.ShowDialog()==DialogResult.OK)try{Parse(script.Text);File.WriteAllText(d.FileName,script.Text);}catch(Exception e){lpsNote.Text=e.Message;}});
 lpsNote=L(p,"Некоторые эффекты зависят от версии Android и настроек уведомлений.",0,378,790,55);
 }
}
