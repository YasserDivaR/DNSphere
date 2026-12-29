using System.Drawing.Drawing2D;

namespace DNSphere;

public class ThemePicker : Control
{
    private const int Dot = 20;
    private const int Gap = 8;
    public static int PreferredWidth => ThemeManager.All.Count * (Dot + Gap) - Gap + 10;
    private int _hot = -1;
    public override Color BackColor { get => Color.Transparent; set { } }
    private readonly ToolTip _tip = Make();

    private static ToolTip Make()
    {
        var t = new ToolTip();
        UiFont.StyleTip(t);
        return t;
    }

    public ThemePicker()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        Cursor = Cursors.Hand;
        TabStop = false;
        Size = new Size(PreferredWidth, 30);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        ThemeManager.Changed -= OnThemeChanged;
        ThemeManager.Changed += OnThemeChanged;
    }

    private void OnThemeChanged()
    {
        if (!IsDisposed) Invalidate();
    }

    protected override void OnParentBackColorChanged(EventArgs e) { Invalidate(); base.OnParentBackColorChanged(e); }

    private Rectangle DotRect(int i)
    {
        int total = ThemeManager.All.Count * (Dot + Gap) - Gap;
        int x0 = (Width - total) / 2;
        return new Rectangle(x0 + i * (Dot + Gap), (Height - Dot) / 2, Dot, Dot);
    }

    private int HitTest(Point p)
    {
        for (int i = 0; i < ThemeManager.All.Count; i++)
            if (DotRect(i).Contains(p)) return i;
        return -1;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int i = HitTest(e.Location);
        if (i == _hot) return;
        _hot = i;
        _tip.SetToolTip(this, i >= 0 ? ThemeManager.All[i].Name : "");
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hot = -1;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        int i = HitTest(e.Location);
        if (i >= 0) ThemeManager.Set(ThemeManager.All[i]);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var cur = ThemeManager.Current;
        for (int i = 0; i < ThemeManager.All.Count; i++)
        {
            var t = ThemeManager.All[i];
            var r = DotRect(i);
            bool sel = t == cur;
            if (i == _hot && !sel) r.Inflate(1, 1);

            using (var b = new SolidBrush(t.Swatch)) g.FillEllipse(b, r);
            var edge = t.Key == "white" ? Color.FromArgb(148, 163, 184)
                     : t.Dark ? AppTheme.Mix(t.Swatch, Color.White, 0.45F)
                     : AppTheme.Mix(t.Swatch, Color.Black, 0.2F);
            using (var p = new Pen(edge, 1F)) g.DrawEllipse(p, r.X, r.Y, r.Width - 1, r.Height - 1);

            if (sel)
            {
                var ring = r;
                ring.Inflate(4, 4);
                using var rp = new Pen(cur.Dark ? Color.FromArgb(226, 232, 240) : cur.PrimaryDark, 2F);
                g.DrawEllipse(rp, ring.X, ring.Y, ring.Width - 1, ring.Height - 1);
            }
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ThemeManager.Changed -= OnThemeChanged;
            _tip.Dispose();
        }
        base.Dispose(disposing);
    }
}
