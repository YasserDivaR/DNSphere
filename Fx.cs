using System.Drawing.Drawing2D;

namespace DNSphere;

public sealed class HoverAnim : IDisposable
{
    private readonly System.Windows.Forms.Timer _t = new() { Interval = 15 };
    private readonly Action _redraw;
    private float _target;

    public float Value { get; private set; }

    public HoverAnim(Action redraw)
    {
        _redraw = redraw;
        _t.Tick += (s, e) => Step();
    }

    public void To(bool on)
    {
        _target = on ? 1F : 0F;
        if (!_t.Enabled) _t.Start();
    }

    private void Step()
    {
        float d = _target - Value;
        if (Math.Abs(d) < 0.05F)
        {
            Value = _target;
            _t.Stop();
        }
        else Value += d * 0.4F;
        _redraw();
    }

    public void Dispose()
    {
        _t.Stop();
        _t.Dispose();
    }
}

public static class Fx
{
    public static GraphicsPath RoundRect(Rectangle r, int radius)
    {
        radius = Math.Max(1, Math.Min(radius, Math.Min(r.Width, r.Height) / 2));
        int d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static void Shadow(Graphics g, Rectangle body, int radius, bool dark)
    {
        int a = dark ? 34 : 14;
        for (int i = 3; i >= 1; i--)
        {
            var r = new Rectangle(body.X + (3 - i) / 2, body.Y + i, body.Width - (3 - i), body.Height);
            using var p = RoundRect(r, radius);
            using var b = new SolidBrush(Color.FromArgb(a, 0, 0, 0));
            g.FillPath(b, p);
        }
    }

    public static void Spinner(Graphics g, Rectangle r, Color c, float angle)
    {
        var old = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var p = new Pen(Color.FromArgb(55, c), 2F)) g.DrawEllipse(p, r);
        using (var p = new Pen(c, 2F) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            g.DrawArc(p, r, angle, 95F);
        g.SmoothingMode = old;
    }
}

public class ProgressLine : Control
{
    private readonly System.Windows.Forms.Timer _t = new() { Interval = 16 };
    private float _pos;
    private ThemeRole _role = ThemeRole.Dns;

    public ThemeRole Role
    {
        get => _role;
        set { _role = value; Invalidate(); }
    }

    public ProgressLine()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(200, 3);
        TabStop = false;
        Visible = false;
        _t.Tick += (s, e) =>
        {
            _pos += 0.018F;
            if (_pos > 1.35F) _pos = -0.35F;
            Invalidate();
        };
    }

    public bool Running
    {
        get => _t.Enabled;
        set
        {
            if (value == _t.Enabled) return;
            if (value) { _pos = -0.35F; _t.Start(); Visible = true; }
            else { _t.Stop(); Visible = false; }
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent is BodyPanel bp ? bp.ColorAtY(Top + Height / 2)
                                         : Parent?.BackColor ?? SystemColors.Control);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var th = ThemeManager.Current;
        var c = th.Accent(_role);
        using (var b = new SolidBrush(Color.FromArgb(40, c)))
            g.FillRectangle(b, 0, 0, Width, Height);
        int w = (int)(Width * 0.35F);
        int x = (int)(Width * _pos);
        using var path = Fx.RoundRect(new Rectangle(x, 0, w, Height - 1), Height / 2);
        using var br = new SolidBrush(c);
        g.FillPath(br, path);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { _t.Stop(); _t.Dispose(); }
        base.Dispose(disposing);
    }
}

public class EmptyView : Control
{
    private readonly Font _fIcon = Icons.GetFont(30F);
    private readonly Font _fText = UiFont.GetMedium();
    private ThemeRole _role = ThemeRole.Dns;
    private string _glyph = Icons.Globe;

    public ThemeRole Role
    {
        get => _role;
        set { _role = value; Invalidate(); }
    }

    public string Glyph
    {
        get => _glyph;
        set { _glyph = value; Invalidate(); }
    }

    public EmptyView()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        TabStop = false;
        Visible = false;
    }

    public override string Text
    {
        get => base.Text;
        set { base.Text = value; Invalidate(); }
    }

    protected override void OnParentBackColorChanged(EventArgs e) { Invalidate(); base.OnParentBackColorChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent?.BackColor ?? SystemColors.Control);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var th = ThemeManager.Current;
        var c = th.Accent(_role);

        int d = 68;
        var circle = new Rectangle((Width - d) / 2, Math.Max(4, Height / 2 - d / 2 - 14), d, d);
        using (var b = new SolidBrush(Color.FromArgb(34, c))) g.FillEllipse(b, circle);
        TextRenderer.DrawText(g, _glyph, _fIcon, circle, c,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        TextRenderer.DrawText(g, Text, _fText, new Rectangle(8, circle.Bottom + 6, Width - 16, 26), th.TextSub,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding |
            TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { _fIcon.Dispose(); _fText.Dispose(); }
        base.Dispose(disposing);
    }
}

public class KeysView : Control
{
    private string _title = "";

