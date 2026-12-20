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
 if(busy)return;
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
 if(s.StartsWith("BATTERY",StringComparison.Ordinal)&&!BatteryStep(s))throw new Exception("Строка "+line+" — используйте BATTERY 0–100 или BATTERY RESET.");
 if(!Extra(s)&&!BatteryStep(s)&&!Regex.IsMatch(s,@"^(HOME|PLAY|NEXT|PREV|PING|WAIT [0-9]{1,4}|NOTE [\p{L}\p{N} .,!?-]{1,72})$"))throw new Exception("Ошибка LPS в строке "+line);
 if(s.StartsWith("WAIT "))time+=int.Parse(s.Substring(5));
 steps.Add(s);if(steps.Count>40||time>30000)throw new Exception("Лимит — 40 действий и 30 секунд ожидания.");
 }
 if(steps.Count==0)throw new Exception("Сценарий пуст.");return steps;
 }
 static bool BatteryStep(string s){return Regex.IsMatch(s,@"\ABATTERY (?:RESET|100|[1-9]?[0-9])\z");}
 static string BatteryCommand(string s){
 if(!BatteryStep(s))throw new ArgumentException("Недопустимый процент заряда.");
 return s=="BATTERY RESET"?"dumpsys battery reset":"dumpsys battery set level "+s.Substring(8);
 }
 async Task<string> Battery(string target,string step){
 string output=await Exec(target+"shell "+Q(BatteryCommand(step)));
 if(output.Length!=0)throw new Exception("Ответ Android: "+output);
 string state=await Exec(target+"shell "+Q("dumpsys battery"));
 if(step=="BATTERY RESET"){
 if(Regex.IsMatch(state,"updates stopped",RegexOptions.IgnoreCase))throw new Exception("Android всё ещё показывает тестовое состояние.");
 return "Сброс выполнен. Android снова получает данные батареи.";
 }
 string value=step.Substring(8);
 if(!Regex.IsMatch(state,@"(?m)^\s*level:\s*"+value+@"\s*$"))throw new Exception("Уровень не подтверждён. Выполните BATTERY RESET.");
 return "Тестовый заряд "+value+" %. Чтобы вернуть реальные данные, нажмите «Сброс батареи».";
 }
 async Task ResetBattery(){
 if(busy)return;
 busy=true;devices.Enabled=false;
 try{
 var target=Target();
 if(MessageBox.Show("Сбросить тестовые параметры батареи на "+Serial()+" и вернуть данные устройства?","BATTERY RESET",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
 lpsNote.Text=await Battery(target,"BATTERY RESET");
 }catch(Exception e){lpsNote.Text=e.Message;}finally{devices.Enabled=true;busy=false;}
 }
 bool Review(string text,string title){
 using(var f=new Form{Text=title,StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,ClientSize=new Size(734,474),MaximizeBox=false,MinimizeBox=false,BackColor=bg}){
 L(f,title,18,8,701,46,16,true);
 var t=Put(f,new TextBox{ReadOnly=true,Multiline=true,BackColor=card,ForeColor=Color.White,Font=new Font("Consolas",11),ScrollBars=ScrollBars.Vertical,Text=text},20,65,694,285);
 L(f,"Проверьте все строки. Команды могут изменить или удалить данные телефона.",20,354,694,47);
 var cancel=B(f,"Отмена",20,414,164,delegate{f.DialogResult=DialogResult.Cancel;});f.CancelButton=cancel;
 var ok=B(f,"Выполнить",514,414,200,delegate{f.DialogResult=DialogResult.OK;});ok.BackColor=accent;ok.ForeColor=Color.Black;
 f.Shown+=delegate{cancel.Focus();};
 return f.ShowDialog(this)==DialogResult.OK;
 }}
 string DeviceArgs(string target,string s){
 if(s.StartsWith("ROOT "))return target+"shell "+Q(SuName(su.Text)+" -c "+Shell(s.Substring(5)));
 if(s.StartsWith("SHELL "))return target+"shell "+Q(s.Substring(6));
 if(s.StartsWith("ADB shell "))return target+"shell "+Q(s.Substring(10));
 if(s.StartsWith("ADB ")){
 var arg=s.Substring(4);
 return (Regex.IsMatch(arg,@"\A(?:version|help|devices(?: -l)?)\z")?"":target)+arg;
 }
 throw new Exception("Неизвестная команда");
 }
 async Task Play(){
 if(!enableLps.Checked||busy)return;
 busy=playing=true;devices.Enabled=false;cancelLps=false;
 try{
 var steps=Parse(script.Text);CheckAssets(steps,packaged,assets);bool phone=steps.Exists(line=>!HasMedia(line)&&!line.StartsWith("WAIT "));var target=phone?Target():"";if(steps.Exists(line=>line.StartsWith("VIDEO "))&&ScreenHandle()==IntPtr.Zero)throw new Exception("Для VIDEO запустите трансляцию.");
 string batteryResult="";string notice=steps.Exists(BatteryStep)?"\r\nЭто имитация. До BATTERY RESET уровень может не обновляться, даже после остановки сценария.":"";if(!Review(string.Join("\r\n",steps)+notice,"Патифон   /   "+(phone?Serial():"ПК")))return;
 StopMedia();area=new Rectangle(16,16,320,180); int i=0;
 foreach(string s in steps){
 if(cancelLps||!enableLps.Checked)break;
 lpsNote.Text=(++i)+" / "+steps.Count+"   "+s;
 if(s.StartsWith("WAIT ")){for(int n=int.Parse(s.Substring(5));n>0&&!cancelLps;n-=100)await Task.Delay(Math.Min(n,100));continue;}
 if(s.StartsWith("VIDEOCORDINATE ")){area=VideoArea(s);PlaceVideo();continue;}
 if(s.StartsWith("VIDEO ")){PlayVideo(s.Substring(6));continue;}
 if(s.StartsWith("STARTSOUND ")){PlaySound(s.Substring(11));continue;}
 if(s.StartsWith("SHELL ")||s.StartsWith("ROOT ")||s.StartsWith("ADB ")){
 string args=DeviceArgs(target,s);
 if(!Review("adb "+args,"Подтверждение   /   "+s.Split(' ')[0]+"   /   "+Serial())){cancelLps=true;break;}
 log.AppendText("\r\n> "+s+"\r\n");await Exec(args,true);continue;
 }
 if(BatteryStep(s)){batteryResult=await Battery(target,s);continue;}
 string action=s.StartsWith("NOTE ")?"cmd notification post -t LoliTool patifon "+Shell(s.Substring(5)):
 s=="PING"?"cmd vibrator_manager synced oneshot 180":"input keyevent "+(s=="PLAY"?"85":s=="NEXT"?"87":s=="PREV"?"88":"3");
 await Exec(target+"shell "+Q(action));await Task.Delay(180);
 }
 if(cancelLps)StopMedia();lpsNote.Text=(cancelLps?"Остановлено. ":"Сценарий завершён. ")+batteryResult;
 }catch(Exception e){StopMedia();lpsNote.Text=e.Message;}finally{playing=busy=false;devices.Enabled=true;}
 }
 void Patifon(Control p){
 L(p,"Патифон",0,0,400,54,24,true);B(p,"Пример заряда",422,7,169,delegate{script.AppendText((script.TextLength>0?"\r\n":"")+"BATTERY 100\r\nWAIT 5000\r\nBATTERY RESET");});B(p,"Сброс батареи",603,7,187,async delegate{await ResetBattery();});
 packageLabel=L(p,"",0,53,780,35,10);packageLabel.AutoEllipsis=true;PackStatus();
 script=Tbox(p,99,405);script.Multiline=true;script.Height=203;script.ScrollBars=ScrollBars.Vertical;
 string file=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"script.LPS");
 try{script.Text=File.ReadAllText(file).Replace("\r","").Replace("\n","\r\n");}catch{script.Text="NOTE Привет!";}
 L(p,"SHELL getprop ro.product.model\r\nADB get-state     /     ROOT id\r\nBATTERY 100     /     BATTERY RESET\r\nWAIT 500     /     NOTE Привет!\r\n\r\nМедиа в PSZ   •   на компьютере\r\nVIDEOCORDINATE 16 16 320 180\r\nVIDEO clip.mp4\r\nSTARTSOUND bell.wav",421,90,369,222,10);
 B(p,"Запустить",0,324,145,delegate{if(!playing)RunScript();},true);
 B(p,"Стоп",156,324,91,delegate{cancelLps=true;StopMedia();if(playing)Stop();});
 B(p,"Открыть",258,324,124,delegate{LoadScript();});
 B(p,"Сохранить",393,324,145,delegate{SaveScript(false);});
 B(p,"В пакет",549,324,110,delegate{SaveScript(true);});
 B(p,"Новый",670,324,120,delegate{if(playing)return;if(MessageBox.Show("Очистить редактор и список медиа?","Патифон",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;StopMedia();assets.Clear();packaged=false;PackStatus();script.Clear();});
 lpsNote=L(p,"«В пакет» сохраняет сценарий и выбранные файлы в .PSZ. Вывод команд — в консоли.",0,378,790,55);
 }
 async void RunScript(){script.ReadOnly=true;try{await Play();}finally{if(!IsDisposed)script.ReadOnly=false;}}
}

