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
 async Task Root(){
 if(busy||!AllowAdvanced())return;
 busy=true;devices.Enabled=false;
 
 try{
 var target=Target();
 {
 if(await Exec(target+"shell getprop ro.debuggable")!="1")throw new Exception("Эта сборка не разрешает adb root. Для постоянного root потребуется образ вашей сборки.");
 if(MessageBox.Show("Перезапустить ADB с правами root на "+Serial()+"? После работы отключите через adb unroot.","ADB root",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
 rootNote.Text=await Exec(target+"root");
 for(int i=0;i<8;i++){await Task.Delay(900);try{if((await Exec(target+"shell id")).StartsWith("uid=0(")){rootNote.Text="Подтверждён uid=0. Используйте Android shell. Для возврата обычных прав выполните adb unroot в консоли ADB.";return;}}catch{}}
 throw new Exception("Не удалось подтвердить root. "+rootNote.Text);
 }
 }catch(Exception e){rootNote.Text=e.Message;}finally{devices.Enabled=true;busy=false;} }  static List<string> Parse(string source){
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
 if(!enableLps.Checked||busy||!AllowAdvanced())return;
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



