using System.Drawing.Drawing2D;

namespace DNSphere;

public class BodyPanel : Panel
{
    public BodyPanel()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    public override Color BackColor
    {
        get => ThemeManager.Current.BodyAt(0.5F);
        set { Invalidate(); }
    }

    public Color ColorAtY(int y)
    {
        float t = Height <= 0 ? 0F : y / (float)Height;
        return ThemeManager.Current.BodyAt(t);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width <= 0 || Height <= 0) return;
        using var br = new LinearGradientBrush(ClientRectangle, ThemeManager.Current.BodyTop, ThemeManager.Current.BodyBottom, 90F);
        e.Graphics.FillRectangle(br, ClientRectangle);
    }
}

public class SolidPanel : Panel
{
    private ThemeRole _role = ThemeRole.Bar;

    public ThemeRole Role
    {
        get => _role;
        set { _role = value; Invalidate(); }
    }

    public Color FillColor
    {
        get => ThemeManager.Current.Fill(_role);
        set { Invalidate(); }
    }

    public override Color BackColor
    {
        get => FillColor;
        set { Invalidate(); }
    }

    public SolidPanel()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnPaint(PaintEventArgs e) => e.Graphics.Clear(FillColor);
}

public class BoxPanel : Panel
{
    private ThemeRole _role = ThemeRole.Adapters;

    public int Radius { get; set; } = 16;

    public ThemeRole Role
    {
        get => _role;
        set { _role = value; Invalidate(); }
    }

    public Color BorderColor
    {
        get => ThemeManager.Current.Border(_role);
        set { Invalidate(); }
    }

    public Color FillColor
    {
        get => ThemeManager.Current.Fill(_role);
        set { Invalidate(); }
    }

    public override Color BackColor
    {
        get => FillColor;
        set { Invalidate(); }
    }

    public Color StripeColor { get; set; } = Color.Empty;

    public BoxPanel()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        if (Width <= 0 || Height <= 0) return;
        using var path = RoundRect(new Rectangle(0, 0, Width, Height), Radius);
        var old = Region;
        Region = new Region(path);
        old?.Dispose();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        if (StripeColor != Color.Empty)
        {
            using var sb = new SolidBrush(StripeColor);
            g.FillRectangle(sb, 0, 0, 6, Height);
        }

        using var path = RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), Radius);
        using var pen = new Pen(BorderColor, 1.4F);
        g.DrawPath(pen, path);
    }

    private static GraphicsPath RoundRect(Rectangle r, int radius)
    {
        int d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}

public class ThemeFlowPanel : FlowLayoutPanel
{
    private ThemeRole _role = ThemeRole.Adapters;

    public ThemeRole Role
    {
        get => _role;
        set { _role = value; Invalidate(); }
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool ShowScrollBar(IntPtr hWnd, int wBar, bool bShow);
    private const int SB_HORZ = 0;
    private const int WM_NCCALCSIZE = 0x0083;

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_NCCALCSIZE && IsHandleCreated) ShowScrollBar(Handle, SB_HORZ, false);
        base.WndProc(ref m);
    }

    public ThemeFlowPanel()
    {
        DoubleBuffered = true;
    }

    public Color FillColor
    {
        get => ThemeManager.Current.Fill(_role);
        set { Invalidate(); }
    }

    public override Color BackColor
    {
        get => FillColor;
        set { Invalidate(); }
    }
}

public class ThemeTablePanel : TableLayoutPanel
{
    private ThemeRole _role = ThemeRole.Actions;

    public ThemeRole Role
    {
        get => _role;
        set { _role = value; Invalidate(); }
    }

    public ThemeTablePanel() { DoubleBuffered = true; }

    public Color FillColor
    {
        get => ThemeManager.Current.Fill(_role);
        set { Invalidate(); }
    }

    public override Color BackColor
    {
        get => FillColor;
        set { Invalidate(); }
    }
}

public static class ThemeGuard
{
    public static Action Pin(Label l, Func<Color> back, Func<Color> fore)
    {
        void Fix()
        {
            var b = back();
            var f = fore();
            if (l.BackColor != b) l.BackColor = b;
            if (l.ForeColor != f) l.ForeColor = f;
        }
        l.BackColorChanged += (s, e) => Fix();
        l.ForeColorChanged += (s, e) => Fix();
        Fix();
        return Fix;
    }
}

public enum StatusKind { Neutral, Ok, Error }

public class StatusRenderer : ToolStripProfessionalRenderer
{
    public StatusKind Kind { get; set; } = StatusKind.Neutral;

    public StatusRenderer()
    {
        RoundedEdges = false;
    }

    protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
    {
        var g = e.Graphics;
        using (var b = new SolidBrush(ThemeManager.Current.BarColor))
            g.FillRectangle(b, e.AffectedBounds);

        Color fill, border;
        var th = ThemeManager.Current;
        switch (Kind)
        {
            case StatusKind.Ok: fill = th.OkFill; border = th.OkBorder; break;
            case StatusKind.Error: fill = th.ErrFill; border = th.ErrBorder; break;
            default: fill = th.NeutralFill; border = th.NeutralBorder; break;
        }

        var r = new Rectangle(16, 4, e.ToolStrip.Width - 16 - 12 - 1, e.ToolStrip.Height - 14);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = RoundRect(r, 12);
        using (var fb = new SolidBrush(fill)) g.FillPath(fb, path);
        using (var pen = new Pen(border, 1.4F)) g.DrawPath(pen, path);
    }

    protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
    {
    }

    private static GraphicsPath RoundRect(Rectangle r, int radius)
    {
        int d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}
