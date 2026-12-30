using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Interop;
using System.IO;
using System.Reflection;
using System.Windows.Controls;

class Preview {
    static Tabby art=new Tabby();
    static void Frame(DrawingContext d,double t){
        double l=-10,r=-10;
        for(int i=0;i<14;i++){
            double onset=1+i*.19;
            if(t>=onset){if(i%2==0)l=onset;else r=onset;}
        }
        art.Draw(d,t,t-l,t-r,t<4.1?20:t-4.1,t>=5.5?40+t-5.5:0,t>.52,t>=1,t-Math.Max(l,r));
    }
    static void Render(string file,double[] times,int scale,bool background){
        DrawingVisual visual=new DrawingVisual();
        using(var d=visual.RenderOpen()){
            if(background)d.DrawRectangle(Tabby.Paint("#E5EBDD"),null,new Rect(0,0,320*times.Length,348));
            foreach(double t in times){
                Frame(d,t);d.PushTransform(new TranslateTransform(320,0));
            }
            foreach(double t in times)d.Pop();
        }
        var bmp=new RenderTargetBitmap(320*scale*times.Length,348*scale,96*scale,96*scale,PixelFormats.Pbgra32);
        bmp.Render(visual);
        var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bmp));
        using(var f=File.Create(file))png.Save(f);
    }
    static void IconFile(){
        var v=new DrawingVisual();
        using(var d=v.RenderOpen()){
            d.PushTransform(new TranslateTransform(-32,-12));
            art.Draw(d,0,1,10,10,0,false,false,10);
            d.Pop();
        }
        var bmp=new RenderTargetBitmap(256,256,96,96,PixelFormats.Pbgra32);
        bmp.Render(v);
        var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bmp));
        using(var stream=new MemoryStream()){
            png.Save(stream);
            using(var writer=new BinaryWriter(File.Create(@"源码\Tabby.ico"))){
                writer.Write(new byte[]{0,0,1,0,1,0,0,0,0,0,1,0,32,0});
                writer.Write((int)stream.Length);writer.Write(22);writer.Write(stream.ToArray());
            }
        }
    }
    [STAThread] static void Main(string[] args){
        try { Run(args); } catch(Exception ex) { while(ex!=null){Console.WriteLine(ex.GetType().Name); Console.WriteLine(ex.Message);Console.WriteLine(ex.StackTrace);ex=ex.InnerException;} Environment.ExitCode=1; } } static void Run(string[] args){ if(args.Length==1 && args[0]=="check"){
            Console.WriteLine("app");var app=new Application();
            Console.WriteLine("window");var window=new PetWindow();
            Console.WriteLine("handle");new WindowInteropHelper(window).EnsureHandle();
            var cat=(CatView)((Viewbox)window.Content).Child;
            if(cat.Linked)throw new Exception("input on at startup");
            var sync=(MenuItem)cat.ContextMenu.Items[0];
            window.ClickAt(new Point(160,320));
            if(!cat.Linked||cat.Received)throw new Exception("register");
            cat.OnKeyboardPress();
            if(!cat.Received)throw new Exception("animated input");
            sync.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
            cat.OnKeyboardPress();if(cat.Linked||cat.Received)throw new Exception("unregister");
            Console.WriteLine("PASS hidden window + opt-in register and unregister");
            cat.Pet();cat.Rest();cat.Tap();
            if(Tabby.Pose(1,.05,2,3,0)!=1||Tabby.Pose(1,1,.05,3,0)!=2||Tabby.Pose(1,.18,1,3,0)!=0||Tabby.Pose(1,3,3,4,42)!=3)throw new Exception("pose");
            window.Opacity=0; window.Show(); window.UpdateLayout();
            foreach(int index in new int[]{4,5,6}){
                ((MenuItem)cat.ContextMenu.Items[index]).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
                window.UpdateLayout();
            }
            if(window.Width!=384)throw new Exception("resize");
            window.Close();
            Console.WriteLine("PASS pet, rest, strike envelope, show, resize, close");
            return;
        }
        IconFile();Render("动作预览.png",new[]{.3,1.075,1.26,4.55},1,true);
        Render("小猫.png",new[]{1.25},2,false);
        if(args.Length>0){
            Directory.CreateDirectory("frames");
            for(int i=0;i<192;i++)Render("frames/"+i.ToString("D3")+".png",new[]{i/24.0},1,true);
        }
    }
}




