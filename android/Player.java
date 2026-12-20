package io.lolitool.patifon;
import android.app.*;
import android.content.*;
import android.graphics.*;
import android.media.*;
import android.view.*;
import android.widget.*;
import android.os.*;
import java.io.*;
import java.util.*;

public class Player extends Activity {
 FrameLayout stage;VideoView video;MediaPlayer sound;TextView status;Button play,open;
 Handler clock=new Handler(Looper.getMainLooper());Pack pack;File folder;
 int x,y,w,h,step;boolean loading;String session;
 int dp(int v){return Math.round(v*getResources().getDisplayMetrics().density);}
 TextView label(String t,int size,int color){
  TextView v=new TextView(this);v.setText(t);v.setTextSize(size);v.setTextColor(color);return v;
 }
 Button button(String text,int bg){
  Button b=new Button(this);b.setText(text);b.setAllCaps(false);b.setTextColor(Color.WHITE);
  android.graphics.drawable.GradientDrawable d=new android.graphics.drawable.GradientDrawable();d.setColor(bg);d.setCornerRadius(dp(14));b.setBackground(d);return b;
 }
 protected void onCreate(Bundle b){
  super.onCreate(b);
  getWindow().setStatusBarColor(Color.BLACK);
  LinearLayout root=new LinearLayout(this);root.setOrientation(1);root.setBackgroundColor(0xff08080c);
  root.setOnApplyWindowInsetsListener((v,i)->{v.setPadding(dp(14),i.getSystemWindowInsetTop()+dp(8),dp(14),i.getSystemWindowInsetBottom()+dp(12));return i;});
  TextView head=label("Патифон   /   LoliTool",21,0xffffffff);head.setTypeface(Typeface.DEFAULT_BOLD);root.addView(head,-1,dp(42));
  stage=new FrameLayout(this);stage.setBackgroundColor(Color.BLACK);root.addView(stage,new LinearLayout.LayoutParams(-1,0,1));
  TextView mark=label("PSZ",46,0xff292932);mark.setGravity(Gravity.CENTER);mark.setTypeface(Typeface.DEFAULT_BOLD);stage.addView(mark,-1,-1);
  stage.addOnLayoutChangeListener((v,a,c,d,e,f,g,i,j)->place());
  status=label("Выберите .PSZ с видео или звуком",14,0xffdddded);status.setGravity(Gravity.CENTER_VERTICAL);root.addView(status,-1,dp(82));
  LinearLayout bar=new LinearLayout(this);root.addView(bar,-1,dp(54));
  open=button("Открыть",0xff282830);play=button("Пуск",0xffb62041);Button halt=button("Стоп",0xff282830);
  for(Button z:new Button[]{open,play,halt}){LinearLayout.LayoutParams lp=new LinearLayout.LayoutParams(0,-1,1);lp.setMargins(dp(3),0,dp(3),0);bar.addView(z,lp);}
  play.setEnabled(false);play.setAlpha(.45f);
  open.setOnClickListener(v->{stop();session=null;startActivityForResult(new Intent(Intent.ACTION_OPEN_DOCUMENT).addCategory(Intent.CATEGORY_OPENABLE).setType("*/*"),1);});
  play.setOnClickListener(v->{if(pack!=null&&!loading){stop();session=null;step=0;next();}});
  halt.setOnClickListener(v->{stop();session=null;status.setText("Остановлено");});
  setContentView(root);remote(getIntent());
 }
 void clear(File dir){if(dir==null)return;File[] list=dir.listFiles();if(list!=null)for(File f:list)f.delete();dir.delete();}
 protected void onActivityResult(int request,int result,Intent data){
  super.onActivityResult(request,result,data);
  if(request!=1||result!=RESULT_OK||data==null||data.getData()==null)return;
  loading=true;open.setEnabled(false);play.setEnabled(false);play.setAlpha(.45f);pack=null;clear(folder);
  final File dir=folder=new File(getCacheDir(),"show-"+UUID.randomUUID());dir.mkdir();status.setText("Проверяем пакет…");
  new Thread(()->{
   try(InputStream in=getContentResolver().openInputStream(data.getData())){
    Pack ready=Pack.load(in,dir);
    runOnUiThread(()->{if(isDestroyed()){clear(dir);return;}pack=ready;play.setEnabled(true);play.setAlpha(1);status.setText("Готово   •   "+ready.files.size()+" медиа   /   "+ready.steps.size()+" шагов\nНажмите «Пуск»");});
   }catch(Exception e){clear(dir);runOnUiThread(()->status.setText("Ошибка. "+e.getMessage()));}
   finally{runOnUiThread(()->{loading=false;open.setEnabled(true);});}
  }).start();
 }
 void stop(){
  clock.removeCallbacksAndMessages(null);x=y=w=h=0;
  if(video!=null){video.stopPlayback();stage.removeView(video);video=null;}
  if(sound!=null){sound.release();sound=null;}
 }
 void place(){
  if(video==null||stage.getWidth()==0||stage.getHeight()==0)return;
  int sw=stage.getWidth(),sh=stage.getHeight(),left=Math.min(dp(x),sw-1),top=Math.min(dp(y),sh-1);
  float scale=w==0?1:Math.min(1f,Math.min((sw-left)/(float)dp(w),(sh-top)/(float)dp(h)));
  FrameLayout.LayoutParams lp=new FrameLayout.LayoutParams(w==0?sw:Math.max(1,Math.round(dp(w)*scale)),h==0?sh:Math.max(1,Math.round(dp(h)*scale)));
  lp.leftMargin=left;lp.topMargin=top;
  if(w==0)lp.gravity=Gravity.CENTER;video.setLayoutParams(lp);
 }
 void coords(String s){String[] a=s.split(" ");x=Integer.parseInt(a[1]);y=Integer.parseInt(a[2]);w=Integer.parseInt(a[3]);h=Integer.parseInt(a[4]);place();}
 void fail(){stop();status.setText("Не удалось воспроизвести файл. Проверьте кодек.");}
 void show(File f,boolean movie,boolean temporary)throws Exception{
  if(movie){
   if(video!=null){video.stopPlayback();stage.removeView(video);}
   VideoView v=video=new VideoView(this);stage.addView(v);place();
   v.setOnErrorListener((m,a,b)->{if(temporary)f.delete();if(video==v)fail();return true;});
   v.setOnPreparedListener(m->{if(temporary)f.delete();if(video==v)v.start();});
   v.setVideoPath(f.getAbsolutePath());
  }else{
   if(sound!=null)sound.release();MediaPlayer p=sound=new MediaPlayer();
   p.setOnErrorListener((m,a,b)->{if(sound==p)fail();return true;});
   p.setDataSource(f.getAbsolutePath());if(temporary)f.delete();
   p.setOnPreparedListener(m->{if(sound==p)m.start();});p.prepareAsync();
  }
 }
 void next(){
  try{
   while(step<pack.steps.size()){
    String s=pack.steps.get(step++);status.setText("Патифон   /   "+step+" из "+pack.steps.size());
    if(s.startsWith("WAIT ")){clock.postDelayed(this::next,Integer.parseInt(s.substring(5)));return;}
    if(s.startsWith("VIDEOCORDINATE "))coords(s);
    else show(pack.files.get(s.substring(s.indexOf(' ')+1)),s.startsWith("VIDEO "),false);
   }
   status.setText("Все шаги выполнены   •   «Пуск» для повтора");
  }catch(Exception e){fail();}
 }
 protected void onNewIntent(Intent i){super.onNewIntent(i);remote(i);}
 void remote(Intent i){
  if(loading||!"io.lolitool.patifon.SHOW".equals(i.getAction()))return;
  try{
   String id=i.getStringExtra("session"),cmd=i.getStringExtra("step");
   if(id==null||!id.matches("[0-9a-f]{32}")||cmd==null)return;
   if("begin".equals(cmd)){stop();session=id;getExternalFilesDir(null);status.setText("LoliTool   /   подключено");return;}
   if(!id.equals(session))return;
   if("stop".equals(cmd)){stop();session=null;status.setText("Остановлено");return;}
   if(cmd.matches("VIDEOCORDINATE( [0-9]{1,4}){4}")){coords(cmd);return;}
   if(!cmd.matches(id+"_[0-9]{1,2}\\.(mp4|mp3|wav)"))return;
   File base=getExternalFilesDir(null);if(base==null)throw new IOException();
   File f=new File(base,cmd);if(!f.isFile()||f.length()>134217728)throw new IOException();
   show(f,cmd.endsWith(".mp4"),true);status.setText("Воспроизведение с LoliTool");
  }catch(Exception e){fail();}
 }
 protected void onStop(){super.onStop();stop();session=null;}
 protected void onDestroy(){stop();if(!loading)clear(folder);super.onDestroy();}
}
