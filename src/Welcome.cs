using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
partial class LoliTool{
 const string revision="3";
 string agreementFile{get{return Path.Combine(settingsDir,"agreement.version");}}
 bool Accepted(){try{return File.ReadAllText(agreementFile)==revision;}catch{return false;}}
 static string Terms(){using(var r=new StreamReader(typeof(LoliTool).Assembly.GetManifestResourceStream("AGREEMENT.txt")))return r.ReadToEnd();}
 bool Agreement(){
 bool accepted=Accepted();
 using(var f=new Form{Text="Пользовательское соглашение",StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.None,BackColor=card,ClientSize=new Size(810,600)}){
 DragZone(f);DragZone(L(f,"Пользовательское соглашение",32,13,735,57,20,true));
 var area=Put(f,new Panel{AutoScroll=true,BackColor=card,TabStop=true},36,78,738,427);
 var content=Terms().Replace("\r","").Split(new[]{"\n\n"},StringSplitOptions.RemoveEmptyEntries);
 int y=0;
 for(int i=1;i<content.Length;i++){
 var parts=content[i].Split(new[]{'\n'},2);
 if(parts.Length!=2)continue;
 L(area,parts[0],0,y,705,31,12,true);y+=36;
 var para=L(area,parts[1],0,y,704,35,11);para.TextAlign=ContentAlignment.TopLeft;para.ForeColor=Color.Gainsboro;
 para.Height=TextRenderer.MeasureText(para.Text,para.Font,new Size(702,2000),TextFormatFlags.WordBreak).Height+7;
 y+=para.Height+10;
 }
 area.AutoScrollMinSize=new Size(0,y);
 f.Shown+=delegate{area.Focus();}; var back=B(f,accepted?"Закрыть":"Назад",32,527,154,delegate{f.DialogResult=DialogResult.Cancel;});back.BackColor=bg;f.CancelButton=back;
 if(!accepted){
 var yes=B(f,"Принимаю",566,527,205,delegate{
 try{Directory.CreateDirectory(settingsDir);File.WriteAllText(agreementFile,revision);f.DialogResult=DialogResult.OK;}catch(Exception e){MessageBox.Show(e.Message);}
 });yes.BackColor=accent;yes.ForeColor=Color.Black;
 }else L(f,"Редакция 3 принята",535,526,230,42);
 return f.ShowDialog(this)==DialogResult.OK||accepted;
 }}
 void Lesson(){
 if(busy||client!=null){MessageBox.Show("Дождитесь завершения текущей операции перед уроком.");return;}
 using(var f=new LoliTool(true)){f.art.motion=animate.Checked;f.art.density=density.Value;f.art.speed=speed.Value;f.art.Build();f.resumeAt=resumeAt;f.ShowDialog(this);resumeAt=f.stage==11?0:f.stage;settingsLesson.Text=f.stage==11?"Пройти урок ещё раз":resumeAt>0?"Продолжить урок  ·  "+(resumeAt+1)+"/11":"Урок прошивки";}
 }
 Button Welcome(){
 var go=B(home,"Открыть LoliTool     →",84,358,398,async delegate{
 if(!Accepted()&&!Agreement())return;
 home.Hide();foreach(Control c in Controls)if(c!=home)c.Enabled=true;art.Show();Page(0);if(devices.Items.Count==0)await Scan();
 },true);
 var learn=B(home,"Пройти урок прошивки",84,432,398,delegate{Lesson();});
 foreach(Button b in new[]{go,learn}){b.Height=59;b.Font=new Font("Segoe UI Semibold",13);}
 var legal=L(home,"Пользовательское соглашение",84,592,300,38,10);legal.Font=new Font(legal.Font,FontStyle.Underline);legal.Cursor=Cursors.Hand;legal.Click+=delegate{Agreement();};
 return go;
 }
 void StartScreen(){
 if(busy||client!=null){MessageBox.Show("Дождитесь завершения операции.");return;}
 home.Show();home.BringToFront();art.Hide();home.Build();
 foreach(Control c in Controls)if(c!=home)c.Enabled=false;
 }
}







