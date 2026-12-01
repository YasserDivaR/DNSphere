using System.Drawing.Drawing2D;

namespace DNSphere;

public class IconTextBox : Control
{
    private readonly TextBox _tb = new() { BorderStyle = BorderStyle.None };
    private readonly Font _fIcon = Icons.GetFont(14F);
    private readonly Font _fHint = UiFont.Get(8.25F);
    private bool _focused;

    public string Hint { get; set; } = "";
    public string Glyph { get; set; } = Icons.Globe;

    public IconTextBox()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(260, 48);

        _tb.Font = UiFont.Get(11F);

        _tb.RightToLeft = RightToLeft.Yes;
        _tb.TextAlign = HorizontalAlignment.Right;
        SyncColors();

        _tb.BackColorChanged += (s, e) => SyncColors();
        _tb.ForeColorChanged += (s, e) => SyncColors();
        _tb.TextChanged += (s, e) => OnTextChanged(EventArgs.Empty);
        _tb.GotFocus += (s, e) => { _focused = true; Invalidate(); };
        _tb.LostFocus += (s, e) => { _focused = false; Invalidate(); };
        Controls.Add(_tb);
        LayoutInner();
    }

    private void SyncColors()
    {
        var th = ThemeManager.Current;
        if (_tb.BackColor != th.Surface) _tb.BackColor = th.Surface;
        if (_tb.ForeColor != th.Text) _tb.ForeColor = th.Text;
    }

    private void OnThemeChanged()
    {
        if (IsDisposed) return;
        SyncColors();
        Invalidate();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        ThemeManager.Changed -= OnThemeChanged;
        ThemeManager.Changed += OnThemeChanged;
        SyncColors();
    }

    public override string Text
    {
        get => _tb.Text;
        set => _tb.Text = value;
    }

    private void LayoutInner()
    {
        _tb.Location = new Point(14, 24);
        _tb.Width = Math.Max(20, Width - 14 - 50);
    }

    protected override void OnParentBackColorChanged(EventArgs e) { Invalidate(); base.OnParentBackColorChanged(e); }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        LayoutInner();
    }

    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        _tb.Focus();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        _tb.Focus();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent?.BackColor ?? SystemColors.Control);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = new Rectangle(1, 1, Width - 3, Height - 3);
        using var path = RoundRect(rect, 10);
        using (var b = new SolidBrush(ThemeManager.Current.Surface)) g.FillPath(b, path);

        var th = ThemeManager.Current;
        Color border = _focused ? th.A1 : th.CardBorder;
        using (var p = new Pen(border, _focused ? 2F : 1F)) g.DrawPath(p, path);

        TextRenderer.DrawText(g, Glyph, _fIcon, new Rectangle(Width - 44, 0, 34, Height),
            _focused ? th.A1 : th.TextMuted,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);

        TextRenderer.DrawText(g, Hint, _fHint, new Rectangle(14, 3, Width - 64, 20),
            th.TextMuted,
            TextFormatFlags.Right | (L.Rtl ? TextFormatFlags.RightToLeft : TextFormatFlags.Left) | TextFormatFlags.VerticalCenter |
            TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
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
            ThemeManager.Changed -= OnThemeChanged;
            _fIcon.Dispose();
            _fHint.Dispose();
            _tb.Font?.Dispose();
        }
        base.Dispose(disposing);
    }
}
