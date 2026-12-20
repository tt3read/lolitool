using System;
using System.Drawing;
using System.Windows.Forms;
using System.Text.RegularExpressions;

partial class LoliTool {
 string checkedSerial=""; Label safetyBadge;
 static bool IsSamsung(string data){
 foreach(string key in new[]{"product.manufacturer","product.brand","product.vendor.manufacturer","product.vendor.brand","product.system.manufacturer","product.system.brand","product.odm.manufacturer","product.odm.brand","build.fingerprint","vendor.build.fingerprint"})
 if(Regex.IsMatch(Prop(data,key).Trim(),@"^samsung(?:$|[\s/._-])",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant))return true;
 return Regex.IsMatch(Prop(data,"product.model").Trim(),@"^(?:SM-|GT-|SCH-|SGH-|SAMSUNG\s)",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
 }
 void ResetProtection(){
 if(training)return;checkedSerial="";safetyBadge.Text="●    ANDROID";safetyBadge.ForeColor=muted;
 }
 void InspectDevice(string data){
 checkedSerial=Serial();
 if(!IsSamsung(data))return;
 safetyBadge.Text="SAMSUNG  /  KNOX";safetyBadge.ForeColor=Color.FromArgb(255,178,97);
 info.Text="Samsung Knox    /    ознакомьтесь с рисками перед изменением системы.";
 using(var f=new Form{Text="Knox-Samsung",ClientSize=new Size(734,387),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.None,BackColor=Color.FromArgb(20,21,26)}){
 DragZone(f);
 L(f,"KNOX-SAMSUNG     /     "+model.Text+"     •     "+Serial(),31,20,674,31,10,true).ForeColor=Color.FromArgb(255,178,97);
 L(f,"УСТРОЙСТВО НЕ ДЛЯ ПРОШИВКИ",28,59,679,55,21,true);
 L(f,"Root и неофициальная система могут необратимо изменить Knox Warranty Bit. Сервисы Knox и данные защищённых рабочих пространств могут стать недоступны.",32,118,664,96,11);
 L(f,"Это предупреждение о риске. LoliTool не проверяет состояние Knox. Перед изменениями сделайте резервную копию данных.",32,216,665,65,10);
 var ok=B(f,"Понятно",467,310,233,delegate{f.Close();});ok.BackColor=accent;ok.ForeColor=Color.Black;f.CancelButton=ok;
 f.ShowDialog(this);
 }}
}


