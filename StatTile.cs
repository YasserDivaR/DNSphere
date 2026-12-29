using System.Drawing.Drawing2D;

namespace DNSphere;

public class StatTile : Control
{
    private string _title = "";
    private string _value = "";
    private string _caption = "";
    private Color _valueColor = Color.Empty;

    public StatTile()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        TabStop = false;
    }

    public string Title { get => _title; set { _title = value ?? ""; Invalidate(); } }
    public string Caption { get => _caption; set { _caption = value ?? ""; Invalidate(); } }
    public string Value { get => _value; set { _value = value ?? ""; Invalidate(); } }
    private bool _rtl;
    public bool Rtl { get => _rtl; set { if (_rtl == value) return; _rtl = value; Invalidate(); } }
    public Color ValueColor { get => _valueColor; set { _valueColor = value; Invalidate(); } }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        var th = ThemeManager.Current;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        g.Clear(Parent is BoxPanel bp ? bp.FillColor : th.BoxBase);

        var r = new Rectangle(0, 0, Width - 1, Height - 1);
        using (var p = Fx.RoundRect(r, 10))
        {
            using (var b = new SolidBrush(th.BoxBase)) g.FillPath(b, p);
            using (var pen = new Pen(th.Border(ThemeRole.Dns), 1.2F)) g.DrawPath(pen, p);
        }

        var fl = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding |
                 TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine;
        if (Rtl) fl |= TextFormatFlags.RightToLeft;
        using var fs = UiFont.Get();
        using var fb = UiFont.GetMedium();
        Color vc = _valueColor.IsEmpty ? th.Text : _valueColor;
        if (_caption.Length == 0)
        {
            TextRenderer.DrawText(g, _title, fs, new Rectangle(4, 5, Width - 8, 20), th.TextSub, fl);
            TextRenderer.DrawText(g, _value, fb, new Rectangle(4, 26, Width - 8, 22), vc, fl);
            return;
        }

        TextRenderer.DrawText(g, _title, fs, new Rectangle(4, 5, Width - 8, 20), th.TextSub, fl);
        TextRenderer.DrawText(g, _value, fb, new Rectangle(4, 25, Width - 8, 22), vc, fl);
        var ltr = fl & ~TextFormatFlags.RightToLeft;
        TextRenderer.DrawText(g, _caption, fs, new Rectangle(4, 46, Width - 8, 18), th.TextMuted, ltr);
    }
}
