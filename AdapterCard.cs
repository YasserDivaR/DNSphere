using System.Drawing.Drawing2D;

namespace DNSphere;

public class AdapterCard : Control
{
    private bool _selected;
    private bool _hover;

    private readonly Font _fName = UiFont.Get(11F, FontStyle.Bold);
    private readonly Font _fSmall = UiFont.Get(9F);
    private readonly Font _fStatus = UiFont.Get(9.5F, FontStyle.Bold);
    private readonly Font _fIcon = Icons.GetFont(16F);

    public AdapterInfo Adapter { get; }

    public bool Selected
    {
        get => _selected;
        set { _selected = value; Invalidate(); }
    }

    public AdapterCard(AdapterInfo adapter)
    {
        Adapter = adapter;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(800, 76);
        Margin = new Padding(0, 0, 0, 8);
        Cursor = Cursors.Hand;
    }

    protected override void OnParentBackColorChanged(EventArgs e) { Invalidate(); base.OnParentBackColorChanged(e); }
    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent?.BackColor ?? SystemColors.Control);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = new Rectangle(1, 1, Width - 3, Height - 3);
        using var path = RoundRect(rect, 12);

        var th = ThemeManager.Current;
        Color fill = _selected ? th.CardSelected(ThemeRole.Adapters)
                   : _hover ? th.CardHover(ThemeRole.Adapters)
                   : th.Surface;
        Color border = _selected ? th.A1 : th.CardBorder;

        using (var b = new SolidBrush(fill)) g.FillPath(b, path);
        using (var p = new Pen(border, _selected ? 2.2F : 1F)) g.DrawPath(p, path);

        Color dot;
        string status;
        if (Adapter.IsConnected) { dot = th.DotOn; status = L.T("adapterOn"); }
        else if (Adapter.IsUp) { dot = th.DotWarn; status = L.T("adapterNoGw"); }
        else { dot = th.DotOff; status = L.T("adapterOff"); }

        var flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;

        Size st = TextRenderer.MeasureText(status, _fStatus, new Size(int.MaxValue, int.MaxValue),
            TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        int statusX = Width - 18 - st.Width;
        TextRenderer.DrawText(g, status, _fStatus, new Rectangle(statusX, 8, st.Width + 4, 22), dot,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        using (var db = new SolidBrush(dot))
            g.FillEllipse(db, statusX - 16, 13, 10, 10);

        var circle = new Rectangle(14, 17, 42, 42);
        using (var cb = new SolidBrush(Color.FromArgb(38, dot)))
            g.FillEllipse(cb, circle);
        TextRenderer.DrawText(g, Adapter.IsWireless ? Icons.Wifi : Icons.Ethernet, _fIcon, circle, dot,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);

        const int textX = 70;
        int textWidth = Math.Max(50, statusX - textX - 26);

        TextRenderer.DrawText(g, Adapter.Name, _fName, new Rectangle(textX, 6, textWidth, 22),
            th.Text, flags);

        TextRenderer.DrawText(g, Adapter.Description, _fSmall, new Rectangle(textX, 29, Width - textX - 16, 20),
            th.TextMuted, flags);

        string details = $"IPv4: {Adapter.Ipv4}    DNS: {Adapter.Dns}    MAC: {Adapter.Mac}";
        TextRenderer.DrawText(g, details, _fSmall, new Rectangle(textX, 50, Width - textX - 16, 20),
            th.TextSub, flags);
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

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _fName.Dispose();
            _fSmall.Dispose();
            _fStatus.Dispose();
            _fIcon.Dispose();
        }
        base.Dispose(disposing);
    }
}
