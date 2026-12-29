using System.Drawing.Drawing2D;

namespace DNSphere;

public class SearchBox : Control
{
    private readonly TextBox _tb = new() { BorderStyle = BorderStyle.None };
    private readonly Font _fIcon = Icons.GetFont(12F);
    private bool _focused;

    public SearchBox()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(190, 36);
        UiFont.Lock(_tb);
        SyncColors();
        _tb.BackColorChanged += (s, e) => SyncColors();
        _tb.ForeColorChanged += (s, e) => SyncColors();
        _tb.TextChanged += (s, e) => { Invalidate(); OnTextChanged(EventArgs.Empty); };
        _tb.GotFocus += (s, e) => { _focused = true; Invalidate(); };
        _tb.LostFocus += (s, e) => { _focused = false; Invalidate(); };
        Controls.Add(_tb);
        ApplyDirection();
        LayoutInner();
    }

    public override string Text
    {
        get => _tb.Text;
        set => _tb.Text = value;
    }

    public string Hint { get; set; } = "";

    public void FocusInput()
    {
        _tb.Focus();
        _tb.SelectAll();
    }

    public void ApplyDirection()
    {
        _tb.RightToLeft = L.Rtl ? RightToLeft.Yes : RightToLeft.No;
        _tb.TextAlign = L.Rtl ? HorizontalAlignment.Right : HorizontalAlignment.Left;
        LayoutInner();
        Invalidate();
    }

    private void SyncColors()
    {
        var th = ThemeManager.Current;
        if (_tb.BackColor != th.Surface) _tb.BackColor = th.Surface;
        if (_tb.ForeColor != th.Text) _tb.ForeColor = th.Text;
    }

    private void LayoutInner()
    {
        int h = _tb.PreferredHeight;
        int y = Math.Max(2, (Height - h) / 2);
        if (L.Rtl) _tb.SetBounds(12, y, Math.Max(20, Width - 12 - 38), h);
        else _tb.SetBounds(36, y, Math.Max(20, Width - 36 - 12), h);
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
        var th = ThemeManager.Current;
        g.Clear(Parent is BodyPanel bp ? bp.ColorAtY(Top + Height / 2) : Parent?.BackColor ?? SystemColors.Control);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = new Rectangle(1, 1, Width - 3, Height - 3);
        using var path = RoundRect(rect, Math.Min(18, rect.Height / 2));
        using (var b = new SolidBrush(th.Surface)) g.FillPath(b, path);
        using (var p = new Pen(_focused ? th.A2 : th.CardEdge(ThemeRole.Dns), _focused ? 2F : 1.2F)) g.DrawPath(p, path);

        var iconRect = L.Rtl ? new Rectangle(Width - 36, 0, 28, Height) : new Rectangle(8, 0, 28, Height);
        TextRenderer.DrawText(g, "", _fIcon, iconRect, _focused ? th.A2 : th.TextMuted,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);

        if (_tb.Text.Length == 0 && !string.IsNullOrEmpty(Hint))
        {
            var r = L.Rtl ? new Rectangle(14, 0, Width - 14 - 40, Height) : new Rectangle(38, 0, Width - 38 - 14, Height);
            var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis |
                        (L.Rtl ? TextFormatFlags.Right | TextFormatFlags.RightToLeft : TextFormatFlags.Left);
            TextRenderer.DrawText(g, Hint, _tb.Font, r, th.TextMuted, flags);
        }
    }

    private static GraphicsPath RoundRect(Rectangle r, int radius)
    {
        radius = Math.Max(1, radius);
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
            _tb.Font?.Dispose();
        }
        base.Dispose(disposing);
    }
}
