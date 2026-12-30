using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

// All positions in a 360 x 282 local coordinate system.
public class Tabby {
    DrawingContext d;
    const string Ink = "#392B2B", Stripe = "#6B4939", White = "#FFF8EE";
    static Dictionary<string, Brush> brushes = new Dictionary<string, Brush>();
    static Dictionary<string, Geometry> shapes = new Dictionary<string, Geometry>();
    static Dictionary<string, Pen> pens = new Dictionary<string, Pen>();
    public static Brush Paint(string key) {
        if (key == null) return null;
        Brush b;
        if (!brushes.TryGetValue(key,out b)) {
            string[] a=key.Split('/');
            Color c=(Color)ColorConverter.ConvertFromString(a[0]);
            if(a.Length==1) b=new SolidColorBrush(c);
            else b=new LinearGradientBrush(c,(Color)ColorConverter.ConvertFromString(a[1]),90);
            b.Freeze(); brushes[key]=b;
        }
        return b;
    }
    static Pen Line(string color,double size) {
        if (color==null) return null;
        string id=color+":"+size;
        Pen p;
        if(!pens.TryGetValue(id,out p)) {
            p=new Pen(Paint(color),size){LineJoin=PenLineJoin.Round,StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};
            p.Freeze(); pens[id]=p;
        }
        return p;
    }
    static Geometry Shape(string path) {
        Geometry g;
        if(!shapes.TryGetValue(path,out g)) {g=Geometry.Parse(path);g.Freeze();shapes[path]=g;}
        return g;
    }
    void Path(string path,string fill,string pen=null,double size=3.5) {
        d.DrawGeometry(Paint(fill),Line(pen,size),Shape(path));
    }
    void Stroke(string path,string color,double size) { Path(path,null,color,size); }
    void Oval(double x,double y,double w,double h,string fill,string line=null,double width=2) {
        d.DrawEllipse(Paint(fill),Line(line,width),new Point(x,y),w,h);
    }
    void Box(double x,double y,double w,double h,double r,string fill,string line=null,double width=2) {
        d.DrawRoundedRectangle(Paint(fill),Line(line,width),new Rect(x,y,w,h),r,r);
    }
    void Move(double x,double y){d.PushTransform(new TranslateTransform(x,y));}
    void Flip(int side){d.PushTransform(new ScaleTransform(side,1,166,0));}
    void Pop(){d.Pop();}
    static double Sat(double x){return Math.Min(1,Math.Max(0,x));}
    static double Ease(double x){x=Sat(x);return x*x*(3-2*x);}
    public static double Strike(double age) {
        if(age<0 || age>=.22)return 0;
        if(age<.055)return Ease(age/.055);
        if(age<.10)return 1;
        return 1-Ease((age-.10)/.12);
    }
    void Tail(double t,double energy) {
        d.PushTransform(new RotateTransform(5*Math.Sin(t*1.6)+energy*4*Math.Sin(t*6),255,207));
        const string tail="M237,201 C260,177 301,202 293,158 C289,139 278,124 289,112 C305,95 324,119 331,151 C342,205 295,234 244,230 Z";
        Path(tail,"#BCB6AB/#8F837D",Ink,4.5);
        d.PushClip(Shape(tail));
        Path("M275,101 H333 V134 Q307,126 288,148 Z M290,160 Q309,145 339,148 L339,168 Q313,160 293,175 Z M286,181 Q306,172 334,190 L324,205 Q302,186 278,194 Z M266,187 Q287,197 293,229 L270,238 Q276,211 255,195 Z",Stripe);
        Pop();Pop();
    }
    void Eye(double open,double happy,double look,double down) {
        Move(124,111);
        if(open<.09) {
            Stroke(happy>.3?"M-20,1 Q-4,-15 17,2":"M-20,-3 Q-4,10 17,1",Ink,4.6);
        } else {
            d.PushTransform(new ScaleTransform(1,open));
            const string lid="M-23,-11 Q-2,-24 18,-1 L20,11 Q-13,21 -23,-11 Z";
            Path(lid,"#6D9FC5/#D7F0FA");
            d.PushClip(Shape(lid));
            Oval(-2+look,down,14.4,18.5,"#282428");
            Oval(-8+look,-7+down,4.2,4.2,"#FFFFF8");
            Oval(4+look,4+down,1.7,1.7,"#FFEDD2");
            Pop();
            Stroke(lid,Ink,3.6);
            Stroke("M-26,-13 Q-1,-25 18,-1",Ink,4.8);
            Pop();
        }
        Pop();
    }
    void Face(double t,double alert,double happy,double sleep,double dx,double dy) {
        const string head="M66,85 Q51,51 56,23 Q57,13 69,17 Q92,21 124,49 Q166,39 208,49 C231,28 260,13 270,17 Q282,21 266,85 Q279,104 276,119 L282,128 L275,129 L278,138 Q265,179 179,184 Q166,187 153,184 Q76,182 54,140 L57,133 L49,132 L56,120 Q53,106 66,85 Z";
        Path(head,"#C4A78B/#F6EBDD",Ink,4.6);
        d.PushClip(Shape(head));
        Path("M45,135 Q62,157 112,160 L125,145 Q164,136 207,145 L222,160 Q266,155 287,129 L293,198 H42 Z","#B99A7F");
        Path("M84,141 C108,129 119,122 140,125 Q166,115 192,125 C215,122 226,133 248,141 Q227,175 166,186 Q106,176 84,141 Z","#FFF8EE/#FFFDF8");
        Path("M136,42 Q162,38 191,43 Q179,58 178,73 L174,70 Q170,83 166,89 L161,80 L158,83 Q153,57 136,42 Z","#6A4637");
        // Brown mask patches and a white blaze follow the supplied ragdoll references.
        Path("M61,84 Q83,59 122,73 Q114,92 107,122 Q83,119 60,105 Z","#765142/#B38365");
        Path("M151,43 Q166,35 181,43 Q176,71 175,104 Q169,119 163,108 Q157,76 151,43 Z","#FFFDF7");
        Path("M157,42 Q166,62 164,69 L170,43 Z","#817872");
        double cycle=t%4.8;
        double blink=Ease((cycle-3.95)/.09)*(1-Ease((cycle-4.10)/.13));
        double open=(.55+.45*alert)*(1-blink)*(1-happy)*(1-sleep);
        for(int i=-1;i<=1;i+=2) {
            Flip(i);
            Path("M55,14 Q76,12 124,53 Q82,60 62,96 Z","#6B493C/#B98F73");
            Path("M66,28 Q86,32 111,55 Q85,63 72,80 Q63,55 66,28 Z","#A96F6B/#F5B8A5","#5F4948",2.8);
            Path("M71,72 L70,54 L81,63 L78,52 L96,62 L84,76 Z","#F8DDC6");
            Path("M76,80 Q102,51 135,64 Q145,72 151,99 Q129,84 102,96 L77,93 L88,88 Z","#D6CDC0/#ECE2D1");
            Path("M123,46 Q129,68 146,87 Q133,83 129,74 L131,84 Q119,70 113,45 Z",Stripe);
            Path("M104,52 Q111,63 121,70 Q101,65 94,56 Z","#817774");
            Path("M50,89 Q73,96 96,103 Q77,105 54,103 Z M44,108 Q62,111 88,121 Q71,119 51,125 Z M45,131 Q66,129 88,137 L59,146 Z","#756B67");
            Path("M76,131 Q99,143 123,137 Q111,148 94,148 Q87,143 76,131 Z","#B98D69");
            Path("M94,103 Q117,123 146,109 Q125,147 94,103 Z","#FFF4DE");
            Path("M84,107 Q101,108 113,119 Q105,116 97,116 Z","#675C57");
            Eye(open,happy,i*dx,dy+alert*3.2);
            Oval(98,132,11,4.8,"#60E99781");
            Path("M165,137 Q144,122 127,137 Q112,158 144,161 L166,154 Z",White);
            Oval(131,144,1.5,1.3,"#826D5B");Oval(137,148,1.3,1.2,"#826D5B");
            Pop();
        }
        Pop();
        for(int i=-1;i<=1;i+=2){
            Flip(i);
            Stroke("M117,141 Q79,130 29,137 M114,146 Q71,142 36,157 M118,151 Q85,153 57,171","#B05C4943",3);
            Stroke("M117,140 Q79,129 29,136 M114,145 Q71,141 36,156 M118,150 Q85,152 57,170","#FFF1D7",1.9);
            Pop();
        }
        if(happy>.32)Path("M157,153 Q166,174 175,153 Q168,153 166,148 Z","#F58983",Ink,2.4);
        Stroke("M166,139 V148 Q158,157 150,152 M166,148 Q173,156 182,152",Ink,3.1);
        Path("M155,134 C155,129 177,129 177,134 Q176,138 166,143 Q156,139 155,134 Z","#ED9387/#B85C50",Ink,3);
        Oval(163,134,2.8,1.1,"#FFD1AD");
    }
    void Board(double left,double right,bool linked) {
        Box(31,206,270,54,14,"#528581",Ink,4);
        Box(31,190,270,62,13,"#B3E0CE/#70BAAC",Ink,4);
        Box(39,195,254,51,8,"#467B78");
        for(int row=0;row<3;row++)for(int col=0;col<12;col++) {
            bool space=row==2 && col==3;
            if(row==2 && col>3 && col<9) continue;
            double x=42+20.8*col,y=196+16.2*row,w=space?122:18;
            double hit=(row==1 && col==3)?left:(row==1 && col==8)?right:0;
            string cap=hit>.5?"#FFB345":space?"#FFF1B6":(col==0&&row==0||col==11&&row==1)?"#FF9A7B":(col==0||col==11||row==2)?"#C0EBDD":"#FFFAE9";
            Box(x,y+3,w,12,3.6,"#99A79C",Ink,1.45);
            Box(x,y+hit*3,w,11.5,3.4,cap,Ink,1.45);
            if(space)Box(x+43,y+6,36,1.8,1,"#C3955F");
            else if(col>0&&col<11)Box(x+6,y+4+hit*3,6,1.7,1,"#99A79C");
        }
        Oval(277,256,4.6,2.7,linked?"#BCFF7D":"#455F5C",Ink,1.4);
    }
    void Paw(int side,double hit,double sleep,double t) {
        Flip(side);
        Oval(113,211,25+hit*2,6,"#533E3733");
        Move(1.8*hit,18.5*hit+5*sleep+.6*Math.Sin(t*2));
        d.PushTransform(new RotateTransform(-9*hit,106,185));
        const string paw="M82,162 Q88,146 110,156 Q124,161 132,176 Q146,195 126,201 Q121,205 113,203 Q101,207 94,201 C79,202 73,181 82,162 Z";
        Path(paw,"#9F9793/#E9DBBE",Ink,4);
        d.PushClip(Shape(paw));
        Path("M74,159 Q94,153 110,167 Q95,163 79,173 Z M74,178 Q86,168 104,173 Q86,175 77,187 Z",Stripe);
        Path("M75,198 Q100,174 136,182 L150,213 H70 Z","#EAD5AF/#F8E5C9");
        Pop();
        Stroke("M94,200 Q91,195 93,189 M112,202 Q109,197 111,191 M126,200 Q126,196 124,192","#5D4941",3.4);
        Pop();Pop();
        if(hit>.55){
            Stroke("M73,201 L65,195 M70,209 L59,210","#FFF6DD",5.5);
            Stroke("M73,201 L65,195 M70,209 L59,210","#EE9356",2.6);
        }
        Pop();
    }
    void Heart(double age,double x,double size){
        if(age<0 || age>1.1)return;
        d.PushOpacity(1-Ease((age-.65)/.45));
        Move(x+5*Math.Sin(age*5),98-age*59);
        size*=Ease(age/.16);
        d.PushTransform(new ScaleTransform(size,size));
        Path("M0,12 C-30,-5 -8,-22 0,-10 C10,-22 30,-5 0,12 Z","#FF8880/#E75766",Ink,2.8);
        Oval(-7,-7,3,1.8,White);
        Pop();Pop();
    }
    public void Draw(DrawingContext dc,double t,double ageL,double ageR,double petAge,double idle,bool linked,double dx,double dy){
        d=dc;
        double left=Strike(ageL),right=Strike(ageR),tap=Math.Max(left,right);
        double alert=1-Ease((Math.Min(ageL,ageR)-.75)/1.25);
        double sleep=Ease((idle-40)/1.4);
        double happy=Ease(petAge/.13)*(1-Ease((petAge-.62)/.5));
        double bob=Math.Sin(t*2.15);
        Oval(173,256,145,11,"#2831242B");
        Tail(t,alert+happy);
        Path("M68,209 Q52,110 164,116 Q276,107 264,211 Z","#8F8480/#C2B5A1",Ink,4.5);
        Path("M116,151 Q166,166 216,151 L206,208 Q190,229 166,236 Q142,229 126,208 Z","#FFF7EC/#FFFDF8");
        Move(dx*.7,1.65*bob+3.8*tap-1.6*happy+14*sleep);
        d.PushTransform(new RotateTransform((left-right)*2.8-4.2*happy+4*sleep,166,147));
        Face(t,alert,happy,sleep,dx,dy);
        Pop();Pop();
        Board(left,right,linked);
        Paw(1,left,sleep,t);Paw(-1,right,sleep,t+.6);
        Heart(petAge,302,1.10);Heart(petAge-.17,36,.65);
        if(sleep>.02){
            d.PushOpacity(sleep);
            Move(285,80+bob*3);
            Stroke("M0,0 H12 L0,13 H12 M12,-28 H30 L12,-9 H30",White,7);
            Stroke("M0,0 H12 L0,13 H12 M12,-28 H30 L12,-9 H30","#494451",3.4);
            Pop();Pop();
        }
    }
}

