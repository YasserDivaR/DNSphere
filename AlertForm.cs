using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace DNSphere;

public partial class AlertForm : Form
{
    [DllImport("user32.dll")] private static extern bool ReleaseCapture();
    [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

    private readonly string _adapter;
    private readonly string _was;
    private readonly string _now;
    private readonly Action _revert;
    private readonly string _message;
    private readonly bool _messageError;
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 40000 };

    public AlertForm(string adapter, string was, string now, Action revert)
        : this(adapter, was, now, revert, null, false) { }

    public AlertForm(string message, bool isError)
        : this(null, null, null, null, message, isError) { }

    private AlertForm(string adapter, string was, string now, Action revert, string message, bool messageError)
    {
        _adapter = adapter;
        _was = was;
        _now = now;
        _revert = revert;
        _message = message;
        _messageError = messageError;
        InitializeComponent();
        DoubleBuffered = true;
        Icon = Icons.AppIcon(Color.FromArgb(37, 99, 235));

        if (_message != null)
        {
            ClientSize = new Size(400, 116);
            btnRevert.Visible = false;
            btnIgnore.Visible = false;
            _timer.Interval = 6000;
        }

        var wa = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1280, 720);
        Location = new Point(wa.Right - Width - 24, wa.Bottom - Height - 24);

        using (var path = Fx.RoundRect(new Rectangle(0, 0, Width, Height), 16))
            Region = new Region(path);

        ApplyLanguage();
        SyncButtonBack();
        ThemeManager.Changed += OnThemeChanged;
        _timer.Tick += (s, e) => Close();
        _timer.Start();
        Shown += (s, e) =>
        {
            if (AppSettings.AlertSound) SoundHelper.Play(AppSettings.AlertSoundName);
        };
    }

    public void AvoidOverlap(Form other)
    {
        if (other == null || other.IsDisposed || !other.Visible) return;
        if (!Bounds.IntersectsWith(other.Bounds)) return;
        var wa = Screen.FromControl(other).WorkingArea;
        int y = other.Top - Height - 10;
        Location = new Point(Left, y < wa.Top ? wa.Top + 10 : y);
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ExStyle |= 0x08000000 | 0x00000080;
            return cp;
        }
    }

    private void ApplyLanguage()
    {
        bool rtl = L.Rtl;
        btnRevert.Text = L.T("alertRevert");
        btnIgnore.Text = L.T("alertIgnore");
        btnRevert.Left = rtl ? Width - 16 - btnRevert.Width : 16;
        btnIgnore.Left = rtl ? btnRevert.Left - 8 - btnIgnore.Width : btnRevert.Right + 8;
    }

    private void OnThemeChanged()
    {
        SyncButtonBack();
        Invalidate(true);
    }

    private void SyncButtonBack()
    {
        var c = ThemeManager.Current.BoxBase;
        BackColor = c;
        foreach (var b in new[] { btnRevert, btnIgnore }) { b.BackColor = c; b.Invalidate(); }
    }

    private void btnRevert_Click(object sender, EventArgs e)
    {
        Close();
        _revert?.Invoke();
    }

    private void btnIgnore_Click(object sender, EventArgs e) => Close();

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left) return;
        ReleaseCapture();
        SendMessage(Handle, 0xA1, 2, 0);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        var th = ThemeManager.Current;
        bool rtl = L.Rtl;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using (var b = new LinearGradientBrush(ClientRectangle, th.BodyTop, th.BodyBottom, 90F))
            g.FillRectangle(b, ClientRectangle);

        var card = new Rectangle(1, 1, Width - 3, Height - 3);
        using (var p = Fx.RoundRect(card, 15))
        {
            using (var b = new SolidBrush(th.BoxBase)) g.FillPath(b, p);
            using (var pen = new Pen(th.PingMid, 2F)) g.DrawPath(pen, p);
        }

        Rectangle R(int x, int y, int w, int h) => rtl ? new Rectangle(Width - x - w, y, w, h) : new Rectangle(x, y, w, h);
        var fl = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix |
                 TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine |
                 (rtl ? TextFormatFlags.Right | TextFormatFlags.RightToLeft : TextFormatFlags.Left);

        using var fSmall = UiFont.Get();
        using var fBold = UiFont.GetMedium();
        var left = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix |
                   TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.Left;
        if (_message != null)
        {
            using (var ic = Icons.Render(_messageError ? Icons.Warning : Icons.Info, 22, _messageError ? th.PingMid : th.Accent(ThemeRole.Dns)))
                g.DrawImage(ic, R(16, 14, 22, 22));
            TextRenderer.DrawText(g, "DNSphere", fBold, R(46, 14, Width - 62, 22), th.Text, fl);
            var messageFlags = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix |
                               TextFormatFlags.WordBreak |
                               (rtl ? TextFormatFlags.Right | TextFormatFlags.RightToLeft : TextFormatFlags.Left);
            TextRenderer.DrawText(g, _message, fSmall, new Rectangle(16, 42, Width - 32, Height - 50), th.Text, messageFlags);
            return;
        }

        using (var ic = Icons.Render(Icons.Warning, 22, th.PingMid))
            g.DrawImage(ic, R(16, 14, 22, 22));

        TextRenderer.DrawText(g, L.T("alertTitle"), fBold, R(46, 14, Width - 62, 22), th.PingMid, fl);
        TextRenderer.DrawText(g, _adapter, fBold, new Rectangle(16, 44, Width - 32, 24), th.Text, left);

        void Box(int y, string label, string ips, Color fill, Color border, Color labelColor, Color ipColor)
        {
            var r = new Rectangle(16, y, Width - 32, 50);
            using (var p = Fx.RoundRect(r, 10))
            {
                using (var b = new SolidBrush(fill)) g.FillPath(b, p);
                using (var pen = new Pen(border, 1.2F)) g.DrawPath(pen, p);
            }
            var lf = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix |
                     TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine |
                     (rtl ? TextFormatFlags.Right | TextFormatFlags.RightToLeft : TextFormatFlags.Left);
            TextRenderer.DrawText(g, label, fSmall, new Rectangle(r.X + 12, r.Y + 4, r.Width - 24, 20), labelColor, lf);
            TextRenderer.DrawText(g, ips, fBold, new Rectangle(r.X + 12, r.Y + 25, r.Width - 24, 20), ipColor, left);
        }

        Box(78, L.T("alertFrom"), _was.Replace(",", "  ·  "), th.Fill(ThemeRole.Secondary), th.Border(ThemeRole.Secondary), th.TextMuted, th.TextSub);
        Box(134, L.T("alertTo"), _now.Replace(",", "  ·  "), th.Fill(ThemeRole.Dns), th.Border(ThemeRole.Dns), th.TextSub, th.Text);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _timer.Stop();
        _timer.Dispose();
        ThemeManager.Changed -= OnThemeChanged;
        base.OnFormClosed(e);
    }
}