    public string Title
    {
        get => _title;
        set { _title = value ?? ""; Invalidate(); }
    }

    public (string Key, string Text)[] Items { get; set; } = new (string, string)[0];

    public KeysView()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        TabStop = false;
    }

    protected override void OnParentBackColorChanged(EventArgs e) { Invalidate(); base.OnParentBackColorChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        var th = ThemeManager.Current;
        g.Clear(Parent?.BackColor ?? SystemColors.Control);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        bool rtl = L.Rtl;
        using var fTitle = UiFont.GetMedium();
        using var fKey = UiFont.GetMedium();
        using var fText = UiFont.Get(9F);
        var nf = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;

        TextRenderer.DrawText(g, _title, fTitle, new Rectangle(14, 10, Width - 28, 24), th.LabelColor(ThemeRole.Primary),
            nf | TextFormatFlags.EndEllipsis | (rtl ? TextFormatFlags.Right : TextFormatFlags.Left));

        int n = Items.Length;
        if (n == 0) return;
        int step = Math.Max(40, (Height - 46) / n);
        const int keyH = 22;
        const int keyW = 96;

        for (int i = 0; i < n; i++)
        {
            int y = 44 + i * step;
            int kx = rtl ? Width - 14 - keyW : 14;
            var kr = new Rectangle(kx, y, keyW, keyH);
            using (var p = Fx.RoundRect(kr, 6))
            {
                using (var b = new SolidBrush(AppTheme.Mix(th.Surface, th.A1, th.Dark ? 0.22F : 0.12F))) g.FillPath(b, p);
                using (var pen = new Pen(AppTheme.Mix(th.CardBorder, th.A1, 0.4F), 1F)) g.DrawPath(pen, p);
            }
            TextRenderer.DrawText(g, Items[i].Key, fKey, kr, th.LabelColor(ThemeRole.Primary),
                nf | TextFormatFlags.HorizontalCenter);

            TextRenderer.DrawText(g, Items[i].Text, fText, new Rectangle(14, y + keyH + 2, Width - 28, 18), th.TextSub,
                nf | TextFormatFlags.EndEllipsis | (rtl ? TextFormatFlags.Right : TextFormatFlags.Left));
        }
    }
}

public class PingChart : Control
{
    public List<long> Data { get; set; } = new();
    public int Window { get; set; }

    private bool _live;
    private readonly System.Windows.Forms.Timer _phaseTimer = new() { Interval = 40 };
    private float _phase;

    public bool Live
    {
        get => _live;
        set
        {
            if (_live == value) return;
            _live = value;
            if (value) _phaseTimer.Start(); else _phaseTimer.Stop();
            Invalidate();
        }
    }

