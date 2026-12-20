using System;
using System.IO;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

partial class LoliTool {
 Button mirrorButton;
 Process mirror;
 int preset=1;bool controlPhone=true;
 static string MirrorArgs(string serial,int quality,bool control=true){
 if(string.IsNullOrWhiteSpace(serial)||serial.IndexOfAny(new[]{'"','\r','\n','\0'})>=0)throw new Exception("Нет корректного идентификатора устройства.");
 string[] sizes={"720","1280","1920"};
 return "--serial="+Q(serial)+(control?" --no-clipboard-autosync":" --no-control")+" --no-audio --max-size="+sizes[quality]+" --max-fps="+(quality==2?"60":"30")+" --window-title="+Q("LoliTool  |  "+serial);
 }
 void MirrorDialog(){
 if(training)return;
 if(mirror!=null){StopMirror();return;}
 if(busy){status.Text="Дождитесь завершения операции.";return;}
 try{Target();}catch{MessageBox.Show("Подключите телефон, разрешите отладку по USB и выберите устройство со статусом device.","Трансляция");return;}
 if(checkedSerial!=Serial()){MessageBox.Show("Обновите список устройств и подтвердите подключение.");return;}
 using(var f=new Form{BackColor=Color.FromArgb(15,16,20),Text="Трансляция",ClientSize=new Size(658,462),FormBorderStyle=FormBorderStyle.None,StartPosition=FormStartPosition.CenterParent}){
 DragZone(f);DragZone(L(f,"Трансляция на ПК",28,16,595,57,22,true));
 L(f,model.Text+"    /    "+Serial(),30,78,595,36,12,true).ForeColor=accent;
 L(f,"Экран появится в отдельном окне. На нём могут быть видны сообщения и уведомления. Звук, запись и автосинхронизация буфера отключены.",30,120,594,74,11);
 L(f,"Максимальная длина стороны и частота кадров",30,201,595,30);
 var quality=new Picker();Drop(quality,f,30,239,598);
 quality.Items.AddRange(new object[]{"Экономный    /    720 px   ·   30 кадров/с","Обычный    /    1280 px   ·   30 кадров/с","Высокий    /    1920 px   ·   60 кадров/с"});quality.SelectedIndex=preset;
 var input=Put(f,new Switch{Text="Управлять телефоном мышью и клавиатурой",Checked=controlPhone,ForeColor=Color.White},30,294,590,46);f.CancelButton=B(f,"Отмена",30,375,147,delegate{f.DialogResult=DialogResult.Cancel;});
 var start=B(f,"Начать трансляцию",382,375,246,delegate{controlPhone=input.Checked;preset=quality.SelectedIndex;f.DialogResult=DialogResult.OK;});start.BackColor=accent;start.ForeColor=Color.Black;
 if(f.ShowDialog(this)!=DialogResult.OK)return;
 }
 string dir=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"scrcpy");
 string exe=Path.Combine(dir,"scrcpy.exe");
 if(!File.Exists(exe)||!File.Exists(Path.Combine(dir,"scrcpy-server"))){
 using(var d=new OpenFileDialog{Title="Выберите scrcpy.exe из распакованной сборки scrcpy",Filter="scrcpy.exe|scrcpy.exe"}){
 if(d.ShowDialog()!=DialogResult.OK)return;
 exe=d.FileName;
 }
 }
 StartMirror(exe);
 }
 async void StartMirror(string exe){
 if(training||mirror!=null)return;
 var proc=new Process();
 try{
 Target();
 if(!File.Exists(adb))throw new Exception("Укажите adb.exe в настройках.");
 proc.StartInfo=new ProcessStartInfo(exe,MirrorArgs(Serial(),preset,controlPhone)){
 WorkingDirectory=Path.GetDirectoryName(exe),UseShellExecute=false,CreateNoWindow=true,RedirectStandardError=true,RedirectStandardOutput=true,StandardErrorEncoding=Encoding.UTF8,StandardOutputEncoding=Encoding.UTF8};
 proc.StartInfo.EnvironmentVariables["ADB"]=Path.GetFullPath(adb);
 proc.StartInfo.EnvironmentVariables["SCRCPY_SERVER_PATH"]=Path.Combine(Path.GetDirectoryName(exe),"scrcpy-server");
 proc.Start();mirror=proc;mirrorButton.Text="Остановить экран";mirrorButton.BackColor=accent;mirrorButton.ForeColor=Color.Black;
 status.Text="Трансляция   /   "+Serial();
 var errors=Read(proc.StandardError,false);var output=Read(proc.StandardOutput,false);
 await Task.Run(()=>proc.WaitForExit());
 await Task.WhenAll(errors,output);
 if(IsDisposed||mirror!=proc)return;
 if(proc.ExitCode!=0){
 string detail=errors.Result.Trim();
 if(detail=="")detail=output.Result.Trim();
 if(detail.Length>750)detail=detail.Substring(detail.Length-750);
 status.Text="Трансляция прервана";
 MessageBox.Show(this,"Проверьте подключение и разрешение отладки.\r\n\r\n"+detail,"Трансляция • scrcpy",MessageBoxButtons.OK,MessageBoxIcon.Warning);
 }else status.Text="Трансляция завершена";
 }catch(Exception e){if(!IsDisposed)MessageBox.Show(e.Message,"Трансляция");}
 finally{if(mirror==proc)ClearMirror();proc.Dispose();}
 }
 void ClearMirror(){
 StopVideo();mirror=null;if(IsDisposed||mirrorButton==null)return;
 mirrorButton.Text="Трансляция";mirrorButton.BackColor=card;mirrorButton.ForeColor=Color.White;
 }
 void StopMirror(){
 var p=mirror;if(p==null)return;
 try{if(!p.HasExited&&!p.CloseMainWindow())p.Kill();}
 catch(InvalidOperationException){}catch(Exception e){status.Text=e.Message;return;}
 ClearMirror();status.Text="Трансляция остановлена";
 }
}



