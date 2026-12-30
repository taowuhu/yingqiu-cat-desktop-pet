using System;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Input;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using System.Diagnostics;
using System.Runtime.InteropServices;

internal static class Rhythm {
    [StructLayout(LayoutKind.Sequential)]
    struct Device {public ushort page,usage;public uint flags;public IntPtr target;}
    [DllImport("user32.dll",SetLastError=true)]
    static extern bool RegisterRawInputDevices(Device[] devices,uint count,uint size);
    // 64-bit RAWINPUTHEADER = 24 bytes. Only expose the device type and
    // RAWKEYBOARD.Flags field. No key identity is used by the animation.
    [StructLayout(LayoutKind.Explicit,Size=48)]
    struct EventData {
        [FieldOffset(0)] public uint type;
        [FieldOffset(26)] public ushort flags;
    }
    [DllImport("user32.dll")]
    static extern uint GetRawInputData(IntPtr handle,uint command,out EventData data,ref uint size,uint header);
    public static bool Switch(IntPtr target,bool on) {
        Device device=new Device{page=1,usage=6,flags=on?0x100u:1u,target=on?target:IntPtr.Zero};
        return RegisterRawInputDevices(new Device[]{device},1,(uint)Marshal.SizeOf(typeof(Device)));
    }
    public static bool IsDown(IntPtr handle) {
        uint size=48;
        EventData data;
        uint bytes=GetRawInputData(handle,0x10000003,out data,ref size,24);
        return bytes>=40 && bytes<=48 && data.type==1 && (data.flags & 1)==0;
    }
}

public class CatView : FrameworkElement {
    readonly Tabby art=new Tabby();
    readonly Stopwatch time=Stopwatch.StartNew();
    readonly DispatcherTimer timer=new DispatcherTimer(DispatcherPriority.Render);
    double lastLeft=-10,lastRight=-10,lastPet=-10,lastAction,lastSignal=-10;
    bool nextLeft=true;
    public bool Linked,Received;
    public void SetLinked(bool enabled){
        Linked=enabled;Received=false;lastSignal=-10;lastAction=Now;lastPet=-10;
        InvalidateVisual();
    }
    public void OnKeyboardPress(){
        if(!Linked)return;
        lastSignal=Now;Received=true;Tap();
    }
    double Now {get{return time.Elapsed.TotalSeconds;}}
    public CatView() {
        Width=320;Height=348;
        RenderOptions.SetBitmapScalingMode(this,BitmapScalingMode.HighQuality);Cursor=Cursors.Hand;
        timer.Tick+=delegate{InvalidateVisual();};
        Loaded+=delegate{timer.Start();};
        Unloaded+=delegate{timer.Stop();};
        Pace(50);
    }
    void Pace(int ms){ if(timer.Interval.TotalMilliseconds!=ms)timer.Interval=TimeSpan.FromMilliseconds(ms); }
    public void Tap() {
        double t=Now;
        if(t-Math.Max(lastLeft,lastRight)<.048)return;
        if(nextLeft) lastLeft=t;else lastRight=t;
        nextLeft=!nextLeft;
        lastPet=-10;
        lastAction=t;
        Pace(16);InvalidateVisual();
    }
    public void Pet(){lastPet=lastAction=Now;Pace(16);InvalidateVisual();}
    public void Rest(){lastPet=lastLeft=lastRight=-10;lastAction=Now-40;InvalidateVisual();}
    protected override void OnRender(DrawingContext dc){
        double t=Now;
        art.Draw(dc,t,t-lastLeft,t-lastRight,t-lastPet,t-lastAction,Linked,Received,t-lastSignal);
        Pace(t-lastAction<1.3?24:(t-lastAction>40?120:85));
    }
}

