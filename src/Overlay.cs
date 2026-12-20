using System;
using System.IO;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Windows.Forms;
partial class LoliTool {
 const string PlayerId="io.lolitool.patifon";
 const string PlayerDir="/sdcard/Android/data/"+PlayerId+"/files/";
 string sessionId,playerTarget,playerAdb;
 static string PlayerArgs(string target,string id,string step){
 return target+"shell "+Q("am start -W -n "+PlayerId+"/.Player -a "+PlayerId+".SHOW --es session "+id+" --es step "+Shell(step));
 }
 async Task PlayerStep(string step){
 if(cancelLps||sessionId==null)throw new OperationCanceledException("Остановлено");
 string reply=await Exec(PlayerArgs(playerTarget,sessionId,step));
 if(reply.Contains("Error:")||reply.Contains("Exception"))throw new Exception("Плеер недоступен. Установите Patifon.apk и откройте его на телефоне.");
 }
 async Task BeginPhone(string target){
 if(!(await Exec(target+"shell pm path "+PlayerId)).Contains("package:"))throw new Exception("Установите Patifon.apk на телефон. Для автономного запуска откройте .PSZ в «Патифоне».");
 if(cancelLps)return;
 sessionId=Guid.NewGuid().ToString("N");playerTarget=target;playerAdb=adb;
 await PlayerStep("begin");
 }
 async Task SendMedia(string name,int index){
 if(cancelLps||sessionId==null)return;
 string file=sessionId+"_"+index+Path.GetExtension(name).ToLowerInvariant();
 string path=Path.Combine(Path.GetTempPath(),file);
 try{
 using(var tmp=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None))tmp.Write(assets[name],0,assets[name].Length);
 await Exec(playerTarget+"push "+Q(path)+" "+PlayerDir+file);
 await PlayerStep(file);
 }finally{try{File.Delete(path);}catch(IOException){}}
 }
 void StopMedia(){
 if(sessionId==null)return;
 string id=sessionId;sessionId=null;
 try{
 var start=new ProcessStartInfo(playerAdb,PlayerArgs(playerTarget,id,"stop")){UseShellExecute=false,CreateNoWindow=true};
 using(var p=Process.Start(start)){}
 }catch(Exception){if(!IsDisposed)lpsNote.Text="Нажмите «Стоп» на телефоне.";}
 }
}
