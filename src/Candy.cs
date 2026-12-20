using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;

class Candy : Control {
 class Dot { public float x,y,a,b,v,w,r; public int shade; }
 List<Dot> dots=new List<Dot>();
 Random rand=new Random(71);
 Timer timer=new Timer{Interval=22};
 bool intro;
 public Color ink;
 public int speed=100,density=100;
 public bool motion=true;
 float t;
 public Candy(bool big,Color color){
 intro=big;ink=color;BackColor=Color.Black;DoubleBuffered=true;
 SetStyle(ControlStyles.ResizeRedraw,true);
 timer.Tick+=delegate{if(Visible&&motion){Step();Invalidate();}};
 VisibleChanged+=delegate{timer.Enabled=Visible&&motion;};
 MouseDown+=delegate{if(motion)Burst();};
 }
 protected override void Dispose(bool disposing){if(disposing)timer.Dispose();base.Dispose(disposing);}
 float R(){return (float)rand.NextDouble();}
 void Add(double x,double y,float spread){
 float a=(float)x+(R()+R()-1)*spread,b=(float)y+(R()+R()-1)*spread;
 dots.Add(new Dot{a=a,b=b,x=a,y=b,r=.75f+R()*1.85f,shade=rand.Next(5)});
 }
 public void Build(){
 dots.Clear();int n=density*(intro?31:10);
 double cx=intro?861:Width*.5+10,cy=intro?265:Height*.46,scale=intro?168:44;
 for(int i=0;i<n;i++){
 double f=Math.Sqrt(R()),angle=1.1+f*16.3;
 Add(cx+scale*f*Math.Cos(angle),cy+scale*f*Math.Sin(angle),(intro?24:5));
 }
 for(int i=0;i<n/4;i++){
 double f=.89+R()*1.55;
 Add(cx-scale*.40*f,cy+scale*.916*f,intro?10:4);
 }
 if(!intro){
 for(int i=0;i<n;i++){
 double f=R(),sign=R()<.5?-1:1;
 if(f<.60)Add(Width/2+sign*84,Height/2+(R()-.5)*260,4);
 else if(f<.87)Add(Width/2+(R()-.5)*126,Height/2+sign*151,4);
 else {double a=R()*Math.PI*.5;Add(Width/2+sign*(63+21*Math.Cos(a)),Height/2+(R()<.5?-1:1)*(130+21*Math.Sin(a)),4);} }
 for(int i=0;i<n/14;i++){Add(Width/2+R()*48-24,Height/2+135,3);Add(Width/2+R()*27-13,Height/2-135,3);}
 }
 for(int i=0;i<n/5;i++)Add(intro?542+R()*626:R()*Width,R()*Height,1);
 if(motion)Burst();timer.Enabled=Visible&&motion;Invalidate();
 }
 void Burst(){foreach(Dot d in dots){d.v=(R()-.5f)*64;d.w=(R()-.5f)*64;}}
 void Step(){
 Point p=PointToClient(Cursor.Position);float dt=speed*.01f;t+=dt*.04f;
 foreach(Dot d in dots){
 float x=d.x-p.X,y=d.y-p.Y,k=x*x+y*y;
 float ax=(d.a-d.x)*.028f,ay=(d.b-d.y)*.028f;
 if(k<7000){float force=.15f*(1-k/7000);ax+=x*force;ay+=y*force;}
 d.v=(d.v+ax*dt)*(1-.18f*dt);d.w=(d.w+ay*dt)*(1-.18f*dt);
 d.x+=d.v*dt;d.y+=d.w*dt;
 }}
 protected override void OnPaint(PaintEventArgs e){
 Graphics g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
 if(intro)PaintWelcome(g);using(var b=new SolidBrush(ink)){
 for(int i=0;i<5;i++){
 b.Color=Color.FromArgb(95+i*40,ink);
 float drift=motion?(float)Math.Sin(t+i)*1.6f:0;
 foreach(Dot d in dots)if(d.shade==i)g.FillEllipse(b,d.x+drift,d.y+drift,d.r,d.r);
 }
 }}
 void PaintWelcome(Graphics g){
 using(var brush=new LinearGradientBrush(new Point(518,0),new Point(1181,0),Color.Black,Color.FromArgb(17,17,25)))g.FillRectangle(brush,518,0,662,680);
 using(var glow=new GraphicsPath()){
 glow.AddEllipse(568,-28,586,586);
 using(var light=new PathGradientBrush(glow)){light.CenterColor=Color.FromArgb(64,ink);light.SurroundColors=new[]{Color.Transparent};g.FillPath(light,glow);}
 }
 using(var pen=new Pen(Color.FromArgb(35,ink),1)){
 for(int i=0;i<3;i++){int r=198+i*42;g.DrawEllipse(pen,861-r,265-r,2*r,2*r);}
 }
 g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;using(var b=new SolidBrush(ink)){
 g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;g.FillEllipse(b,84,76,11,11);
 using(var font=new Font("Segoe UI Semibold",11))g.DrawString("ANDROID     /     1.0.0.1",font,b,106,71);
 using(var font=new Font("Segoe UI Semibold",68,FontStyle.Regular))
 using(var thin=new Font("Segoe UI Light",68)){
 g.DrawString("Loli",font,Brushes.White,73,154,StringFormat.GenericTypographic);
 float w=g.MeasureString("Loli",font,600,StringFormat.GenericTypographic).Width;
 g.DrawString("Tool",thin,Brushes.White,73+w,154,StringFormat.GenericTypographic);
 }
 }
 using(var font=new Font("Segoe UI",15))g.DrawString("твой самый сладкий root",font,Brushes.LightGray,82,268);
 using(var font=new Font("Segoe UI",10)){
 g.DrawString("Учебный режим работает без телефона",font,Brushes.DarkGray,82,508);
 g.DrawString("Нажмите на частицы",font,Brushes.DarkGray,919,612);
 }
 }
}






