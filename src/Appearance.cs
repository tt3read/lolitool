using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;
partial class LoliTool{
 string terminalFace=new Font("Cascadia Mono",12).Name=="Cascadia Mono"?"Cascadia Mono":"Consolas";
 int fontSize=12;
 Color paper=Color.FromArgb(17,19,25),ink=Color.FromArgb(224,231,242);
 Font termFont;
 void ApplyTerminal(){
 Font old=termFont;
 termFont=new Font(terminalFace,fontSize,FontStyle.Regular);
 log.Font=cmd.Font=termFont;cmd.Top=(52-cmd.PreferredHeight)/2;
 log.ForeColor=cmd.ForeColor=ink;log.BackColor=cmd.BackColor=log.Parent.BackColor=cmd.Parent.BackColor=paper;
 cmd.Parent.Controls[0].ForeColor=ink;
 if(old!=null)old.Dispose();
 }
 string terminalPath{get{return Path.Combine(settingsDir,"terminal.txt");}}
 void LoadTerminal(){
 try{var a=File.ReadAllLines(terminalPath);int size=int.Parse(a[1]);Color fg=Color.FromArgb(int.Parse(a[2])),bgc=Color.FromArgb(int.Parse(a[3]));
 if(size>=9&&size<=20&&a[0].Length>0){fontSize=size;terminalFace=a[0];ink=fg;paper=bgc;}}catch{}
 ApplyTerminal();
 }
 void EditTerminal(){
 using(var f=new Form{Text="Вид терминала",BackColor=bg,ClientSize=new Size(604,485),FormBorderStyle=FormBorderStyle.None,MaximizeBox=false,StartPosition=FormStartPosition.CenterParent}){
 DragZone(f);DragZone(L(f,"Вид терминала",24,10,480,45,17,true));var faces=new Picker();var sizes=new Picker();L(f,"Шрифт",24,12,370,31);L(f,"Размер",416,12,140,31);
 Drop(faces,f,24,49,376);Drop(sizes,f,416,49,164);
 var available=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
 foreach(FontFamily family in FontFamily.Families)available.Add(family.Name);
 foreach(string name in new[]{"Cascadia Mono","Cascadia Code","Consolas","JetBrains Mono","Fira Code","Courier New","Lucida Console","Source Code Pro","IBM Plex Mono","Roboto Mono","DejaVu Sans Mono"})if(available.Contains(name))faces.Items.Add(name);
 if(faces.Items.Count==0)faces.Items.Add("Consolas");
 for(int n=9;n<=20;n++)sizes.Items.Add(n);
 faces.SelectedIndex=Math.Max(0,faces.Items.IndexOf(terminalFace));sizes.SelectedIndex=fontSize-9;
 var sample=L(f,"❯ adb devices\r\nList of devices attached\r\nAndroid     •     подключено",24,158,556,174);sample.Padding=new Padding(16,0,0,0);
 Color fg=ink,back=paper;
 Font preview=null;
 Action refresh=delegate{Font old=preview;preview=new Font(faces.Text,(int)sizes.SelectedItem);sample.Font=preview;sample.BackColor=back;sample.ForeColor=fg;if(old!=null)old.Dispose();};
 faces.SelectedIndexChanged+=delegate{refresh();};sizes.SelectedIndexChanged+=delegate{refresh();};refresh();
 B(f,"Текст",24,103,116,delegate{using(var c=new ColorDialog{Color=fg,FullOpen=true})if(c.ShowDialog(f)==DialogResult.OK){fg=c.Color;refresh();}});
 B(f,"Фон",152,103,102,delegate{using(var c=new ColorDialog{Color=back,FullOpen=true})if(c.ShowDialog(f)==DialogResult.OK){back=c.Color;refresh();}});
 B(f,"Фосфор",266,103,140,delegate{fg=Color.FromArgb(125,244,177);back=Color.FromArgb(8,24,19);refresh();});
 B(f,"Графит",418,103,162,delegate{fg=Color.FromArgb(224,231,242);back=Color.FromArgb(17,19,25);refresh();});
 var save=B(f,"Применить",400,362,180,delegate{
 if(fg==back){MessageBox.Show("Выберите разные цвета текста и фона.");return;}
 try{Directory.CreateDirectory(settingsDir);File.WriteAllLines(terminalPath,new[]{faces.Text,sizes.Text,fg.ToArgb().ToString(),back.ToArgb().ToString()});
 terminalFace=faces.Text;fontSize=(int)sizes.SelectedItem;ink=fg;paper=back;ApplyTerminal();f.Close();}catch(Exception e){MessageBox.Show(e.Message);}
 });save.BackColor=accent;save.ForeColor=Color.Black;
 B(f,"Отмена",24,362,133,delegate{f.Close();});foreach(Control c in f.Controls)if(c.Top!=10)c.Top+=50;f.ShowDialog(this);preview.Dispose();
 }}
}



