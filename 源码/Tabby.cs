using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Globalization;
using System.Collections.Generic;

public class Tabby {
    const int side=627;
    readonly BitmapSource[] pose=new BitmapSource[4];
    readonly Dictionary<string,FormattedText> labels=new Dictionary<string,FormattedText>();
    static readonly Dictionary<string,Brush> colors=new Dictionary<string,Brush>();
    public static Brush Paint(string hex) {
        Brush b;
        if(!colors.TryGetValue(hex,out b)) {
            b=new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
            b.Freeze();colors[hex]=b;
        }
        return b;
    }
    public Tabby(){
        using(Stream stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Cat.png")){
            var sheet=BitmapFrame.Create(stream,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad);
            for(int i=0;i<4;i++){
                pose[i]=new CroppedBitmap(sheet,new Int32Rect((i%2)*side,(i/2)*side,side,side));
                pose[i].Freeze();
            }
        }
    }
    void Text(DrawingContext d,string content,double x,double y){
        FormattedText f;
        if(!labels.TryGetValue(content,out f)){
            f=new FormattedText(content,CultureInfo.GetCultureInfo("zh-CN"),FlowDirection.LeftToRight,
              new Typeface(new FontFamily("Microsoft YaHei UI"),FontStyles.Normal,FontWeights.SemiBold,FontStretches.Normal),16,Brushes.White,1.0);
            labels[content]=f;
        }
        d.DrawText(f,new Point(x-f.Width/2,y-f.Height/2));
    }
    static readonly Geometry heart=Geometry.Parse("M0,12 C-30,-5 -8,-22 0,-10 C10,-22 30,-5 0,12 Z");
    void Love(DrawingContext d,double t,double x,double y,double size){
        if(t<0||t>=1.2)return;
        d.PushOpacity(Math.Min(1,Math.Min(t*8,(1.2-t)*3)));
        d.PushTransform(new TranslateTransform(x+4*Math.Sin(6*t),y-50*t));
        d.PushTransform(new ScaleTransform(size,size));
        d.DrawGeometry(Paint("#FA8178"),new Pen(Brushes.White,2.1),heart);
        d.Pop();d.Pop();d.Pop();
    }
    public static readonly Rect Button=new Rect(72,302,176,41);
    public static int Pose(double t,double l,double r,double pet,double idle) {
        if(idle>=40 || pet<1.05)return 3;
        if(Math.Min(l,r)<.105)return l<r?1:2;
        if(Math.Min(l,r)>1 && t%5.2>=5.04)return 3;
        return 0;
    }
    public void Draw(DrawingContext d,double t,double l,double r,double pet,double idle,bool linked,bool received,double signal){
        int p=Pose(t,l,r,pet,idle);
        // Registration offsets align the front of the keyboard between exposures.
        double x=p==1?.45:p==2?-.45:0;
        double y=p==1?-.45:p==3?.45:0;
        d.DrawImage(pose[p],new Rect(6+x,-4+y,308,308));
        Love(d,pet,274,102,1);Love(d,pet-.15,42,125,.67);
        if(idle>=40){
            double shift=2*Math.Sin(3*t);
            var ink=new Pen(Paint("#544739"),2.3){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};
            var light=new Pen(Brushes.White,5.6){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};
            d.PushTransform(new TranslateTransform(266,75+shift));
            var z=Geometry.Parse("M0,0 H9 L0,10 H9 M11,-20 H25 L11,-5 H25");
            d.DrawGeometry(null,light,z);d.DrawGeometry(null,ink,z);d.Pop();
        }
        if(linked && signal>=.10 && signal<.27){
            double k=Math.Max(0,1-(signal-.10)/.17);
            d.PushOpacity(k);
            d.DrawRoundedRectangle(Paint("#F9C567"),null,new Rect(l<r?85:199,274,36,5),2,2);
            d.Pop();
        }
        d.DrawRoundedRectangle(Paint(linked?"#F2225648":"#F331353C"),new Pen(Paint("#AFF5F5EB"),1.3),Button,21,21);
        var led=new Point(94,322.5);
        if(linked && received && signal<.24)d.DrawEllipse(Paint("#5547F7B1"),null,led,10,10);
        d.DrawEllipse(Paint(linked?"#81F3B5":"#FFD088"),null,led,5,5);
        Text(d,!linked?"开启键盘跟打":received?"跟打中 · 暂停":"已开启 · 试打字",170,322);
    }
}

