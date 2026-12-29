using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace DNSphere;

public class DnsCard : Control
{

    private enum PingState { Idle, Measuring, Ok, Failed }

    private bool _selected;
    private PingState _state = PingState.Idle;
    private bool _compact;
    private bool _best;
    private readonly HoverAnim _anim;
    private float _revealT = 1F;
    private long _revealStart;
    private float _pulseT = 1F;
    private float _shown;
    private float _numFrom;
    private float _numTo;
    private long _numStart;
    private bool _numActive;
    private bool _shownValid;
    private long _pulseStart;

    private static readonly List<DnsCard> Active = new();
    private static System.Windows.Forms.Timer _driver;

    private static void Drive(DnsCard c)
    {
        if (!Active.Contains(c)) Active.Add(c);
        if (_driver == null)
        {
            _driver = new System.Windows.Forms.Timer { Interval = 16 };
            _driver.Tick += (s, e) => DriverTick();
        }
        if (!_driver.Enabled) _driver.Start();
    }

    private static void DriverTick()
    {
        long now = Environment.TickCount64;
        for (int i = Active.Count - 1; i >= 0; i--)
        {
            var c = Active[i];
            if (c.IsDisposed || !c.Step(now)) Active.RemoveAt(i);
        }
        if (Active.Count == 0) _driver.Stop();
    }

    private bool Step(long now)
    {
        bool busy = false;
        if (_revealT < 1F)
        {
            _revealT = Math.Max(0F, Math.Min(1F, (now - _revealStart) / 320F));
            busy = _revealT < 1F;
        }
        if (_numActive)
        {
            float k = Math.Max(0F, Math.Min(1F, (now - _numStart) / 480F));
            float eased = 1F - (1F - k) * (1F - k) * (1F - k);
            _shown = _numFrom + (_numTo - _numFrom) * eased;
            if (k >= 1F)
            {
                _shown = _numTo;
                _numActive = false;
            }
            busy |= _numActive;
        }
        if (_pulseT < 1F)
        {
            _pulseT = Math.Max(0F, Math.Min(1F, (now - _pulseStart) / 1100F));
            busy |= _pulseT < 1F;
        }
        Invalidate();
        return busy;
    }

    public void Reveal(int delayMs)
    {
        _revealT = 0F;
        _revealStart = Environment.TickCount64 + delayMs;
        Drive(this);
    }

    public void Pulse()
    {
        _pulseT = 0F;
        _pulseStart = Environment.TickCount64;
        Drive(this);
    }

    private static Font _fName, _fAddr, _fPing, _fIcon, _fIconS, _fStar, _fStarS;

    private static void EnsureFonts()
    {
        if (_fName != null) return;
        _fName = UiFont.GetMedium();
        _fAddr = UiFont.Get(9F);
        _fPing = UiFont.GetMedium();
        _fIcon = Icons.GetFont(14F);
        _fIconS = Icons.GetFont(11F);
        _fStar = Icons.GetFont(11F);
        _fStarS = Icons.GetFont(10F);
    }

    public event Action<DnsCard> HistoryRequested;

    public DnsEntry Entry { get; }

    public long PingMs { get; private set; } = -1;

    public bool Compact
    {
        get => _compact;
        set
        {
            if (_compact == value) return;
            _compact = value;
            Height = value ? 42 : 64;
            Invalidate();
        }
    }

    public bool IsBest
    {
        get => _best;
        set { if (_best == value) return; _best = value; Invalidate(); }
    }

    public bool Selected
    {
        get => _selected;
        set { _selected = value; Invalidate(); }
    }

    public DnsCard(DnsEntry entry)
    {
        Entry = entry;
        EnsureFonts();
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(290, 64);
        _anim = new HoverAnim(Invalidate);
        Margin = new Padding(0, 0, 10, 10);
        Cursor = Cursors.Hand;
    }

    public void SetPingMeasuring()
    {
        _state = PingState.Measuring;
        _best = false;
        PingMs = -1;
        Invalidate();
    }

