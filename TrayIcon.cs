using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace DNSphere;

public sealed class TrayIcon : IDisposable
{
    private readonly MainForm _form;
    private readonly NotifyIcon _ni;
    private readonly ContextMenuStrip _menu;
    private string _url;
    private Action _click;
    private readonly List<Image> _images = new();
    private Icon _icon;
    private TrayState _state = TrayState.Off;
    private bool _disposed;
    private DateTime _lastHover = DateTime.MinValue;

    public enum TrayState { Ok, Warn, Off }

    [DllImport("user32.dll")] private static extern bool DestroyIcon(IntPtr h);

    public void SetTip(string text)
    {
        if (string.IsNullOrEmpty(text)) text = "DNSphere";
        if (text.Length > 63) text = text.Substring(0, 62) + "…";
        try { _ni.Text = text; } catch { }
    }

    public void SetState(TrayState state)
    {
        _state = state;
        UpdateIcon();
    }

    private void UpdateIcon()
    {
        if (_disposed) return;
        try
        {
            var th = ThemeManager.Current;
            Color dot = _state == TrayState.Ok ? th.DotOn : _state == TrayState.Warn ? th.DotWarn : th.DotOff;
            using var bmp = new Bitmap(32, 32);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var b = new LinearGradientBrush(new Rectangle(0, 0, 32, 32), th.A1, th.PrimaryDark, 60F))
                    g.FillEllipse(b, 0, 0, 30, 30);
                using var f = new Font(Icons.Family, 17F, FontStyle.Regular, GraphicsUnit.Pixel);
                TextRenderer.DrawText(g, Icons.Globe, f, new Rectangle(0, 0, 30, 30), Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
                using (var w = new SolidBrush(Color.White)) g.FillEllipse(w, 17, 17, 15, 15);
                using (var d = new SolidBrush(dot)) g.FillEllipse(d, 19.5F, 19.5F, 10, 10);
            }
            IntPtr h = bmp.GetHicon();
            var fresh = (Icon)Icon.FromHandle(h).Clone();
            DestroyIcon(h);
            var old = _icon;
            _icon = fresh;
            _ni.Icon = fresh;
            old?.Dispose();
        }
        catch { }
    }

    private void OnThemeChanged() => UpdateIcon();

    private void OnPower(object sender, Microsoft.Win32.PowerModeChangedEventArgs e)
    {
        if (e.Mode == Microsoft.Win32.PowerModes.Resume) Revive();
    }

    private void OnSession(object sender, Microsoft.Win32.SessionSwitchEventArgs e)
    {
        if (e.Reason == Microsoft.Win32.SessionSwitchReason.SessionUnlock
            || e.Reason == Microsoft.Win32.SessionSwitchReason.ConsoleConnect
            || e.Reason == Microsoft.Win32.SessionSwitchReason.RemoteConnect) Revive();
    }

    private void Revive()
    {
        try
        {
            if (_disposed || _form.IsDisposed || !_form.IsHandleCreated) return;
            _form.BeginInvoke(new Action(() =>
            {
                if (_disposed) return;
                try
                {
                    _ni.Visible = false;
                    _ni.Visible = true;
                    UpdateIcon();
                }
                catch { }
            }));
        }
        catch { }
    }

    private Image Ic(string glyph)
    {
        var bmp = Icons.Render(glyph, 18, ThemeManager.Current.A1);
        _images.Add(bmp);
        return bmp;
    }

    public TrayIcon(MainForm form)
    {
        _form = form;
        _menu = new ContextMenuStrip { ShowImageMargin = true };
        _ni = new NotifyIcon
        {
            Icon = form.Icon ?? SystemIcons.Application,
            Text = "DNSphere",
            Visible = true,
            ContextMenuStrip = _menu
        };

        _ni.MouseMove += (s, e) =>
        {
            if ((DateTime.UtcNow - _lastHover).TotalSeconds < 20) return;
            _lastHover = DateTime.UtcNow;
            _form.RefreshTrayInfo();
        };
        ThemeManager.Changed += OnThemeChanged;
        Microsoft.Win32.SystemEvents.PowerModeChanged += OnPower;
        Microsoft.Win32.SystemEvents.SessionSwitch += OnSession;
        UpdateIcon();
        _ni.MouseClick += (s, e) =>
        {
            if (e.Button == MouseButtons.Left) _form.ShowFromTray();
        };
        _ni.BalloonTipClicked += (s, e) =>
        {
            if (_click != null) { var a = _click; _click = null; a(); }
            else if (!string.IsNullOrEmpty(_url)) OpenUrl(_url);
        };
        _menu.Opening += (s, e) => Build();
        L.Changed += Build;
        Build();
    }

    public void ShowHint() { if (AppSettings.TrayNotify) Notify("DNSphere", L.T("trayHint"), null); }

    public void NotifyAction(string title, string text, Action onClick)
    {
        if (!AppSettings.TrayNotify) return;
        Notify(title, text, null);
        _click = onClick;
    }

    public void Notify(string title, string text, string url)
    {
        if (!AppSettings.TrayNotify) return;
        _url = url;
        _click = null;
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
        foreach (var im in _images) im.Dispose();
        _images.Clear();

        _menu.RightToLeft = L.Rtl ? RightToLeft.Yes : RightToLeft.No;
        _menu.Font = UiFont.Get(10F);

        var show = new ToolStripMenuItem(L.T("trayShow")) { Tag = "medium", Image = Ic(Icons.Globe) };
        show.Click += (s, e) => _form.ShowFromTray();
        _menu.Items.Add(show);
        _menu.Items.Add(new ToolStripSeparator());

        var quick = new ToolStripMenuItem(L.T("trayQuick")) { Image = Ic(Icons.Speed) };
        foreach (var entry in DnsListService.LoadAll().Take(20))
        {
            var item = new ToolStripMenuItem(entry.Name + "  (" + entry.Primary + ")") { Image = Ic(Icons.Globe) };
            var captured = entry;
            item.Click += (s, e) => _form.TrayApply(captured);
            quick.DropDownItems.Add(item);
        }
        _menu.Items.Add(quick);

        var best = _form.AutoBest;
        if (best != null)
        {
            var ab = new ToolStripMenuItem(L.F("trayAutoBest", best.Name, _form.AutoBestMs)) { Tag = "medium", Image = Ic(Icons.Star) };
            ab.Click += (s, e) => _form.TrayApply(best);
            _menu.Items.Add(ab);
        }

        var profs = new ToolStripMenuItem(L.T("trayProfiles")) { Image = Ic("\uE716") };
        var plist = ProfileStore.Load();
        if (plist.Count == 0) profs.DropDownItems.Add(new ToolStripMenuItem(L.T("profileNone")) { Enabled = false });
        foreach (var pr in plist)
        {
            var pi = new ToolStripMenuItem(pr.Name + "  (" + pr.Dns1 + ")") { Image = Ic(Icons.Person) };
            var cp = pr;
            pi.Click += (s, e) => _form.TrayApply(cp.ToEntry());
            profs.DropDownItems.Add(pi);
        }
        _menu.Items.Add(profs);

        var dhcp = new ToolStripMenuItem(L.T("trayDhcp")) { Image = Ic(Icons.Settings) };
        dhcp.Click += (s, e) => _form.TrayReset();
        _menu.Items.Add(dhcp);

        var flush = new ToolStripMenuItem(L.T("trayFlush")) { Image = Ic(Icons.Flush) };
        flush.Click += (s, e) => _form.TrayFlush();
        _menu.Items.Add(flush);
        _menu.Items.Add(new ToolStripSeparator());

        var update = new ToolStripMenuItem(L.T("checkUpdate")) { Image = Ic(Icons.Refresh) };
        update.Click += (s, e) => _ = _form.CheckUpdatesAsync(false);
        _menu.Items.Add(update);

        var autoUpdate = new ToolStripMenuItem(L.T("trayAutoUpdate")) { Checked = AppSettings.CheckUpdates, Image = Ic("\uE823") };
        autoUpdate.Click += (s, e) => AppSettings.CheckUpdates = !AppSettings.CheckUpdates;
        _menu.Items.Add(autoUpdate);

        var auto = new ToolStripMenuItem(L.T("trayAutoTest")) { Image = Ic(Icons.Speed) };
        foreach (int hrs in new[] { 0, 5, 15, 30, 60, 180 })
        {
            int captured = hrs;
            var it = new ToolStripMenuItem(hrs == 0 ? L.T("trayAutoOff") : hrs < 60 ? L.F("trayAutoMin", hrs) : L.F("trayAutoHours", hrs / 60)) { Checked = AppSettings.AutoTestMinutes == hrs };
            it.Click += (s, e) => _form.SetAutoTest(captured);
            auto.DropDownItems.Add(it);
        }
        auto.DropDownItems.Add(new ToolStripSeparator());
        var applyBest = new ToolStripMenuItem(L.T("trayAutoApplyBest")) { Checked = AppSettings.AutoApplyBest };
        applyBest.Click += (s, e) => AppSettings.AutoApplyBest = !AppSettings.AutoApplyBest;
        auto.DropDownItems.Add(applyBest);
        var nowItem = new ToolStripMenuItem(L.T("trayAutoNow")) { Image = Ic(Icons.Refresh) };
        nowItem.Click += (s, e) => _ = _form.RunAutoTestAsync(true);
        auto.DropDownItems.Add(nowItem);
        _menu.Items.Add(auto);

        var miniItem = new ToolStripMenuItem(L.T("trayMini")) { Checked = AppSettings.MiniMode, Image = Ic("\uE8A7") };
        miniItem.Click += (s, e) => { AppSettings.MiniMode = !AppSettings.MiniMode; _form.UpdateMini(); };
        _menu.Items.Add(miniItem);

        var rollback = new ToolStripMenuItem(L.T("trayRollback")) { Checked = AppSettings.AutoRollback, Image = Ic(Icons.Restore) };
        rollback.Click += (s, e) => AppSettings.AutoRollback = !AppSettings.AutoRollback;
        _menu.Items.Add(rollback);

        var closeTray = new ToolStripMenuItem(L.T("trayClose")) { Checked = AppSettings.CloseToTray, Image = Ic("\uE73F") };
        closeTray.Click += (s, e) => AppSettings.CloseToTray = !AppSettings.CloseToTray;
        _menu.Items.Add(closeTray);

        var startup = new ToolStripMenuItem(L.T("trayStartup")) { Checked = StartupManager.IsEnabled(), Image = Ic("\uE768") };
        startup.Click += (s, e) =>
        {
            bool want = !startup.Checked;
            bool ok = want ? StartupManager.Enable() : StartupManager.Disable();
            if (ok) AppSettings.StartWithWindows = want;
            else Notify("DNSphere", L.T("startupFail"), null);
        };
        _menu.Items.Add(startup);

        var lang = new ToolStripMenuItem(L.T("trayLang")) { Image = Ic("\uE774") };
        lang.Click += (s, e) => L.Toggle();
        _menu.Items.Add(lang);
        _menu.Items.Add(new ToolStripSeparator());

        var exit = new ToolStripMenuItem(L.T("trayExit")) { Image = Ic("\uE711") };
        exit.Click += (s, e) => _form.ExitApp();
        _menu.Items.Add(exit);
        UiFont.ApplyMenu(_menu);
    }

    public void Dispose()
    {
        _disposed = true;
        L.Changed -= Build;
        Microsoft.Win32.SystemEvents.PowerModeChanged -= OnPower;
        Microsoft.Win32.SystemEvents.SessionSwitch -= OnSession;
        ThemeManager.Changed -= OnThemeChanged;
        foreach (var im in _images) im.Dispose();
        _ni.Visible = false;
        _ni.Dispose();
        _icon?.Dispose();
        _icon = null;
        _menu.Dispose();
    }
}
