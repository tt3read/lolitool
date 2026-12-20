using System;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;
partial class LoliTool{
 internal class Tile:Button{
 bool hover; public bool guided;
 public string icon="";
 public bool selected;
 public Tile(){DoubleBuffered=true;}
 protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
 protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=false;Invalidate();}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;g.Clear(Parent.BackColor);
 using(var shape=new GraphicsPath()){
 int d=Math.Min(26,Height-2);
 shape.AddArc(0,0,d,d,180,90);shape.AddArc(Width-d-1,0,d,d,270,90);shape.AddArc(Width-d-1,Height-d-1,d,d,0,90);shape.AddArc(0,Height-d-1,d,d,90,90);shape.CloseFigure();
 using(var b=new SolidBrush(hover?ControlPaint.Light(BackColor,.18f):BackColor))g.FillPath(b,shape);
 if(Focused&&ShowFocusCues)g.DrawPath(Pens.White,shape);
 }
 var flags=TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix;
 if(icon!=""){
 using(var f=new Font("Segoe MDL2 Assets",15))TextRenderer.DrawText(g,icon,f,new Rectangle(0,5,Width,28),ForeColor,flags);
 if(selected)using(var pen=new Pen(ForeColor,2))g.DrawLine(pen,Width/2-15,Height-2,Width/2+15,Height-2);
 }
 TextRenderer.DrawText(g,Text,Font,new Rectangle(0,icon==""?0:27,Width,icon==""?Height:Height-30),ForeColor,flags);if(guided)Highlight(g,this);
 }}
 class Surface:Panel{
 public Surface(){DoubleBuffered=true;}
 protected override void OnPaintBackground(PaintEventArgs e){
 var g=e.Graphics;g.Clear(Parent.BackColor);g.SmoothingMode=SmoothingMode.AntiAlias;
 using(var path=new GraphicsPath()){
 int d=36;path.AddArc(0,0,d,d,180,90);path.AddArc(Width-d-1,0,d,d,270,90);path.AddArc(Width-d-1,Height-d-1,d,d,0,90);path.AddArc(0,Height-d-1,d,d,90,90);path.CloseFigure();
 using(var b=new SolidBrush(BackColor))g.FillPath(b,path);
 }}
 }
 Label[] specs=new Label[6];
 Label title;
 void Dashboard(Control p){
 title=L(p,"Обзор устройства",0,0,780,58,25,true);
 info=L(p,"Подключите телефон по USB и разрешите отладку на экране Android.",0,61,785,44,11);
 string[] labels={"Модель","Версия Android","Кодовое имя","Производитель","Загрузчик","Сборка"};
 string[] symbols={"\uE8EA","\uE770","\uE943","\uE80F","\uE72E","\uE7B8"};
 for(int i=0;i<6;i++){
 var panel=Put(p,new Surface{BackColor=card},i%3*268,124+i/3*112,253,99);
 L(panel,symbols[i],18,12,24,30).Font=new Font("Segoe MDL2 Assets",13);
 L(panel,labels[i],49,10,193,33,10);
 specs[i]=L(panel,"—",18,43,220,43,14,true);specs[i].AutoEllipsis=true;
 }
 B(p,"Найти прошивки    →",0,371,218,async delegate{Page(1);if(builds.Items.Count==0)await Lookup();},true);
 B(p,"Открыть консоль",232,371,195,delegate{Page(3);cmd.Focus();});
 B(p,"Урок прошивки",441,371,195,delegate{Lesson();});
 }
 void ResetPhone(){StopMirror();ResetProtection();ClearCatalog();foreach(var l in specs)l.Text="—";title.Text="Обзор устройства";model.Text="Нет устройства";info.Text="Подключите телефон по USB, разрешите отладку и обновите список.";}
 static string Prop(string data,string key){return Regex.Match(data,@"\[ro\."+Regex.Escape(key)+@"\]: \[(.*?)\]").Groups[1].Value;}
 async System.Threading.Tasks.Task Details(){
 if(busy)return;busy=true;devices.Enabled=false;ResetPhone();
 try{
 var data=await Exec(Target()+"shell getprop");
 var keys=new[]{"product.model","build.version.release","product.device","product.manufacturer","boot.flash.locked","build.display.id"};
 for(int i=0;i<6;i++){string v=Prop(data,keys[i]);if(i==4)v=v=="1"?"Заблокирован":v=="0"?"Разблокирован":"";
 specs[i].Text=v==""?"—":v;}
 model.Text=title.Text=specs[0].Text;
 deviceCode=Prop(data,"product.device");
 info.Text="Подключено по USB или сети    /    "+Serial();
 catalog.Text="Модель    /    "+deviceCode+"      ·      Можно выбрать свой ZIP или запустить поиск.";InspectDevice(data);
 }catch(Exception e){info.Text=e.Message;}finally{busy=false;devices.Enabled=true;}
 }
 void Navigation(){
 for(int i=0;i<tabs.Count;i++){
 bool on=enableLps.Checked;
 tabs[i].Visible=i!=5||on;
 int col=i==4&&on?5:i==5?4:i;
 int size=on?139:167;
 tabs[i].SetBounds(326+size*col,601,size-6,66);
 }
 if(!enableLps.Checked){StopMedia();cancelLps=true;if(current==5)Page(4);}
 }
}











