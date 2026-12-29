using System.Drawing.Drawing2D;

namespace DNSphere;

public class IconButton : Control
{
    private readonly Font _fText = UiFont.GetMedium();
    private readonly Font _fIcon = Icons.GetFont(13F);
    private ThemeRole _role = ThemeRole.Primary;
    private bool _down;
    private bool _busy;
    private float _angle;
    private readonly HoverAnim _anim;
    private readonly System.Windows.Forms.Timer _spin = new() { Interval = 25 };

    public bool Busy
    {
        get => _busy;
        set
        {
            if (_busy == value) return;
            _busy = value;
            if (value) _spin.Start(); else _spin.Stop();
            Invalidate();
        }
    }

    public string Glyph { get; set; } = "";
    private bool _primary;
    public bool Primary
    {
        get => _primary;
        set
        {
            if (_primary == value) return;
            _primary = value;
            Invalidate();
        }
    }
    public int Radius { get; set; } = 8;

    public ThemeRole Role
    {
        get => _role;
        set { _role = value; Invalidate(); }
    }

    private Color Accent => ThemeManager.Current.Accent(_role);

    public IconButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                 ControlStyles.Selectable, true);
        Cursor = Cursors.Hand;
        Size = new Size(200, 40);
        _anim = new HoverAnim(Invalidate);
        _spin.Tick += (s, e) => { _angle = (_angle + 14F) % 360F; Invalidate(); };
    }

    protected override void OnParentBackColorChanged(EventArgs e) { Invalidate(); base.OnParentBackColorChanged(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    protected override void OnMouseEnter(EventArgs e) { _anim.To(true); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _down = false; _anim.To(false); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (Enabled && (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter))
        {
            OnClick(EventArgs.Empty);
            e.Handled = true;
        }
        base.OnKeyDown(e);
    }

    public void PerformClickSafe() { if (Enabled) OnClick(EventArgs.Empty); }

    private static Color Mix(Color a, Color b, float t) => AppTheme.Mix(a, b, t);

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;

        g.Clear(Parent is BodyPanel bp ? bp.ColorAtY(Top + Height / 2)
                                         : Parent?.BackColor ?? SystemColors.Control);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = new Rectangle(1, 1, Width - 3, Height - 3);
        using var path = RoundRect(rect, Radius);

        var th = ThemeManager.Current;
        var accent = Accent;
        Color fill, border, fore;
        if (!Enabled)
        {
            fill = th.DisabledFill;
            border = fill;
            fore = th.DisabledText;
        }
        else if (Primary)
        {
            fill = _down ? Mix(accent, Color.Black, 0.30F)
                 : Mix(accent, Mix(accent, Color.Black, 0.12F), _anim.Value);
            border = fill;
            fore = (0.299F * accent.R + 0.587F * accent.G + 0.114F * accent.B) / 255F > 0.55F
                ? Color.FromArgb(40, 28, 4) : Color.White;
        }
        else
        {
            fill = _down ? Mix(th.Surface, accent, 0.22F)
                 : Mix(th.Surface, Mix(th.Surface, accent, 0.10F), _anim.Value);
            border = th.Dark ? Mix(accent, Color.White, 0.25F) : accent;
            fore = th.LabelColor(_role);
        }

        using (var b = new SolidBrush(fill)) g.FillPath(b, path);
        using (var p = new Pen(border, Focused && Enabled ? 2F : 1.2F)) g.DrawPath(p, path);

        Size ts = TextRenderer.MeasureText(Text, _fText, new Size(int.MaxValue, int.MaxValue),
            TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | (L.Rtl ? TextFormatFlags.RightToLeft : TextFormatFlags.Left));
        bool hasIcon = !string.IsNullOrEmpty(Glyph) || _busy;
        int iconW = hasIcon ? 22 : 0;
        int gap = hasIcon && !string.IsNullOrEmpty(Text) ? 8 : 0;
        int textW = Math.Min(ts.Width, Math.Max(10, Width - 16 - iconW - gap));
        int total = textW + gap + iconW;
        int x = Math.Max(8, (Width - total) / 2);

        TextRenderer.DrawText(g, Text, _fText, new Rectangle(x, 0, textW, Height), fore,
            TextFormatFlags.Right | (L.Rtl ? TextFormatFlags.RightToLeft : TextFormatFlags.Left) | TextFormatFlags.VerticalCenter |
            TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);

        if (_busy)
            Fx.Spinner(g, new Rectangle(x + textW + gap + 3, (Height - 16) / 2, 16, 16), fore, _angle);
        else if (hasIcon)
            TextRenderer.DrawText(g, Glyph, _fIcon, new Rectangle(x + textW + gap, 0, iconW, Height), fore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
    }

    private static GraphicsPath RoundRect(Rectangle r, int radius)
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

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _fText.Dispose();
            _fIcon.Dispose();
            _anim.Dispose();
            _spin.Dispose();
        }
        base.Dispose(disposing);
    }
}