    public PingChart()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        TabStop = false;
        _phaseTimer.Tick += (s, e) =>
        {
            _phase += 0.045F;
            if (_phase >= 1F) _phase -= 1F;
            Invalidate();
        };
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _phaseTimer.Stop();
            _phaseTimer.Dispose();
        }
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        var th = ThemeManager.Current;
        g.Clear(Parent?.BackColor ?? SystemColors.Control);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var box = new Rectangle(0, 0, Width - 1, Height - 1);
        using (var p = Fx.RoundRect(box, 10))
        {
            using (var b = new SolidBrush(th.Surface)) g.FillPath(b, p);
            using (var pen = new Pen(th.CardBorder)) g.DrawPath(pen, p);
        }

        using var f = UiFont.Get(8.5F);
        if (Data.Count == 0)
        {
            TextRenderer.DrawText(g, _live ? "..." : L.T("histNone"), f, box, th.TextMuted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            if (_live) DrawLiveTag(g, th, box, f);
            return;
        }

        var ok = Data.Where(v => v >= 0).ToList();
        long max = Math.Max(100, ok.Count > 0 ? ok.Max() : 100);
        max = (long)(Math.Ceiling(max / 50.0) * 50);
        var area = new Rectangle(46, 16, Width - 46 - 18, Height - 16 - 28);

        for (int i = 0; i <= 4; i++)
        {
            int y = area.Bottom - area.Height * i / 4;
            using (var gp = new Pen(Color.FromArgb(40, th.TextMuted))) g.DrawLine(gp, area.X, y, area.Right, y);
            TextRenderer.DrawText(g, (max * i / 4).ToString(), f, new Rectangle(2, y - 8, 40, 16), th.TextMuted,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        }

        int n = Data.Count;
        int span = Window > 1 ? Math.Max(Window, n) : n;
        int off = Window > 1 ? span - n : 0;
        float Xp(int i) => span <= 1 ? area.X + area.Width / 2F : area.X + area.Width * (i + off) / (float)(span - 1);
        float Yp(long v) => area.Bottom - area.Height * Math.Min(v, max) / (float)max;

        var pts = new List<PointF>();
        for (int i = 0; i < n; i++) if (Data[i] >= 0) pts.Add(new PointF(Xp(i), Yp(Data[i])));

        var accent = th.A2;
        if (pts.Count > 1)
        {
            using var fill = new GraphicsPath();
            fill.AddLines(pts.ToArray());
            fill.AddLine(pts[pts.Count - 1], new PointF(pts[pts.Count - 1].X, area.Bottom));
            fill.AddLine(new PointF(pts[pts.Count - 1].X, area.Bottom), new PointF(pts[0].X, area.Bottom));
            fill.CloseFigure();
            using (var b = new SolidBrush(Color.FromArgb(34, accent))) g.FillPath(b, fill);
            using var lp = new Pen(accent, 2F) { LineJoin = LineJoin.Round };
            g.DrawLines(lp, pts.ToArray());
        }

        for (int i = 0; i < n; i++)
        {
            if (Data[i] >= 0)
            {
                Color c = Data[i] < 80 ? th.PingGood : Data[i] < 200 ? th.PingMid : th.PingBad;
                using var b = new SolidBrush(c);
                g.FillEllipse(b, Xp(i) - 3.5F, Yp(Data[i]) - 3.5F, 7, 7);
            }
            else
            {
                using var p = new Pen(th.PingBad, 2F);
                float x = Xp(i), y = area.Bottom - 6;
                g.DrawLine(p, x - 3, y - 3, x + 3, y + 3);
                g.DrawLine(p, x - 3, y + 3, x + 3, y - 3);
            }
        }

        if (_live)
        {
            int last = n - 1;
            if (Data[last] >= 0)
            {
                Color c = Data[last] < 80 ? th.PingGood : Data[last] < 200 ? th.PingMid : th.PingBad;
                float r = 5F + 9F * _phase;
                using var halo = new Pen(Color.FromArgb((int)(190 * (1F - _phase)), c), 2F);
                g.DrawEllipse(halo, Xp(last) - r, Yp(Data[last]) - r, r * 2, r * 2);
            }
            DrawLiveTag(g, th, box, f);
        }
    }

    private void DrawLiveTag(Graphics g, AppTheme th, Rectangle box, Font f)
    {
        string text = L.T("histLiveTag");
        var sz = TextRenderer.MeasureText(text, f, new Size(200, 20), TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        int w = sz.Width + 30, h = 20;
        var r = new Rectangle(box.Right - w - 10, 6, w, h);
        using (var p = Fx.RoundRect(r, 9))
        {
            using (var b = new SolidBrush(Color.FromArgb(th.Dark ? 60 : 40, th.PingBad))) g.FillPath(b, p);
        }
        float pulse = 0.55F + 0.45F * (float)Math.Abs(Math.Sin(_phase * Math.PI));
        using (var b = new SolidBrush(Color.FromArgb((int)(255 * pulse), th.PingBad)))
            g.FillEllipse(b, r.X + 8, r.Y + 6, 8, 8);
        TextRenderer.DrawText(g, text, f, new Rectangle(r.X + 20, r.Y, sz.Width + 4, h), th.PingBad,
            TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
    }
}

public static class FormTitle
{
    public static void Draw(Graphics g, string text, int width) =>
        UiFont.DrawTitle(g, new Rectangle(16, 24, width - 32, 40), text);
}

public class ToggleSwitch : Control
{
    private bool _checked;
    private readonly HoverAnim _anim;

    public event EventHandler CheckedChanged;

    public ToggleSwitch()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.StandardClick, true);
        Size = new Size(48, 26);
        Cursor = Cursors.Hand;
        TabStop = true;
        _anim = new HoverAnim(Invalidate);
    }

    public bool Checked
    {
        get => _checked;
        set
        {
            if (_checked == value) return;
            _checked = value;
            _anim.To(value);
            Invalidate();
            CheckedChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public void SetCheckedSilent(bool value)
    {
        _checked = value;
        _anim.To(value);
        Invalidate();
    }

    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        Checked = !Checked;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space) { Checked = !Checked; e.Handled = true; }
        base.OnKeyDown(e);
    }

    protected override void OnParentBackColorChanged(EventArgs e) { Invalidate(); base.OnParentBackColorChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        var th = ThemeManager.Current;
        g.Clear(Parent?.BackColor ?? SystemColors.Control);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        float t = _anim.Value;
        var track = new Rectangle(1, 1, Width - 3, Height - 3);
        Color off = th.Dark ? th.CardBorder : AppTheme.Mix(th.CardBorder, th.TextMuted, 0.4F);
        using (var p = Fx.RoundRect(track, track.Height / 2))
        {
            using (var b = new SolidBrush(AppTheme.Mix(off, th.A1, t))) g.FillPath(b, p);
            if (Focused) using (var pen = new Pen(th.A1, 1.5F)) g.DrawPath(pen, p);
        }

        int d = track.Height - 6;
        float x = track.X + 3 + (track.Width - d - 6) * t;
        using var kb = new SolidBrush(Color.White);
        g.FillEllipse(kb, x, track.Y + 3, d, d);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _anim.Dispose();
        base.Dispose(disposing);
    }
}