    public void SetPing(long ms)
    {
        PingMs = ms;
        _state = ms >= 0 ? PingState.Ok : PingState.Failed;
        if (ms >= 0)
        {
            _numFrom = _shownValid ? _shown : 0F;
            _numTo = ms;
            _numStart = Environment.TickCount64;
            _numActive = true;
            _shownValid = true;
            _shown = _numFrom;
            Drive(this);
        }
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Right) HistoryRequested?.Invoke(this);
        base.OnMouseUp(e);
    }

    protected override void OnParentBackColorChanged(EventArgs e) { Invalidate(); base.OnParentBackColorChanged(e); }
    protected override void OnMouseEnter(EventArgs e) { _anim.To(true); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _anim.To(false); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (_revealT >= 1F)
        {
            PaintCard(e.Graphics);
            PaintPulse(e.Graphics);
            return;
        }

        var g = e.Graphics;
        g.Clear(Parent?.BackColor ?? SystemColors.Control);
        if (_revealT <= 0F) return;

        float k = _revealT;
        float eased = 1F - (1F - k) * (1F - k) * (1F - k);
        using var bmp = new Bitmap(Math.Max(1, Width), Math.Max(1, Height));
        using (var gb = Graphics.FromImage(bmp)) PaintCard(gb);
        using var ia = new ImageAttributes();
        ia.SetColorMatrix(new ColorMatrix { Matrix33 = eased });
        int dy = (int)Math.Round((1F - eased) * 12F);
        g.DrawImage(bmp, new Rectangle(0, dy, Width, Height), 0, 0, bmp.Width, bmp.Height, GraphicsUnit.Pixel, ia);
    }

    private void PaintPulse(Graphics g)
    {
        if (_pulseT >= 1F) return;
        var th = ThemeManager.Current;
        float t = _pulseT;
        float a = (1F - t) * (0.65F + 0.35F * (float)Math.Cos(t * Math.PI * 4));
        a = Math.Max(0F, Math.Min(1F, a));
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(1, 1, Width - 3, Height - 6);
        using var path = Fx.RoundRect(rect, 10);
        using (var b = new SolidBrush(Color.FromArgb((int)(70 * a), th.PingGood))) g.FillPath(b, path);
        using (var p = new Pen(Color.FromArgb((int)(230 * a), th.PingGood), 3F)) g.DrawPath(p, path);
    }

    private void PaintCard(Graphics g)
    {
        g.Clear(Parent?.BackColor ?? SystemColors.Control);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var th = ThemeManager.Current;
        const ThemeRole role = ThemeRole.Dns;
        Color accent = th.A2;

        var rect = new Rectangle(1, 1, Width - 3, Height - 6);
        Fx.Shadow(g, rect, 10, th.Dark);
        using var path = Fx.RoundRect(rect, 10);

        Color fill = _selected ? th.CardSelected(role)
                   : AppTheme.Mix(th.Surface, th.CardHover(role), _anim.Value);
        Color border = _selected ? accent
                     : AppTheme.Mix(th.CardEdge(role), accent, _anim.Value * 0.35F);

        using (var b = new SolidBrush(fill)) g.FillPath(b, path);
        using (var p = new Pen(border, _selected ? 2F : 1F)) g.DrawPath(p, path);

        int body = Height - 5;
        int cd = _compact ? 26 : 36;
        var circle = new Rectangle(_compact ? 9 : 12, (body - cd) / 2 + 1, cd, cd);
        using (var cb = new SolidBrush(Color.FromArgb(_selected ? 70 : 38, accent)))
            g.FillEllipse(cb, circle);
        TextRenderer.DrawText(g, _selected ? Icons.Check : Entry.IsCustom ? Icons.Person : Icons.Globe,
            _compact ? _fIconS : _fIcon, circle, accent,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);

        var flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
        int x = _compact ? 44 : 58;
        int right = Width - 12;

        string pt = null;
        Color pc = th.TextMuted;
        if (_state != PingState.Idle)
        {
            switch (_state)
            {
                case PingState.Measuring: pt = "..."; pc = th.TextMuted; break;
                case PingState.Failed: pt = "timeout"; pc = th.PingBad; break;
                default:
                    pt = Shown + " ms";
                    pc = PingColor(th);
                    break;
            }
        }

        int pingRowY = _compact ? (body - 22) / 2 + 1 : 9;
        if (pt != null)
        {
            Size ps = TextRenderer.MeasureText(pt, _fPing, new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            int px = right - ps.Width;
            using (var db = new SolidBrush(pc))
                g.FillEllipse(db, px - 13, pingRowY + 7, 8, 8);
            TextRenderer.DrawText(g, pt, _fPing, new Rectangle(px, pingRowY, ps.Width + 4, 22), pc,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            right = px - 18;
        }

        if (_best && _state == PingState.Ok)
        {
            int sw = 18;
            var sr = new Rectangle(right - sw, pingRowY + 1, sw, 20);
            TextRenderer.DrawText(g, Icons.Star, _compact ? _fStarS : _fStar, sr, th.PingMid,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            right -= sw + 2;
        }

        int w = Math.Max(30, right - x);

        if (_compact)
        {
            string nm = Entry.Name;
            var mf = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
            int nameFull = TextRenderer.MeasureText(nm, _fName, new Size(int.MaxValue, int.MaxValue), mf).Width + 2;
            int addrFull = TextRenderer.MeasureText(Entry.Primary, _fAddr, new Size(int.MaxValue, int.MaxValue), mf).Width + 2;
            const int gapW = 8;
            int nw = Math.Min(nameFull, Math.Max(40, w - addrFull - gapW));
            int aw = Math.Min(addrFull, Math.Max(0, w - nw - gapW));
            var row = new Rectangle(x, (body - 22) / 2 + 1, nw, 22);
            TextRenderer.DrawText(g, nm, _fName, row, th.CardTextMain(role), flags);
            if (aw > 30)
                TextRenderer.DrawText(g, Entry.Primary, _fAddr, new Rectangle(x + nw + gapW, row.Y, aw, 22), th.CardTextSub(role), flags);
        }
        else
        {
            TextRenderer.DrawText(g, Entry.Name, _fName, new Rectangle(x, 9, w, 22), th.CardTextMain(role), flags);

            string addr = string.IsNullOrEmpty(Entry.Secondary)
                ? Entry.Primary
                : $"{Entry.Primary} · {Entry.Secondary}";
            TextRenderer.DrawText(g, addr, _fAddr, new Rectangle(x, 31, Width - x - 10, 20), th.CardTextSub(role), flags);

            if (_state == PingState.Ok)
            {
                int bx = x, bw = Width - x - 12, by = 53;
                using (var tb = new SolidBrush(Color.FromArgb(th.Dark ? 40 : 28, th.TextMuted)))
                    g.FillRectangle(tb, bx, by, bw, 3);
                float frac = Math.Max(0.08F, Math.Min(1F, 1F - Shown / 300F));
                using var fb = new SolidBrush(PingColor(th));
                g.FillRectangle(fb, bx, by, (int)(bw * frac), 3);
            }
        }
    }

    private long Shown => _state == PingState.Ok ? (long)Math.Round(_shown) : PingMs;

    private Color PingColor(AppTheme th) =>
        Shown < 80 ? th.PingGood : Shown < 200 ? th.PingMid : th.PingBad;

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

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Active.Remove(this);
            _anim.Dispose();
        }
        base.Dispose(disposing);
    }
}
