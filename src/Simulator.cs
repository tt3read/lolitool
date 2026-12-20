using System;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Security.Cryptography;

partial class LoliTool{
 readonly bool training;
 int resumeAt;
 Button settingsLesson,backLesson,why;
 bool restoring;
 string hint;
 readonly string[] reasons={
 "Сначала проверьте, куда пойдут команды. Здесь доступен только виртуальный loliphone test.",
 "После сброса данные могут исчезнуть. В реальности проверьте копию на другом носителе.",
 "Одно имя модели иногда относится к разным устройствам. Сверяйте кодовое имя и ревизию.",
 "Подбор по модели сужает список. Требования к установке всё равно нужно проверить.",
 "candy и mint — разные модели. Архив для другой модели может помешать загрузке системы.",
 "Загрузка сохраняет пакет. На этом этапе система телефона ещё не меняется.",
 "SHA-256 помогает обнаружить повреждение. Сравнивайте сумму с источником разработчика.",
 "Копирование в Download не запускает установку. Для неё нужен отдельный шаг.",
 "Recovery — меню обслуживания. Способ входа зависит от модели. Здесь он смоделирован.",
 "Во время реальной записи важно не прерывать процесс. Дождитесь сообщения о завершении.",
 "После перезагрузки проверьте версию сборки. Здесь она сменится с 1.0 на 2.0.",
 "Весь урок прошёл в памяти. Никаких изменений на подключённых устройствах нет."
 };
 void RestoreLesson(int n){
 restoring=true;
 try{
 devices.SelectedIndex=n>0?0:-1;
 builds.Items.Clear();url.Clear();hash.Clear();picked="";progress.Text="";bar.Value=0;
 if(n>0){
 title.Text=model.Text="loliphone test";
 string[] data={"loliphone test","15","candy","LoliLab","Подготовлен","LoliOS 1.0"};
 for(int i=0;i<6;i++)specs[i].Text=data[i];
 }
 if(n>=5){
 builds.Items.AddRange(new object[]{"LoliOS-2.0-mint.zip","LoliOS-2.0-candy.zip"});builds.SelectedIndex=1;
 picked=builds.Text;url.Text=n==5?"demo://candy/"+picked:"Учебная папка   /   "+picked;hash.Text=SimDigest(picked);
 catalog.Text="loliphone test   /   candy    •    LoliOS 2.0";
 if(n>=6)bar.Value=100;
 }
 }finally{restoring=false;}
 GuideStep(n);
 }
 int stage;
 Button exitLesson,restartLesson,backup,searchRom,downloadRom,verifyRom,sendRom,recovery,installRom,reboot;
 Control target;
 Surface coach,phone;
 Label coachTitle,coachText,phoneTitle,phoneStatus,stepLabel;
 Panel stepMeter; Timer simClock;
 string picked=""; Button corrupt;
 bool running;
 static string SimDigest(string file){
 using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes("loliphone test/"+file))).Replace("-","").ToLowerInvariant();
 }
 Button LessonButton(Control parent,string caption){
 foreach(Control c in parent.Controls)if(c is Button&&c.Text==caption)return (Button)c;
 throw new InvalidOperationException(caption);
 }
 void InitPractice(){
 Text="LoliTool  •  Урок прошивки";StartPosition=FormStartPosition.CenterParent;
 DragZone(status);DragZone(this);
 status.SetBounds(482,10,261,40);backLesson=B(this,"←  Назад",742,25,116,null);var meter=Put(this,new Panel(),485,55,243,6);meter.Paint+=delegate(object o,PaintEventArgs e){using(var b=new SolidBrush(accent))for(int j=0;j<11;j++)e.Graphics.FillRectangle(j<stage?b:j==stage?Brushes.White:Brushes.DimGray,j*22,0,18,4);};stepMeter=meter;
 exitLesson=B(this,"Выйти из урока",1000,25,151,null);CancelButton=exitLesson;
 restartLesson=B(this,"Сначала",870,25,118,null);
 tabs[5].Visible=false;
 model.ForeColor=accent;art.ink=accent;art.Build();
 backup=B(pages[0],"Сделать копию",649,371,140,null);
 LessonButton(pages[0],"Урок прошивки").Visible=false;
 searchRom=LessonButton(pages[1],"Найти по модели");
 downloadRom=LessonButton(pages[1],"Скачать ZIP");
 verifyRom=LessonButton(pages[1],"Проверить ZIP");
 sendRom=LessonButton(pages[1],"На телефон");
 recovery=B(pages[1],"Открыть recovery",553,355,234,null);
 progress.Width=535;corrupt=B(pages[1],"Повредить копию",553,355,234,null);
 url.ReadOnly=hash.ReadOnly=true;url.TabStop=hash.TabStop=false;
 devices.Items.Add("loliphone test");
 devices.SelectedIndexChanged+=delegate{if(!restoring&&stage==0&&devices.SelectedIndex==0)GuideStep(1);};
 builds.SelectedIndexChanged+=delegate{
 if(restoring||stage!=4||builds.SelectedIndex<0)return;
 if(builds.SelectedIndex==0){coachTitle.Text="Другая модель";why.Text="Зачем?";coachText.Text=hint="mint не подходит. Откройте список ещё раз и найдите файл для candy.";catalog.Text="Ожидается candy     /     выбран mint";return;}
 picked=builds.Text;url.Text="demo://candy/"+picked;hash.Text=SimDigest(picked);catalog.Text="loliphone test   /   candy    •    LoliOS 2.0";GuideStep(5);
 };
 phone=Put(this,new Surface{BackColor=card},37,152,235,356);
 phoneTitle=L(phone,"Recovery",10,35,215,48,18,true);phoneTitle.TextAlign=ContentAlignment.MiddleCenter;
 phoneStatus=L(phone,"",11,86,213,94,10);phoneStatus.TextAlign=ContentAlignment.MiddleCenter;
 installRom=B(phone,"Установить ZIP",15,196,205,null);
 reboot=B(phone,"Перезагрузить",15,250,205,null);
 L(phone,"Только симуляция",15,298,205,36,9).TextAlign=ContentAlignment.MiddleCenter;
 coach=Put(this,new Surface{BackColor=Color.FromArgb(38,39,49)},0,0,358,146);
 why=B(coach,"Зачем?",245,6,100,null);why.Height=29;why.Font=F(9,true);stepLabel=L(coach,"",18,9,215,24,9,true);stepLabel.ForeColor=accent;
 coachTitle=L(coach,"",16,33,331,40,15,true);
 coachText=L(coach,"",18,74,324,64,10);coachText.TextAlign=ContentAlignment.TopLeft;coachText.ForeColor=Color.Gainsboro;
 simClock=new Timer{Interval=38};
 simClock.Tick+=delegate{
 bar.Value=Math.Min(100,bar.Value+(stage==9?2:5));
 if(stage==9)phoneStatus.Text="Запись системы   "+bar.Value+" %";
 if(bar.Value==100){simClock.Stop();running=false;GuideStep(stage+1);}
 };
 Disposed+=delegate{simClock.Dispose();};
 Shown+=delegate{RestoreLesson(resumeAt);};
 }
 void PracticeClick(Button b){
 if(b==exitLesson){Close();return;}
 if(b==restartLesson){RestoreLesson(0);return;}if(b==backLesson){RestoreLesson(Math.Max(0,stage-1));return;}if(b==why){bool show=why.Text=="Зачем?";coachText.Text=show?reasons[stage]:hint;why.Text=show?"К шагу":"Зачем?";return;}
 if(b==corrupt&&stage==6&&!running){picked+="-broken";corrupt.Enabled=false;progress.Text="Учебный файл изменён. Нажмите «Проверить ZIP».";return;}if(b!=target||running)return;
 if(stage==11){Close();return;}
 if(stage==5||stage==7||stage==9){
 running=true;bar.Value=0;coach.Hide();b.Enabled=false;simClock.Start();
 progress.Text=stage==5?"Загрузка учебного пакета…":stage==7?"Копирование в виртуальную память…":"Идёт учебная установка…";return;
 }
 if(stage==6&&hash.Text!=SimDigest(picked)){
 picked=builds.Text;url.Text="demo://candy/"+picked;progress.Text="SHA-256 не совпадает. Скачайте архив повторно.";GuideStep(5);coachTitle.Text="Повреждённый архив";coachText.Text=hint="Суммы различаются. Скачайте чистую копию и проверьте её ещё раз.";return;
 }
 GuideStep(stage+1);
 }
 static void Mark(Control c,bool on){
 if(c is Picker)((Picker)c).guided=on;
 if(c is Tile)((Tile)c).guided=on;
 if(c!=null)c.Invalidate();
 }
 void GuideStep(int n){
 simClock.Stop();running=false;Mark(target,false);stage=n;
 if(n==0){
 devices.SelectedIndex=-1;builds.Items.Clear();url.Clear();hash.Clear();picked="";bar.Value=0;
 title.Text="Обзор устройства";model.Text="Нет устройства";foreach(var l in specs)l.Text="—";
 catalog.Text="";info.Text="Учебный режим   •   реальный телефон не нужен";progress.Text="";
 }
 if(n==1){
 model.Text=title.Text="loliphone test";
 var data=new[]{"loliphone test","15","candy","LoliLab","Подготовлен","LoliOS 1.0"};
 for(int i=0;i<data.Length;i++)specs[i].Text=data[i];info.Text="Виртуальное устройство подключено. Кодовое имя — candy.";
 }
 if(n==2){info.Text="Учебная копия готова. Для этой модели нужна сборка candy.";}
 if(n==3){catalog.Text="Модель    /    candy";progress.Text="В этом режиме все операции выполняются в памяти.";}
 if(n==4){builds.Items.Clear();builds.Items.AddRange(new object[]{"LoliOS-2.0-mint.zip","LoliOS-2.0-candy.zip"});catalog.Text="В учебном каталоге две сборки. Выберите свою модель.";}
 if(n==6){url.Text="Учебная папка   /   "+picked;progress.Text="Архив загружен. Сверьте его контрольную сумму.";}
 if(n==7)progress.Text="SHA-256 совпадает. Архив готов к переносу.";
 if(n==8)progress.Text="ZIP скопирован в Download. Установка ещё не началась.";
 if(n==9){phoneTitle.Text="Recovery";phoneStatus.Text="Download\r\n"+picked;progress.Text="Дальше работаем на экране виртуального телефона.";bar.Value=0;}
 if(n==10){phoneTitle.Text="Recovery";phoneStatus.Text="LoliOS 2.0 установлена";progress.Text="Запись завершена. Можно перезагрузить учебное устройство.";}
 if(n==11){specs[5].Text="LoliOS 2.0";info.Text="Обновление завершено. Реальные файлы и устройства не затронуты.";}
 Page(n<3||n==11?0:1);
 phone.Visible=n==9||n==10;art.Visible=!phone.Visible;
 recovery.Visible=n==8;corrupt.Visible=n==6;
 backup.Visible=n==1;
 var actions=new Control[]{devices,backup,tabs[1],searchRom,builds,downloadRom,verifyRom,sendRom,recovery,installRom,reboot,exitLesson};
 target=actions[n];
 foreach(Control parent in new Control[]{this,pages[0],pages[1],phone})
 foreach(Control c in parent.Controls)if(c is Button){
 c.Enabled=c==backLesson||c==target||c==exitLesson||c==restartLesson||c==corrupt;
 if(c!=backLesson&&c!=target&&c!=exitLesson&&c!=restartLesson&&c!=corrupt){c.ForeColor=Color.FromArgb(128,130,144);c.BackColor=Color.FromArgb(22,22,27);}
 else{c.ForeColor=Color.White;c.BackColor=card;}
 }
 backLesson.Enabled=n>0;backLesson.ForeColor=n>0?Color.White:Color.Gray;stepMeter.Invalidate();tabs[current].ForeColor=accent;
 string[] heads={"Выберите устройство","Сохраните данные","Откройте «Прошивки»","Найдите прошивку","Выберите сборку","Скачайте ZIP","Проверьте ZIP","Перенесите архив","Откройте recovery","Установите ZIP","Перезагрузите телефон","Урок пройден"};
 string[] tips={"Откройте список слева внизу и выберите loliphone test. USB не нужен.","Нажмите «Сделать копию». В уроке резервная копия создаётся виртуально.","Нажмите на стрелку загрузки в нижнем меню. Запомните кодовое имя candy.","Нажмите «Найти по модели». Откроется учебный каталог без доступа к сети.","Раскройте список сверху. Имя нужного файла заканчивается на candy.zip.","Нажмите «Скачать ZIP». Учебный файл появится в виртуальной папке.","Сверьте SHA-256 кнопкой «Проверить ZIP». Можно сначала повредить копию.","Нажмите «На телефон». Этот шаг только копирует ZIP в Download.","Нажмите «Открыть recovery». Это учебная кнопка для loliphone test.","Слева на экране loliphone test нажмите «Установить ZIP». Дождитесь записи.","Нажмите «Перезагрузить» на виртуальном телефоне и проверьте версию сборки.","В карточке «Сборка» теперь LoliOS 2.0. Выйдите из урока или повторите его."};
 status.Text="loliphone test    /    без ADB и сети";
 stepLabel.Text=n==11?"ГОТОВО    •    11 ИЗ 11":"ШАГ   "+(n+1)+"   /   11";
 why.Text="Зачем?";coachTitle.Text=heads[n];coachText.Text=hint=tips[n];
 int[] x={319,779,385,788,349,346,512,697,764,330,330,785};
 int[] y={431,335,437,247,314,245,245,245,321,277,328,93};
 coach.Location=new Point(x[n],y[n]);coach.Show();coach.BringToFront();
 Mark(target,true);target.Focus();coach.BringToFront();coach.Refresh();
 }
 internal static void Highlight(Graphics g,Control c){
 using(var pen=new Pen(accent,2.5f))using(var path=new GraphicsPath()){
 int d=20,w=c.Width-5,h=c.Height-5;
 path.AddArc(2,2,d,d,180,90);path.AddArc(w-d+2,2,d,d,270,90);path.AddArc(w-d+2,h-d+2,d,d,0,90);path.AddArc(2,h-d+2,d,d,90,90);path.CloseFigure();
 g.DrawPath(pen,path);
 }
 }
}