public class PetWindow : Window {
    readonly CatView cat=new CatView();
    readonly MenuItem sync=new MenuItem();
    HwndSource source;
    bool pressed,drag;
    Point start;
    double oldX,oldY;
    readonly ContextMenu menu=new ContextMenu{FontSize=14,Padding=new Thickness(4)};
    void Item(string title,Action click) {
        MenuItem m=new MenuItem{Header=title};
        m.Click+=delegate{click();};menu.Items.Add(m);
    }
    void KeepVisible(){
        if(source==null || source.IsDisposed)return;
        var area=System.Windows.Forms.Screen.FromHandle(source.Handle).WorkingArea;
        Matrix matrix=source.CompositionTarget.TransformFromDevice;
        Point a=matrix.Transform(new Point(area.Left,area.Top));
        Point b=matrix.Transform(new Point(area.Right,area.Bottom));
        Left=Math.Max(a.X,Math.Min(Left,b.X-Width));
        Top=Math.Max(a.Y,Math.Min(Top,b.Y-Height));
    }
    void SetSize(double factor){
        double x=Left+Width/2,y=Top+Height;
        Width=320*factor;Height=348*factor;
        if(!double.IsNaN(x)){Left=x-Width/2;Top=y-Height;KeepVisible();}
    }
    void Label(){
        sync.Header=cat.Linked?"关闭键盘跟打":"开启键盘跟打";
        cat.ToolTip=cat.Linked?"点下方按钮暂停 · 右键可退出":"点下方按钮开启跟打 · 按住可拖动";
    }
    public PetWindow(){
        Title="猫咪同桌 · 写实版";
        WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;
        Background=Brushes.Transparent;AllowsTransparency=true;
        ShowActivated=false;ShowInTaskbar=false;Topmost=true;
        WindowStartupLocation=WindowStartupLocation.Manual;
        Width=288;Height=313.2;
        Left=SystemParameters.WorkArea.Right-Width-22;
        if(Process.GetProcessesByName("猫咪同桌").Length>0)Left=Math.Max(SystemParameters.WorkArea.Left,Left-310);
        Top=SystemParameters.WorkArea.Bottom-Height-12;
        Content=new Viewbox{Child=cat};
        ToolTipService.SetInitialShowDelay(cat,1200);
        ToolTipService.SetShowDuration(cat,2500);
        Label();
        sync.Click+=delegate{
            if(!Rhythm.Switch(source.Handle,!cat.Linked)){
                MessageBox.Show("切换跟打失败，请退出后重新打开。","猫咪同桌");return;
            }
            cat.SetLinked(!cat.Linked);Label();
        };
        menu.Items.Add(sync);
        Item("摸摸头",cat.Pet);
        Item("打个盹",cat.Rest);
        menu.Items.Add(new Separator());
        Item("小号",delegate{SetSize(.68);});
        Item("中号",delegate{SetSize(.9);});
        Item("大号",delegate{SetSize(1.2);});
        menu.Items.Add(new Separator());
        Item("退出猫咪同桌",Close);
        cat.ContextMenu=menu;
        cat.MouseLeftButtonDown+=delegate(object o,MouseButtonEventArgs e){
            start=cat.PointToScreen(e.GetPosition(cat));oldX=Left;oldY=Top;
            drag=false;pressed=cat.CaptureMouse();e.Handled=true;
        };
        cat.MouseMove+=delegate(object o,MouseEventArgs e){
            if(!pressed || e.LeftButton!=MouseButtonState.Pressed)return;
            Vector delta=source.CompositionTarget.TransformFromDevice.Transform(cat.PointToScreen(e.GetPosition(cat))-start);
            if(delta.Length>4)drag=true;
            if(drag){Left=oldX+delta.X;Top=oldY+delta.Y;}
        };
        cat.LostMouseCapture+=delegate{pressed=false;};
        cat.MouseLeftButtonUp+=delegate(object o,MouseButtonEventArgs e){
            if(!pressed)return;
            Point pos=e.GetPosition(cat);
            cat.ReleaseMouseCapture();
            if(drag)KeepVisible();else ClickAt(pos);
            e.Handled=true;
        };
    }
    internal void ClickAt(Point pos){
        if(Tabby.Button.Contains(pos)) sync.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        else if(pos.Y>=250)cat.Tap();
        else cat.Pet();
    }
    protected override void OnSourceInitialized(EventArgs e){
        base.OnSourceInitialized(e);
        source=HwndSource.FromHwnd(new WindowInteropHelper(this).Handle);
        source.AddHook(Messages);
    }
    IntPtr Messages(IntPtr window,int msg,IntPtr w,IntPtr l,ref bool handled){
        if(msg==0x21){handled=true;return new IntPtr(3);}
        if(msg==0xFF && cat.Linked && Rhythm.IsDown(l))cat.OnKeyboardPress();
        return IntPtr.Zero;
    }
    protected override void OnClosed(EventArgs e){
        if(cat.Linked)Rhythm.Switch(IntPtr.Zero,false);
        source.RemoveHook(Messages);
        base.OnClosed(e);
    }
    [STAThread]public static void Main(){
        bool created;
        using(var guard=new System.Threading.Mutex(true,@"Local\SilverTabbyPhoto_6E7C",out created)){
            if(!created)return;
            new Application().Run(new PetWindow());
            GC.KeepAlive(guard);
        }
    }
}




