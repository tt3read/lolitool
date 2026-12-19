using System;
using System.IO;
using System.Net;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Text.RegularExpressions;
using System.Collections.Generic;
partial class LoliTool {
 public class BuildInfo{
 public string filename{get;set;} public string url{get;set;} public string download{get;set;} public string sha256{get;set;} public long size{get;set;}
 public override string ToString(){return filename+"     ·     "+(size/1048576)+" МБ";}
 }
 public class Nightly{public BuildInfo[] files{get;set;}}
 public class Cr{public BuildInfo[] response{get;set;}}
 public class Asset{public string name{get;set;} public string digest{get;set;} public string browser_download_url{get;set;}}
 public class Release{public Asset[] assets{get;set;}}
 class Http:WebClient{
 public Http(){Encoding=Encoding.UTF8;Headers["User-Agent"]="LoliTool/3.0";}
 protected override WebRequest GetWebRequest(Uri uri){var r=base.GetWebRequest(uri);r.Timeout=18000;return r;}
 }
 static async Task<T> Json<T>(string addr){
 using(var h=new Http())return new JavaScriptSerializer().Deserialize<T>(await h.DownloadStringTaskAsync(addr));
 }
 static string Family(string device){
 switch(device){case "curtana":case "joyeuse":case "excalibur":case "gram":return "miatoll";default:return device;}
 }
 static async Task<List<BuildInfo>> Fetch(string code,bool lineage){
 var list=new List<BuildInfo>();
 try{
 if(lineage){
 var data=await Json<Nightly[]>("https://download.lineageos.org/api/v2/devices/"+code+"/builds");
 foreach(var release in data)foreach(var f in release.files)if(f.filename.EndsWith("-signed.zip")&&list.Count<3)list.Add(f);
 }else{
 var data=await Json<Cr>("https://raw.githubusercontent.com/crdroidandroid/android_vendor_crDroidOTA/HEAD/"+code+".json");
 foreach(var f in data.response){f.url=f.download;
 if(f.url!=null&&f.url.StartsWith("https://sourceforge.net/projects/crdroid/files/"))f.url=f.url.Replace("https://sourceforge.net/projects/crdroid/files/","https://downloads.sourceforge.net/project/crdroid/");
 if(f.url!=null&&f.url.EndsWith("/download"))f.url=f.url.Substring(0,f.url.Length-9);
 list.Add(f);}
 }
 }catch(WebException e){var resp=e.Response as HttpWebResponse;if(resp==null||resp.StatusCode!=HttpStatusCode.NotFound)throw;}
 list.RemoveAll(f=> (f.filename??"").IndexOf("-"+code+"-",StringComparison.OrdinalIgnoreCase)<0 ||!Regex.IsMatch(f.filename??"",@"^[\w.-]+\.zip$")||!Regex.IsMatch(f.sha256??"","^[0-9a-fA-F]{64}$")||!(f.url??"").StartsWith("https://"));
 return list;
 }
 Picker builds=new Picker();
 Label catalog;
 string deviceCode="";
 int generation;
 void ClearCatalog(){
 generation++;deviceCode="";builds.Items.Clear();url.Clear();hash.Clear();catalog.Text="Подключите телефон для автоматического поиска.";
 }
 async Task Lookup(){
 int id=++generation;
 if(!Regex.IsMatch(deviceCode,@"^[A-Za-z0-9_-]+$"))return;
 builds.Items.Clear();url.Clear();hash.Clear();
 string family=Family(deviceCode);
 catalog.Text="Ищем сборки для "+family+"…";
 var jobs=new[]{Fetch(family,true),Fetch(family,false)};
 int errors=0;
 foreach(var task in jobs){
 try{var data=await task;if(id==generation&&!IsDisposed)foreach(var item in data)builds.Items.Add(item);}
 catch{errors++;}
 }
 if(id!=generation||IsDisposed)return;
 catalog.Text=deviceCode+(deviceCode==family?"":" / "+family)+"   ·   Сборок найдено: "+builds.Items.Count+(errors>0?"   ·   Недоступно каталогов: "+errors:"   ·   LineageOS и crDroid");
 if(builds.Items.Count>0)builds.SelectedIndex=0;else if(errors==0)catalog.Text=family+"   ·   Сборок нет. Можно вставить свою ссылку ниже.";
 }
 void CatalogUI(Control p){
 L(p,"Прошивки",0,0,550,54,24,true);
 B(p,"Обновить",640,7,150,async delegate{await Lookup();});
 catalog=L(p,"Подключите телефон для автоматического поиска.",0,60,780,32,11);
 Drop(builds,p,0,103,790);
 builds.SelectedIndexChanged+=delegate{var f=builds.SelectedItem as BuildInfo;if(f!=null){url.Text=f.url;hash.Text=f.sha256;}};
 L(p,"Ссылка на ZIP",0,148,785,26);url=Tbox(p,178,790);url.TextChanged+=delegate{var f=builds.SelectedItem as BuildInfo;if(f!=null&&url.Text!=f.url){builds.SelectedIndex=-1;hash.Clear();}};
 L(p,"SHA-256   /   Для своей ссылки укажите сумму с сайта разработчика",0,215,790,28);hash=Tbox(p,247,790);
 B(p,"Скачать ZIP",0,300,176,async delegate{await Download();},true);
 B(p,"Отмена",188,300,122,delegate{if(client!=null)client.CancelAsync();});
 Put(p,bar,338,312,452,15);
 progress=L(p,"Сверьте вариант модели с описанием сборки перед установкой. ZIP сохраняется на ПК.",0,354,790,82);
 }
}


