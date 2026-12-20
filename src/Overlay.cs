using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using W=System.Windows;
using Media=System.Windows.Media;
using UI=System.Windows.Controls;

partial class LoliTool{
 [DllImport("user32.dll")]static extern bool GetClientRect(IntPtr h,out Rectangle r);
 [DllImport("user32.dll")]static extern bool ClientToScreen(IntPtr h,ref Point p);
 [DllImport("user32.dll")]static extern bool IsIconic(IntPtr h);
 [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")]static extern bool SetWindowPos(IntPtr h,IntPtr after,int x,int y,int w,int height,uint flags);
 [DllImport("user32.dll",EntryPoint="GetWindowLongW")]static extern int GetStyle(IntPtr h,int index);
 [DllImport("user32.dll",EntryPoint="SetWindowLongW")]static extern int SetStyleBits(IntPtr h,int index,int bits);
 W.Window overlay;
 UI.MediaElement movie;
 Media.MediaPlayer sound;
 string videoTemp,soundTemp;
 Timer tracking;
 Rectangle area=new Rectangle(16,16,320,180);
 static string MediaFile(string name,byte[] content){
 string path=Path.Combine(Path.GetTempPath(),"LoliTool-"+Guid.NewGuid().ToString("N")+Path.GetExtension(name));
 using(var f=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None))f.Write(content,0,content.Length);
 return path;
 }
 static void ReleaseFile(ref string path){
 if(path==null)return;
 try{File.Delete(path);}catch(IOException){}catch(UnauthorizedAccessException){}path=null;
 }
 void StopVideo(){
 if(tracking!=null){tracking.Stop();tracking.Dispose();tracking=null;}
 if(movie!=null){movie.Close();movie=null;}
 if(overlay!=null){overlay.Close();overlay=null;}
 ReleaseFile(ref videoTemp);
 }
 void StopSound(){if(sound!=null){sound.Close();sound=null;}ReleaseFile(ref soundTemp);}
 void StopMedia(){StopVideo();StopSound();}
 void PlaySound(string file){
 StopSound();soundTemp=MediaFile(file,assets[file]);
 var p=sound=new Media.MediaPlayer();
 p.MediaEnded+=delegate{if(sound==p)StopSound();};
 p.MediaFailed+=delegate{if(sound==p){StopSound();lpsNote.Text="Не удалось проиграть "+file;}};
 p.Open(new Uri(soundTemp));p.Volume=0.65;p.Play();
 }
 IntPtr ScreenHandle(){
 if(mirror==null||mirror.HasExited)return IntPtr.Zero;
 mirror.Refresh();return mirror.MainWindowHandle;
 }
 static Rectangle ClipArea(Rectangle bounds,Rectangle requested){
 if(requested.Left>=bounds.Width||requested.Top>=bounds.Height)return Rectangle.Empty;
 double factor=Math.Min(1,Math.Min((bounds.Width-requested.X)/(double)requested.Width,(bounds.Height-requested.Y)/(double)requested.Height));
 return new Rectangle(requested.X,requested.Y,Math.Max(1,(int)(requested.Width*factor)),Math.Max(1,(int)(requested.Height*factor)));
 }
 void PlaceVideo(){
 if(overlay==null)return;
 IntPtr h=ScreenHandle();Rectangle client;Point point=Point.Empty;
 if(h==IntPtr.Zero||!GetClientRect(h,out client)||!ClientToScreen(h,ref point)){StopVideo();return;}
 var rect=ClipArea(client,area);
 IntPtr top=GetForegroundWindow();
 if(IsIconic(h)||rect.IsEmpty||(top!=h&&top!=Handle)){overlay.Hide();return;}
 if(!overlay.IsVisible)overlay.Show();
 var hwnd=new W.Interop.WindowInteropHelper(overlay).Handle;
 SetWindowPos(hwnd,new IntPtr(-1),point.X+rect.X,point.Y+rect.Y,rect.Width,rect.Height,0x0010);
 }
 void PlayVideo(string file){
 StopVideo();
 Rectangle bounds;IntPtr h=ScreenHandle();
 if(h==IntPtr.Zero||!GetClientRect(h,out bounds))throw new Exception("Сначала запустите трансляцию и дождитесь окна scrcpy.");
 if(ClipArea(bounds,area).IsEmpty)throw new Exception("Координаты видео находятся за пределами окна трансляции.");
 videoTemp=MediaFile(file,assets[file]);
 var element=movie=new UI.MediaElement{LoadedBehavior=UI.MediaState.Manual,UnloadedBehavior=UI.MediaState.Manual,Stretch=Media.Stretch.Uniform,Volume=0.65};
 overlay=new W.Window{WindowStyle=W.WindowStyle.None,ResizeMode=W.ResizeMode.NoResize,AllowsTransparency=true,Background=Media.Brushes.Transparent,ShowInTaskbar=false,ShowActivated=false,Topmost=true,IsHitTestVisible=false,Width=1,Height=1,Content=element};
 var helper=new W.Interop.WindowInteropHelper(overlay);IntPtr own=helper.EnsureHandle();
 SetStyleBits(own,-20,GetStyle(own,-20)|0x20|0x08000000|0x80);
 element.MediaEnded+=delegate{if(movie==element)StopVideo();};
 element.MediaFailed+=delegate{if(movie==element){StopVideo();lpsNote.Text="Ошибка воспроизведения "+file+". Проверьте кодек MP4.";}};
 tracking=new Timer{Interval=45};
 tracking.Tick+=delegate{try{PlaceVideo();}catch(Exception e){StopVideo();lpsNote.Text=e.Message;}};
 tracking.Start();PlaceVideo();if(movie==null)return;
 element.Source=new Uri(videoTemp);element.Play();
 }
}
