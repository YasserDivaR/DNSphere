using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace DNSphere;

public partial class MiniForm : Form
{
    [DllImport("user32.dll")] private static extern bool ReleaseCapture();
    [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

    private readonly MainForm _owner;
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 6000 };
    private string _adapter = "";
    private string _dns = "";
    private long _ms = -2;
    private bool _active;
    private bool _busy;

    public MiniForm(MainForm owner)
    {
        _owner = owner;
        InitializeComponent();
        DoubleBuffered = true;
        Icon = Icons.AppIcon(Color.FromArgb(37, 99, 235));

        var pos = AppSettings.MiniPos;
        var wa = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1280, 720);
        Point p = new Point(wa.Right - Width - 24, wa.Bottom - Height - 24);
        if (pos != null)
        {
            var saved = new Point(pos[0], pos[1]);
            if (Screen.AllScreens.Any(s => s.WorkingArea.Contains(new Rectangle(saved, new Size(60, 40))))) p = saved;
        }
        Location = p;

        ApplyRegion();
        ApplyLanguage();
        SyncButtonBack();
        ThemeManager.Changed += OnThemeChanged;
        L.Changed += OnLanguageChanged;
        _timer.Tick += async (s, e) => await RefreshAsync();
        ResizeEnd += (s, e) => AppSettings.MiniPos = new[] { Left, Top };
        Shown += async (s, e) =>
        {
            _timer.Start();
            await RefreshAsync();
        };
    }

    private void ApplyRegion()
    {
        using var path = Fx.RoundRect(new Rectangle(0, 0, Width, Height), 16);
        Region = new Region(path);
    }

    private void ApplyLanguage()
    {
        bool rtl = false;
        btnSwitch.Text = L.T("miniSwitch");
        Tips.Set(btnSwitch, "tipMiniSwitch");
        Tips.Set(btnMain, "tipMiniMain");
        Tips.Set(btnClose, "tipMiniClose");
        btnSwitch.Location = new Point(rtl ? 138 : 12, 84);
        btnMain.Location = new Point(rtl ? 60 : 170, 84);
        btnClose.Location = new Point(rtl ? 12 : 248, 84);
        Invalidate(true);
    }

    private void OnLanguageChanged() => ApplyLanguage();

    private void OnThemeChanged()
    {
        SyncButtonBack();
        Invalidate(true);
    }

    private void SyncButtonBack()
    {
        var c = ThemeManager.Current.BoxBase;
        BackColor = c;
        foreach (var b in new[] { btnSwitch, btnMain, btnClose }) { b.BackColor = c; b.Invalidate(); }
    }

    private async Task RefreshAsync()
    {
        if (_busy || IsDisposed) return;
        _busy = true;
        try
        {
            var adapters = await Task.Run(() => NetworkHelper.GetPhysicalAdapters());
            var a = adapters.FirstOrDefault(x => x.IsConnected);
            if (a == null)
            {
                _active = false;
                _adapter = L.T("miniNoAdapter");
                _dns = "";
                _ms = -2;
            }
            else
            {
                _active = true;
                _adapter = a.Name;
                var servers = a.DnsServers ?? new List<string>();
                _dns = servers.Count > 0 ? string.Join(" · ", servers) : L.T("dnsAutoWord");
                _ms = servers.Count > 0 ? await DnsProbe.AverageAsync(servers[0], 1, 1200) : -2;
            }
            if (!IsDisposed) Invalidate();
        }
        catch { }
        finally { _busy = false; }
    }

    private void btnSwitch_Click(object sender, EventArgs e)
    {
        var menu = new ContextMenuStrip { ShowImageMargin = true, RightToLeft = RightToLeft.No };
        var imgs = new List<Image>();
        Image Ic(string g)
        {
            var bmp = Icons.Render(g, 18, ThemeManager.Current.A1);
            imgs.Add(bmp);
            return bmp;
        }

        var profiles = ProfileStore.Load();
        foreach (var pr in profiles)
        {
            var cp = pr;
            var it = new ToolStripMenuItem(pr.Name + "  (" + pr.Dns1 + ")") { Image = Ic(Icons.Person) };
            it.Click += (s, a) => Apply(cp.ToEntry());
            menu.Items.Add(it);
        }
        if (profiles.Count > 0) menu.Items.Add(new ToolStripSeparator());

        foreach (var entry in DnsListService.LoadAll().Take(12))
        {
            var ce = entry;
            var it = new ToolStripMenuItem(entry.Name + "  (" + entry.Primary + ")") { Image = Ic(Icons.Globe) };
            it.Click += (s, a) => Apply(ce);
            menu.Items.Add(it);
        }

        menu.Items.Add(new ToolStripSeparator());
        var dhcp = new ToolStripMenuItem(L.T("trayDhcp")) { Image = Ic(Icons.Settings) };
        dhcp.Click += (s, a) =>
        {
            _owner.TrayReset();
            _ = DelayedRefresh();
        };
        menu.Items.Add(dhcp);

        UiFont.ApplyMenu(menu);
        menu.Closed += (s, a) => BeginInvoke(new Action(() =>
        {
            menu.Dispose();
            foreach (var im in imgs) im.Dispose();
        }));
        menu.Show(btnSwitch, new Point(0, 0), ToolStripDropDownDirection.AboveRight);
    }

    private void Apply(DnsEntry entry)
    {
        _owner.TrayApply(entry);
        _ = DelayedRefresh();
    }

    private async Task DelayedRefresh()
    {
        await Task.Delay(1800);
        await RefreshAsync();
    }

    private void btnMain_Click(object sender, EventArgs e) => _owner.ShowFromTray();

    private void btnClose_Click(object sender, EventArgs e) => Close();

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
        bool rtl = false;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using (var b = new LinearGradientBrush(ClientRectangle, th.BodyTop, th.BodyBottom, 90F))
            g.FillRectangle(b, ClientRectangle);

        var card = new Rectangle(1, 1, Width - 3, Height - 3);
        using (var p = Fx.RoundRect(card, 15))
        {
            using (var b = new SolidBrush(th.BoxBase)) g.FillPath(b, p);
            using (var pen = new Pen(th.A1, 2F)) g.DrawPath(pen, p);
        }

        Rectangle R(int x, int y, int w, int h) => rtl ? new Rectangle(Width - x - w, y, w, h) : new Rectangle(x, y, w, h);
        var fl = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix |
                 TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine |
                 (rtl ? TextFormatFlags.Right | TextFormatFlags.RightToLeft : TextFormatFlags.Left);

        Color dot = _active ? th.DotOn : th.DotOff;
        using (var b = new SolidBrush(dot)) g.FillEllipse(b, R(14, 17, 8, 8));

        using var fSmall = UiFont.Get();
        using var fBold = UiFont.GetMedium();
        TextRenderer.DrawText(g, _adapter, fSmall, R(28, 10, Width - 44, 22), th.TextSub, fl);
        TextRenderer.DrawText(g, _dns, fBold, R(14, 32, Width - 28, 22), th.Text, fl);

        string pt;
        Color pc;
        if (_ms == -2) { pt = ""; pc = th.TextMuted; }
        else if (_ms < 0) { pt = "timeout"; pc = th.PingBad; }
        else
        {
            pt = _ms + " ms";
            pc = _ms < 80 ? th.PingGood : _ms < 200 ? th.PingMid : th.PingBad;
        }
        if (pt.Length > 0)
        {
            using (var b = new SolidBrush(pc)) g.FillEllipse(b, R(14, 62, 8, 8));
            TextRenderer.DrawText(g, pt, fBold, R(28, 55, Width - 44, 22), pc, fl);
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _timer.Stop();
        _timer.Dispose();
        ThemeManager.Changed -= OnThemeChanged;
        L.Changed -= OnLanguageChanged;
        base.OnFormClosed(e);
    }
}
