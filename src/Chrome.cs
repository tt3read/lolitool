using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Reflection;
[assembly:AssemblyTitle("LoliTool")]
[assembly:AssemblyVersion("3.1.0.0")]
[assembly:AssemblyInformationalVersion("3.1.0-beta.6")]
partial class LoliTool{
 void DragZone(Control c){
 Point anchor=Point.Empty;
 c.MouseDown+=delegate(object o,MouseEventArgs e){if(e.Button==MouseButtons.Left)anchor=e.Location;};
 c.MouseMove+=delegate(object o,MouseEventArgs e){if(e.Button==MouseButtons.Left&&c.Capture)Location=new Point(Left+e.X-anchor.X,Top+e.Y-anchor.Y);};
 }
 void WindowControls(Control p){
 var minimize=B(p,"\uE921",1061,23,44,delegate{WindowState=FormWindowState.Minimized;});
 var close=B(p,"\uE8BB",1110,23,44,delegate{Close();});
 minimize.AccessibleName="Свернуть";close.AccessibleName="Закрыть";
 foreach(Button b in new[]{minimize,close}){b.Font=new Font("Segoe MDL2 Assets",11);b.BackColor=Color.FromArgb(22,22,26);b.BringToFront();}
 }
 void Terminal(Control p){
 L(p,"Консоль",0,0,150,48,20,true);B(p,"Вид",161,4,89,delegate{EditTerminal();});
 Drop(mode,p,262,4,210);mode.Items.AddRange(new object[]{"Android shell","ADB","Root (su)"});mode.SelectedIndex=0;
 B(p,"Копия",485,4,95,delegate{if(log.TextLength>0)try{Clipboard.SetText(log.Text);}catch{status.Text="Буфер обмена занят";}});
 B(p,"Очистить",590,4,108,delegate{log.Clear();});
 B(p,"Стоп",708,4,82,delegate{if(!playing&&!installing)Stop();});
 var pane=Put(p,new Surface{BackColor=Color.FromArgb(18,19,24)},0,68,790,251);
 log=Tbox(pane,18,752);log.Left=19;log.Multiline=true;log.Height=214;log.ReadOnly=true;log.BackColor=pane.BackColor;log.BorderStyle=BorderStyle.None;
 log.Text="> LoliTool   /   3.1 beta 6\r\n  Введите команду. ↑ и ↓ открывают историю текущего режима.\r\n";
 Label hint=L(p,"",0,324,790,43);
 var input=Put(p,new Surface{BackColor=card},0,373,613,52);
 L(input,"❯",16,1,24,48,13,true);
 cmd=Tbox(input,15,552);cmd.Left=41;cmd.BorderStyle=BorderStyle.None;
 LoadTerminal();var history=new[]{new List<string>(),new List<string>(),new List<string>()};int cursor=0;
 Action update=delegate{hint.Text=new[]{"Android shell     /     getprop ro.product.model","Аргументы ADB     /     devices -l","Root через выбранный su     /     id"}[mode.SelectedIndex];cursor=history[mode.SelectedIndex].Count;cmd.Clear();};
 mode.SelectedIndexChanged+=delegate{update();};update();
 Button send=B(p,"Выполнить   ↵",625,373,165,async delegate{
 if(busy||cmd.Text.Trim()=="")return;
 int kind=mode.SelectedIndex;var list=history[kind];string s=cmd.Text.Trim();
 if(list.Count==0||list[list.Count-1]!=s)list.Add(s);if(list.Count>60)list.RemoveAt(0);
 cursor=list.Count;cmd.Clear();cmd.Focus();await Run(s,kind);
 },true);send.Height=52;
 cmd.KeyDown+=delegate(object o,KeyEventArgs e){
 if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;send.PerformClick();}
 if(e.KeyCode==Keys.Up||e.KeyCode==Keys.Down){e.SuppressKeyPress=true;var h=history[mode.SelectedIndex];cursor=Math.Max(0,Math.Min(h.Count,cursor+(e.KeyCode==Keys.Up?-1:1)));cmd.Text=cursor==h.Count?"":h[cursor];cmd.SelectionStart=cmd.Text.Length;}
 };
 }
}
class Picker:Button{ public bool guided;
 public class Options:List<object>{
 public Picker owner;
 public new void Clear(){base.Clear();owner.SelectedIndex=-1;owner.Invalidate();}
 }
 public Options Items;
 public string placeholder;
 public event EventHandler SelectedIndexChanged;
 int value=-1;
 public int SelectedIndex{get{return value;}set{if(this.value==value)return;this.value=value;Text=SelectedItem==null?"":SelectedItem.ToString();Invalidate();if(SelectedIndexChanged!=null)SelectedIndexChanged(this,EventArgs.Empty);}}
 public object SelectedItem{get{return value>=0&&value<Items.Count?Items[value]:null;}}
 public Picker(){Items=new Options{owner=this};DoubleBuffered=true;Cursor=Cursors.Hand;}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;g.Clear(Parent.BackColor);g.SmoothingMode=SmoothingMode.AntiAlias;
 using(var path=new GraphicsPath()){
 int d=20;path.AddArc(0,0,d,d,180,90);path.AddArc(Width-d-1,0,d,d,270,90);path.AddArc(Width-d-1,Height-d-1,d,d,0,90);path.AddArc(0,Height-d-1,d,d,90,90);path.CloseFigure();
 using(var b=new SolidBrush(BackColor))g.FillPath(b,path);if(Focused)g.DrawPath(Pens.DimGray,path);}
 TextRenderer.DrawText(g,Text==""?placeholder:Text,Font,new Rectangle(13,0,Width-49,Height),Text==""?Color.Silver:ForeColor,TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);
 using(var pen=new Pen(Color.Silver,1.6f))g.DrawLines(pen,new[]{new Point(Width-26,18),new Point(Width-21,23),new Point(Width-16,18)});if(guided)LoliTool.Highlight(g,this);
 }
 class MenuSkin:ToolStripProfessionalRenderer{
 protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e){if(e.Item.Selected)using(var b=new SolidBrush(Color.FromArgb(56,57,65)))e.Graphics.FillRectangle(b,new Rectangle(Point.Empty,e.Item.Size));}
 protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e){}
 }
 protected override void OnClick(EventArgs e){
 if(Items.Count==0)return;
 var menu=new ContextMenuStrip{Renderer=new MenuSkin(),ShowImageMargin=false,BackColor=BackColor,Font=Font};
 foreach(var entry in Items){object item=entry;var row=menu.Items.Add(entry.ToString());row.AutoSize=false;row.Size=new Size(Width-2,38);row.ForeColor=Color.White;row.Click+=delegate{SelectedIndex=Items.IndexOf(item);};}
 menu.Closed+=delegate{BeginInvoke(new Action(menu.Dispose));};menu.Show(this,0,Height+3);
 }
}
class Switch:CheckBox{
 public Switch(){DoubleBuffered=true;Cursor=Cursors.Hand;}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;g.Clear(Parent.BackColor);g.SmoothingMode=SmoothingMode.AntiAlias;
 int y=Height/2-10;
 using(var b=new SolidBrush(Checked?LoliTool.accent:Color.FromArgb(60,61,68))){
 g.FillEllipse(b,1,y,20,20);g.FillRectangle(b,11,y,16,20);g.FillEllipse(b,17,y,20,20);}
 g.FillEllipse(Checked?Brushes.Black:Brushes.White,Checked?20:4,y+3,14,14);
 TextRenderer.DrawText(g,Text,Font,new Rectangle(47,0,Width-47,Height),ForeColor,TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis);
 if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(g,ClientRectangle);
 }
}
class Slider:Control{
 public int Minimum,Maximum;
 int val;
 public int Value{get{return val;}set{val=Math.Min(Maximum,Math.Max(Minimum,value));Invalidate();}}
 public event EventHandler Scroll;
 public Slider(){DoubleBuffered=true;Cursor=Cursors.Hand;TabStop=true;SetStyle(ControlStyles.Selectable,true);}
 void Change(int x){Value=x;if(Scroll!=null)Scroll(this,EventArgs.Empty);}
 protected override void OnMouseDown(MouseEventArgs e){Focus();Capture=true;OnMouseMove(e);}
 protected override void OnMouseMove(MouseEventArgs e){if(Capture&&e.Button==MouseButtons.Left)Change(Minimum+(e.X-9)*(Maximum-Minimum)/(Width-18));}
 protected override bool IsInputKey(Keys k){return k==Keys.Left||k==Keys.Right||base.IsInputKey(k);}
 protected override void OnKeyDown(KeyEventArgs e){if(e.KeyCode==Keys.Left||e.KeyCode==Keys.Right)Change(Value+(e.KeyCode==Keys.Left?-5:5));}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;int x=9+(Width-18)*(Value-Minimum)/Math.Max(1,Maximum-Minimum);
 using(var b=new SolidBrush(LoliTool.accent)){g.FillRectangle(Brushes.DimGray,9,20,Width-18,4);g.FillRectangle(b,9,20,x-9,4);g.FillEllipse(b,x-8,14,16,16);}
 if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(g,ClientRectangle);
 }
}







