using System.Drawing.Drawing2D;

namespace DNSphere;

public class ThemeCombo : Control
{
    private bool _hot;
    private ContextMenuStrip _menu;

    public override Color BackColor { get => Color.Transparent; set { } }

    public ThemeCombo()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor, true);
        Cursor = Cursors.Hand;
        TabStop = true;
        Size = new Size(250, 36);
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

    protected override void OnMouseEnter(EventArgs e) { _hot = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hot = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (e.Button == MouseButtons.Left) Open();
    }

    protected override bool IsInputKey(Keys keyData) => keyData == Keys.Down || keyData == Keys.Up || base.IsInputKey(keyData);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space || e.KeyCode == Keys.Down) Open();
    }

    private static Color Edge(Color swatch, bool dark, string key) =>
        key == "white" ? Color.FromArgb(148, 163, 184)
        : dark ? AppTheme.Mix(swatch, Color.White, 0.45F)
        : AppTheme.Mix(swatch, Color.Black, 0.2F);

    private static Image Dot(Color swatch, bool dark, string key)
    {
        var bmp = new Bitmap(18, 18);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var b = new SolidBrush(swatch)) g.FillEllipse(b, 1, 1, 15, 15);
        using (var p = new Pen(Edge(swatch, dark, key), 1F)) g.DrawEllipse(p, 1, 1, 15, 15);
        return bmp;
    }

    private void Open()
    {
        if (_menu != null) return;
        var menu = new ContextMenuStrip { ShowImageMargin = true, ShowCheckMargin = false };
        menu.RightToLeft = RightToLeft.No;
        menu.Font = UiFont.Get(10F);
        var cur = ThemeManager.Current;
        foreach (var t in ThemeManager.All)
        {
            var theme = t;
            var item = new ToolStripMenuItem(t.Name) { Image = Dot(t.Swatch, t.Dark, t.Key), Checked = t == cur };
            if (t == cur) item.Tag = "medium";
            item.Click += (s, e) => ThemeManager.Set(theme);
            menu.Items.Add(item);
        }
        UiFont.ApplyMenu(menu);
        menu.Closed += (s, e) =>
        {
            BeginInvoke(new Action(() =>
            {
                foreach (ToolStripItem i in menu.Items) i.Image?.Dispose();
                menu.Dispose();
                if (_menu == menu) _menu = null;
                Invalidate();
            }));
        };
        _menu = menu;
        menu.Show(this, new Point(0, -2), ToolStripDropDownDirection.AboveRight);
        Invalidate();
    }

    private static GraphicsPath Round(Rectangle r, int rad)
    {
        int d = Math.Min(rad * 2, Math.Min(r.Width, r.Height));
        var p = new GraphicsPath();
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var t = ThemeManager.Current;
        var r = new Rectangle(1, 1, Width - 3, Height - 3);
        var fill = _hot || _menu != null ? Color.FromArgb(32, t.Primary) : Color.Transparent;
        using (var path = Round(r, Height / 2 - 1))
        {
            using (var b = new SolidBrush(fill)) g.FillPath(b, path);
            using var pen = new Pen(t.Primary, Focused ? 2F : 1.5F);
            g.DrawPath(pen, path);
        }

        var dotRect = new Rectangle(16, (Height - 18) / 2, 18, 18);
        using (var b = new SolidBrush(t.Swatch)) g.FillEllipse(b, dotRect);
        var edge = Edge(t.Swatch, t.Dark, t.Key);
        using (var p = new Pen(edge, 1F)) g.DrawEllipse(p, dotRect);

        var textRect = new Rectangle(42, 0, Width - 42 - 40, Height);
        TextRenderer.DrawText(g, t.Name, UiFont.Get(10F), textRect, t.Text,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

        int cx = Width - 24, cy = Height / 2;
        using var cp = new Pen(t.Primary, 2F) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        g.DrawLines(cp, new[] { new Point(cx - 5, cy - 2), new Point(cx, cy + 3), new Point(cx + 5, cy - 2) });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ThemeManager.Changed -= OnThemeChanged;
            _menu?.Dispose();
        }
        base.Dispose(disposing);
    }
}
