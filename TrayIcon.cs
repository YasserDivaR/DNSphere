namespace DNSphere;

public sealed class TrayIcon : IDisposable
{
    private readonly MainForm _form;
    private readonly NotifyIcon _ni;
    private readonly ContextMenuStrip _menu;
    private string _url;

    public TrayIcon(MainForm form)
    {
        _form = form;
        _menu = new ContextMenuStrip { ShowImageMargin = false };
        _ni = new NotifyIcon
        {
            Icon = form.Icon ?? SystemIcons.Application,
            Text = "DNSphere",
            Visible = true,
            ContextMenuStrip = _menu
        };

        _ni.MouseDoubleClick += (s, e) =>
        {
            if (e.Button == MouseButtons.Left) _form.ShowFromTray();
        };
        _ni.BalloonTipClicked += (s, e) =>
        {
            if (!string.IsNullOrEmpty(_url)) OpenUrl(_url);
        };
        _menu.Opening += (s, e) => Build();
        L.Changed += Build;
        Build();
    }

    public void ShowHint() => Notify("DNSphere", L.T("trayHint"), null);

    public void Notify(string title, string text, string url)
    {
        _url = url;
        _ni.BalloonTipTitle = title;
        _ni.BalloonTipText = text;
        _ni.BalloonTipIcon = ToolTipIcon.Info;
        _ni.ShowBalloonTip(4000);
    }

    public static void OpenUrl(string url)
    {
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch { }
    }

    private void Build()
    {
        var old = _menu.Items.Cast<ToolStripItem>().ToList();
        _menu.Items.Clear();
        foreach (var o in old) o.Dispose();

        _menu.RightToLeft = L.Rtl ? RightToLeft.Yes : RightToLeft.No;
        _menu.Font = UiFont.Get(10F);

        var show = new ToolStripMenuItem(L.T("trayShow")) { Font = UiFont.Get(10F, FontStyle.Bold) };
        show.Click += (s, e) => _form.ShowFromTray();
        _menu.Items.Add(show);
        _menu.Items.Add(new ToolStripSeparator());

        var quick = new ToolStripMenuItem(L.T("trayQuick"));
        foreach (var entry in DnsListService.LoadAll().Take(20))
        {
            var item = new ToolStripMenuItem(entry.Name + "  (" + entry.Primary + ")");
            var captured = entry;
            item.Click += (s, e) => _form.TrayApply(captured);
            quick.DropDownItems.Add(item);
        }
        _menu.Items.Add(quick);

        var dhcp = new ToolStripMenuItem(L.T("trayDhcp"));
        dhcp.Click += (s, e) => _form.TrayReset();
        _menu.Items.Add(dhcp);

        var flush = new ToolStripMenuItem(L.T("trayFlush"));
        flush.Click += (s, e) => _form.TrayFlush();
        _menu.Items.Add(flush);
        _menu.Items.Add(new ToolStripSeparator());

        var update = new ToolStripMenuItem(L.T("checkUpdate"));
        update.Click += (s, e) => _ = _form.CheckUpdatesAsync(false);
        _menu.Items.Add(update);

        var autoUpdate = new ToolStripMenuItem(L.T("trayAutoUpdate")) { Checked = AppSettings.CheckUpdates };
        autoUpdate.Click += (s, e) => AppSettings.CheckUpdates = !AppSettings.CheckUpdates;
        _menu.Items.Add(autoUpdate);

        var closeTray = new ToolStripMenuItem(L.T("trayClose")) { Checked = AppSettings.CloseToTray };
        closeTray.Click += (s, e) => AppSettings.CloseToTray = !AppSettings.CloseToTray;
        _menu.Items.Add(closeTray);

        var startup = new ToolStripMenuItem(L.T("trayStartup")) { Checked = StartupManager.IsEnabled() };
        startup.Click += (s, e) =>
        {
            bool want = !startup.Checked;
            bool ok = want ? StartupManager.Enable() : StartupManager.Disable();
            if (ok) AppSettings.StartWithWindows = want;
            else Notify("DNSphere", L.T("startupFail"), null);
        };
        _menu.Items.Add(startup);

        var lang = new ToolStripMenuItem(L.T("trayLang"));
        lang.Click += (s, e) => L.Toggle();
        _menu.Items.Add(lang);
        _menu.Items.Add(new ToolStripSeparator());

        var exit = new ToolStripMenuItem(L.T("trayExit"));
        exit.Click += (s, e) => _form.ExitApp();
        _menu.Items.Add(exit);
    }

    public void Dispose()
    {
        L.Changed -= Build;
        _ni.Visible = false;
        _ni.Dispose();
        _menu.Dispose();
    }
}
