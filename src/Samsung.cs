using System;
using System.Drawing;
using System.Windows.Forms;
using System.Text.RegularExpressions;

partial class LoliTool {
 bool samsung;
 string checkedSerial="",consentSerial="";
 Button devMode;
 Label safetyBadge;
 bool Elevated {get{return samsung&&Serial()!=""&&checkedSerial==Serial()&&consentSerial==checkedSerial;}}
 bool Restricted {get{return !training&&Serial()!=""&&(checkedSerial!=Serial()||(samsung&&!Elevated));}}
 static bool IsSamsung(string data){
 foreach(string key in new[]{"product.manufacturer","product.brand","product.vendor.manufacturer","product.vendor.brand","product.system.manufacturer","product.system.brand","product.odm.manufacturer","product.odm.brand","build.fingerprint","vendor.build.fingerprint"})
 if(Regex.IsMatch(Prop(data,key).Trim(),@"^samsung(?:$|[\s/._-])",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant))return true;
 return Regex.IsMatch(Prop(data,"product.model").Trim(),@"^(?:SM-|GT-|SCH-|SGH-|SAMSUNG\s)",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
 }
 void ResetProtection(){
 if(training)return;
 samsung=false;checkedSerial=consentSerial="";UpdateProtection();
 }
 void InspectDevice(string data){
 consentSerial="";
 samsung=IsSamsung(data);
 checkedSerial=samsung||Prop(data,"product.manufacturer").Trim()!=""||Prop(data,"product.brand").Trim()!=""?Serial():"";
 UpdateProtection();
 if(samsung)KnoxDialog(false);
 else if(Restricted)info.Text="Производитель не определён. Доступна диагностика ADB. Обновите список устройств.";
 }
 void UpdateProtection(){
 if(devMode==null||training)return;
 devMode.Text=Elevated?"mode super-dev   •   ВКЛ":"mode super-dev   •   ВЫКЛ";
 devMode.BackColor=Elevated?Color.FromArgb(141,53,33):card;
 safetyBadge.Text=Elevated?"SUPER-DEV":samsung?"KNOX  •  ADB":Restricted?"ТОЛЬКО ADB":"●    ANDROID";
 safetyBadge.ForeColor=Elevated||Restricted?Color.FromArgb(255,176,91):muted;
 if(samsung)info.Text=Elevated?"Samsung Knox    /    super-dev включён для "+Serial():"Knox-Samsung    /    доступна диагностика ADB. Режим super-dev — в настройках.";
 tabs[1].Text=Restricted?"Прошивки  ×":"Прошивки";
 tabs[2].Text=Restricted?"Root  ×":"Root";
 if(Restricted){
 if(mode.SelectedIndex==2)mode.SelectedIndex=1;
 if(current==1||current==2||current==5)Page(0);
 }
 }
 void ToggleDev(){
 if(busy||client!=null){MessageBox.Show("Сначала завершите текущую операцию.");return;}
 if(!samsung||Serial()==""||Serial()!=checkedSerial){MessageBox.Show("Этот режим нужен только для распознанного Samsung. Выберите устройство и обновите список.","mode super-dev");return;}
 if(Elevated){consentSerial="";generation++;UpdateProtection();status.Text="Для Samsung оставлена диагностика ADB.";return;}
 KnoxDialog(true);
 }
 void KnoxDialog(bool enabling){
 string selected=Serial();
 using(var f=new Form{Text="Knox-Samsung",ClientSize=new Size(734,414),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.None,BackColor=Color.FromArgb(20,21,26)}){
 DragZone(f);
 L(f,"KNOX-SAMSUNG     /     "+model.Text+"     •     "+selected,31,20,674,31,10,true).ForeColor=Color.FromArgb(255,178,97);
 L(f,enabling?"Включить mode super-dev?":"УСТРОЙСТВО НЕ ДЛЯ ПРОШИВКИ",28,59,679,55,21,true);
 L(f,"Root и неофициальная система могут необратимо изменить Knox Warranty Bit. Сервисы Knox и данные защищённых рабочих пространств могут стать недоступны.",32,118,664,96,11);
 L(f,enabling?"Режим откроет Root, прошивки и полную консоль только для выбранного телефона. Он не отключает Knox и не разблокирует загрузчик.":"LoliTool оставляет доступ к диагностике ADB. Root и кастомные ОС закрыты. Для их включения откройте «Настройки» и подтвердите риск.",32,212,665,66,10);
 var cancel=B(f,enabling?"Отмена":"Оставить только ADB",32,340,245,delegate{f.DialogResult=DialogResult.Cancel;});f.CancelButton=cancel;
 if(enabling){
 var agree=Put(f,new Switch{Text="Я понимаю риски и беру ответственность на себя",ForeColor=Color.White},33,284,660,43);
 var yes=B(f,"Включить super-dev",407,340,293,delegate{if(agree.Checked)f.DialogResult=DialogResult.OK;});
 yes.Enabled=false;yes.ForeColor=Color.Gray;
 agree.CheckedChanged+=delegate{yes.Enabled=agree.Checked;yes.BackColor=agree.Checked?Color.FromArgb(255,178,97):card;yes.ForeColor=agree.Checked?Color.Black:Color.Gray;};
 }else{
 var settings=B(f,"Открыть настройки",407,340,293,delegate{f.DialogResult=DialogResult.OK;});settings.BackColor=Color.FromArgb(255,178,97);settings.ForeColor=Color.Black;
 L(f,"Причина ограничения    •    Knox-Samsung",32,282,670,39,10,true);
 }
 if(f.ShowDialog(this)!=DialogResult.OK)return;
 if(!enabling){Page(4);return;}
 if(selected==Serial()&&selected==checkedSerial&&samsung){consentSerial=selected;UpdateProtection();status.Text="super-dev включён до обновления списка или смены устройства.";}
 }}
 bool AllowAdvanced(){
 if(!Restricted)return true;
 status.Text=samsung?"Knox-Samsung    /    Откройте настройки → mode super-dev.":"Производитель не определён. Обновите список устройств.";
 return false;
 }
 static bool Diagnostic(string input,int kind){
 if(kind==2)return false;
 string s=input.Trim();
 if(kind==1){
 s=Regex.Replace(s,@"^adb(?:\.exe)?\s+","",RegexOptions.IgnoreCase);
 if(Regex.IsMatch(s,@"\A(?:devices(?: -l)?|version|help|start-server|kill-server|get-state|get-serialno|get-devpath|unroot|logcat -d|reboot|bugreport)\z"))return true;
 if(!s.StartsWith("shell "))return false;
 s=s.Substring(6).Trim();
 }
 return Regex.IsMatch(s,@"\A(?:id|whoami|uptime|date|df(?: -h)?|uname(?: -a)?|getprop(?: [a-zA-Z0-9._-]+)?|dumpsys (?:battery|display|meminfo|power|wifi)|wm (?:size|density)|pm list packages(?: -3)?|logcat -d)\z");
 }
}
