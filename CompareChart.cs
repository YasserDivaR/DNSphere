using System.Drawing.Drawing2D;

namespace DNSphere;

public class CompareChart : Control
{
    public class Item
    {
        public DnsEntry Entry;
        public long Ms = -2;
        public float Shown;
        public bool Best;
    }

    private const int RowH = 30;
    private const int MinNameW = 150;
    private const int MinBarW = 90;
    private const int ValueW = 104;
    private List<Item> _items = new();
    private int _needName = -1;
    private readonly System.Windows.Forms.Timer _anim = new() { Interval = 16 };

    public CompareChart()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        TabStop = false;
        _anim.Tick += (s, e) => Step();
    }

    public List<Item> Items
    {
        get => _items;
        set
        {
            _items = value ?? new();
            _needName = -1;
            Fit();
            Kick();
        }
    }

    public string EmptyText { get; set; } = "";

    public void Kick()
    {
        if (!_anim.Enabled) _anim.Start();
        Invalidate();
    }

    private long ScaleMax()
    {
        var ok = _items.Where(i => i.Ms >= 0).Select(i => i.Ms).ToList();
        long max = Math.Max(100, ok.Count > 0 ? ok.Max() : 100);
        return (long)(Math.Ceiling(max / 50.0) * 50);
    }

    private void Step()
    {
        long max = ScaleMax();
        bool busy = false;
        foreach (var it in _items)
        {
            float target = it.Ms >= 0 ? Math.Max(0.03F, it.Ms / (float)max) : 0F;
            float d = target - it.Shown;
            if (Math.Abs(d) < 0.004F) it.Shown = target;
            else
            {
                it.Shown += d * 0.25F;
                busy = true;
            }
        }
        if (!busy) _anim.Stop();
        Invalidate();
    }

    private void Fit()
    {
        if (Parent == null) return;
        int w = Math.Max(100, Parent.ClientSize.Width);
        int h = Math.Max(Parent.ClientSize.Height, _items.Count * RowH + 12);
        if (Width != w || Height != h) Size = new Size(w, h);
    }

    protected override void OnParentChanged(EventArgs e)
    {
        base.OnParentChanged(e);
        if (Parent != null)
        {
            Parent.SizeChanged += (s, a) => Fit();
            Fit();
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _anim.Stop();
            _anim.Dispose();
        }
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        var th = ThemeManager.Current;
        bool rtl = L.Rtl;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var box = new Rectangle(0, 0, Width, Height);
        g.Clear(Parent?.BackColor ?? th.BoxBase);

        using var fs = UiFont.Get();
        using var fb = UiFont.GetMedium();
        using var fi = Icons.GetFont(10F);

        if (_items.Count == 0)
        {
            var view = Parent != null ? new Rectangle(0, 0, Width, Math.Min(Height, Parent.ClientSize.Height)) : box;
            TextRenderer.DrawText(g, EmptyText, fs, view, th.TextMuted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            return;
        }

        int X(int x, int w) => rtl ? Width - x - w : x;
        var baseFl = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix |
                     TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine;
        var nameFl = baseFl | TextFormatFlags.Left;
        var valFl = baseFl | (rtl ? TextFormatFlags.Left : TextFormatFlags.Right);

        int maxNameW = Math.Max(MinNameW, Width - (14 + 18 + 8) - ValueW - 22 - MinBarW);
        if (_needName < 0)
        {
            int need = MinNameW;
            foreach (var n in _items)
            {
                int w = TextRenderer.MeasureText(g, n.Entry.Name, fb, new Size(int.MaxValue, RowH),
                    TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine).Width + 6;
                if (w > need) need = w;
            }
            _needName = need;
        }
        int NameW = Math.Min(_needName, maxNameW);
        int barX = 14 + 18 + NameW + 8;
        int barW = Width - barX - ValueW - 22;
        for (int i = 0; i < _items.Count; i++)
        {
            int y = 6 + i * RowH;
            if (y + RowH < e.ClipRectangle.Top || y > e.ClipRectangle.Bottom) continue;
            var it = _items[i];

            if (it.Best)
                TextRenderer.DrawText(g, Icons.Star, fi, new Rectangle(X(12, 18), y, 18, RowH), th.PingMid,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            TextRenderer.DrawText(g, it.Entry.Name, fb, new Rectangle(X(14 + 18, NameW), y, NameW, RowH), th.Text, nameFl);

            var track = new Rectangle(X(barX, barW), y + 10, barW, 10);
            using (var tb = new SolidBrush(Color.FromArgb(th.Dark ? 50 : 36, th.TextMuted)))
            using (var tp = Fx.RoundRect(track, 5)) g.FillPath(tb, tp);

            Color c = th.TextMuted;
            string text = "";
            if (it.Ms >= 0)
            {
                c = it.Ms < 80 ? th.PingGood : it.Ms < 200 ? th.PingMid : th.PingBad;
                text = it.Ms + " " + L.T("histMs");
                int fw = Math.Max(8, (int)(barW * Math.Min(1F, it.Shown)));
                var fill = new Rectangle(rtl ? track.Right - fw : track.X, track.Y, fw, track.Height);
                using (var fbr = new SolidBrush(c))
                using (var fp = Fx.RoundRect(fill, 5)) g.FillPath(fbr, fp);
            }
            else if (it.Ms == -1)
            {
                c = th.PingBad;
                text = "timeout";
            }
            else if (it.Ms == -3) text = "...";

            TextRenderer.DrawText(g, text, fs, new Rectangle(X(barX + barW + 8, ValueW), y, ValueW, RowH), c, valFl);
        }
    }
}
