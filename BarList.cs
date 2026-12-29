using System.Drawing.Drawing2D;

namespace DNSphere;

public class BarList : Control
{
    public class Item
    {
        public string Label = "";
        public string Value = "";
        public float Fraction;
    }

    private List<Item> _items = new();
    private string _empty = "";

    public BarList()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        TabStop = false;
    }

    public List<Item> Items { get => _items; set { _items = value ?? new(); Invalidate(); } }
    public string EmptyText { get => _empty; set { _empty = value ?? ""; Invalidate(); } }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        var th = ThemeManager.Current;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent is BoxPanel bp ? bp.FillColor : th.BoxBase);

        bool rtl = L.Rtl;
        using var fs = UiFont.Get();
        using var fb = UiFont.GetMedium();

        var box = new Rectangle(0, 0, Width - 1, Height - 1);
        using (var p = Fx.RoundRect(box, 10))
        {
            using (var b = new SolidBrush(th.BoxBase)) g.FillPath(b, p);
            using (var pen = new Pen(th.Border(ThemeRole.Dns), 1.2F)) g.DrawPath(pen, p);
        }

        if (_items.Count == 0)
        {
            TextRenderer.DrawText(g, _empty, fs, box, th.TextMuted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            return;
        }

        int rowH = Math.Max(30, (Height - 12) / Math.Max(3, _items.Count));
        for (int i = 0; i < _items.Count; i++)
        {
            var it = _items[i];
            int y = 8 + i * rowH;
            int inner = Width - 28;
            var labelFl = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix |
                          TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine |
                          (rtl ? TextFormatFlags.Right | TextFormatFlags.RightToLeft : TextFormatFlags.Left);
            var valueFl = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix |
                          TextFormatFlags.SingleLine |
                          (rtl ? TextFormatFlags.Left | TextFormatFlags.RightToLeft : TextFormatFlags.Right);
            int valueW = 90;
            TextRenderer.DrawText(g, it.Label, fb, new Rectangle(rtl ? 14 + valueW : 14, y, inner - valueW, 20), th.Text, labelFl);
            TextRenderer.DrawText(g, it.Value, fs, new Rectangle(rtl ? 14 : 14 + inner - valueW, y, valueW, 20), th.TextSub, valueFl);

            var track = new Rectangle(14, y + 22, inner, 6);
            using (var tb = new SolidBrush(Color.FromArgb(th.Dark ? 50 : 36, th.TextMuted)))
            using (var tp = Fx.RoundRect(track, 3)) g.FillPath(tb, tp);
            int fw = Math.Max(6, (int)(inner * Math.Max(0F, Math.Min(1F, it.Fraction))));
            var fill = new Rectangle(rtl ? track.Right - fw : track.X, track.Y, fw, track.Height);
            using (var fbrush = new SolidBrush(th.A2))
            using (var fp = Fx.RoundRect(fill, 3)) g.FillPath(fbrush, fp);
        }
    }
}
