package io.lolitool.patifon;
import java.io.*;
import java.util.*;
import java.util.zip.*;
import java.nio.*;
import java.nio.charset.*;
final class Pack {
 final List<String> steps=new ArrayList<>();
 final Map<String,File> files=new TreeMap<>(String.CASE_INSENSITIVE_ORDER);
 static final String NAME="[\\p{L}\\p{N}_-][\\p{L}\\p{N}_. -]{0,110}\\.(?i:mp4|mp3|wav)";
 static void check(boolean ok,String msg)throws IOException{if(!ok)throw new IOException(msg);}
 static Pack load(InputStream in,File dir)throws IOException{
  Pack p=new Pack();String script=null;int left=128*1024*1024;
  byte[] buf=new byte[32768];
  try(ZipInputStream zip=new ZipInputStream(in)){
   for(ZipEntry e;(e=zip.getNextEntry())!=null;){
    String n=e.getName();boolean text=n.equalsIgnoreCase("script.LPS");
    check(text?script==null:p.files.size()<32&&n.matches(NAME)&&!n.contains("..")&&!p.files.containsKey(n),"Недопустимый файл или повтор имени");
    File f=text?null:File.createTempFile("psz",n.substring(n.lastIndexOf('.')),dir);
    ByteArrayOutputStream bytes=new ByteArrayOutputStream();int size=0;
    try(OutputStream out=text?bytes:new FileOutputStream(f)){
     for(int k;(k=zip.read(buf))!=-1;){size+=k;check(size<=(text?32768:left),"Слишком большой пакет");out.write(buf,0,k);}
    }
    check(size>0,"Пустой файл");
    if(text)script=StandardCharsets.UTF_8.newDecoder().decode(ByteBuffer.wrap(bytes.toByteArray())).toString().replaceFirst("^\\uFEFF","");
    else{left-=size;p.files.put(n,f);}
   }
  }
  check(script!=null,"Нет script.LPS");int time=0;boolean media=false;
  for(String raw:script.split("\n")){
   String s=raw.trim();if(s.isEmpty()||s.startsWith("#"))continue;
   if(s.matches("WAIT [0-9]{1,4}"))time+=Integer.parseInt(s.substring(5));
   else if(s.matches("VIDEOCORDINATE( [0-9]{1,4}){4}")){
    String[] a=s.split(" ");for(int j=3;j<=4;j++){int v=Integer.parseInt(a[j]);check(v>=16&&v<=8192,"Размер от 16 до 8192");}
   }else if(s.startsWith("VIDEO ")||s.startsWith("STARTSOUND ")){
    String name=s.substring(s.indexOf(' ')+1);
    check(p.files.containsKey(name)&&s.startsWith("VIDEO ")==name.toLowerCase(Locale.ROOT).endsWith(".mp4"),"Проверьте медиафайл в PSZ");media=true;
   }else throw new IOException("Этот сценарий требует LoliTool на ПК. На телефоне доступны только видео, звук, координаты и WAIT.");
   p.steps.add(s);check(time<=30000&&p.steps.size()<=40,"Лимит 40 шагов и 30 секунд пауз");
  }
  check(media,"Нет медиа для запуска");return p;
 }
}
