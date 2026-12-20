using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Threading.Tasks;
partial class LoliTool {
 static readonly string[] BackupDirs={"DCIM","Pictures","Movies","Download","Documents","Music","Recordings","Podcasts"};
 async Task CopySelection(string target,List<string> selected,string folder,Action<string> progress,Func<bool> cancel){
  var report=new List<string>();int complete=0;
  Directory.CreateDirectory(folder);
  foreach(string name in selected){
   if(cancel())break;
   if(Array.IndexOf(BackupDirs,name)<0)throw new Exception("Неизвестная папка");
   progress("Копирование   /   "+name);
   try{
    string remote="/sdcard/"+name;
    if((await Exec(target+"shell "+Q("if [ -d "+remote+" ]; then echo yes; else echo no; fi")))!="yes"){report.Add(name+" — отсутствует или недоступна");continue;}
    if(cancel())break;
    await Exec(target+"pull -a "+remote+" "+Q(Path.Combine(folder,name)));
    if(cancel())break;
    complete++;report.Add(name+" — скопировано");
   }catch(Exception e){report.Add(name+" — "+(cancel()?"прервано":e.Message));}
  }
  string result=(cancel()?"Остановлено. ":"")+"Скопировано папок "+complete+" из "+selected.Count;
  report.Insert(0,result);File.WriteAllLines(Path.Combine(folder,"Отчёт.txt"),report);
  progress(result+". Подробности в файле «Отчёт.txt».");
 }
 void BackupDialog(){
  if(training||busy)return;
  string target;
  try{target=Target();}catch(Exception e){MessageBox.Show(e.Message,"Бэкап");return;}
  using(var f=new Form{Text="Бэкап",StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,ClientSize=new Size(694,506),MaximizeBox=false,MinimizeBox=false,BackColor=bg}){
   L(f,"Бэкап   /   "+Serial(),24,10,640,56,19,true);
   L(f,"Копируются общие папки телефона. Закрытые данные приложений и системные разделы в копию не входят.",26,66,640,56,11);
   string[] labels={"Камера","Изображения","Видео","Загрузки","Документы","Музыка","Диктофон","Подкасты"};
   var boxes=new List<CheckBox>();
   for(int i=0;i<BackupDirs.Length;i++)boxes.Add(Put(f,new CheckBox{Text=labels[i]+"  /  "+BackupDirs[i],Checked=i<2,ForeColor=Color.White,Font=F(10)},28+i%2*323,133+i/2*40,307,37));
   bool runningCopy=false,abort=false;
   Button all=null;all=B(f,"Выбрать всё",26,306,175,delegate{bool check=boxes.Exists(b=>!b.Checked);foreach(var box in boxes)box.Checked=check;all.Text=check?"Снять всё":"Выбрать всё";});
   var reveal=B(f,"Открыть папку",438,306,228,null);reveal.Visible=false;
   string output="";
   reveal.Click+=delegate{if(Directory.Exists(output))System.Diagnostics.Process.Start("explorer.exe",Q(output));};
   var note=L(f,"Выберите папки и укажите место на компьютере.",26,355,644,62,10);
   var stop=B(f,"Закрыть",26,432,167,delegate{if(!runningCopy){f.Close();return;}abort=true;Stop();});
   var go=B(f,"Куда сохранить…",397,432,269,null,true);
   f.FormClosing+=delegate(object sender,FormClosingEventArgs e){if(runningCopy){e.Cancel=true;abort=true;Stop();}};
   go.Click+=async delegate{
    if(runningCopy||busy)return;
    var selected=new List<string>();
    for(int i=0;i<boxes.Count;i++)if(boxes[i].Checked)selected.Add(BackupDirs[i]);
    if(selected.Count==0){note.Text="Выберите хотя бы одну папку.";return;}
    using(var dlg=new FolderBrowserDialog{Description="Для копии будет создана отдельная папка LoliTool."}){
     if(dlg.ShowDialog(f)!=DialogResult.OK)return;
     output=Path.Combine(dlg.SelectedPath,"LoliTool-"+DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss")+"-"+Guid.NewGuid().ToString("N").Substring(0,6));
    }
    abort=false;runningCopy=busy=true;reveal.Visible=false;go.Enabled=all.Enabled=false;stop.Text="Стоп";foreach(var box in boxes)box.Enabled=false;
    try{await CopySelection(target,selected,output,s=>note.Text=s,()=>abort);}
    catch(Exception e){note.Text=e.Message;}
    finally{runningCopy=busy=false;go.Enabled=all.Enabled=true;foreach(var box in boxes)box.Enabled=true;stop.Text="Закрыть";reveal.Visible=Directory.Exists(output);}
   };
   f.ShowDialog(this);
  }
 }
}

