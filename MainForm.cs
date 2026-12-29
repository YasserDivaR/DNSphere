using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace DNSphere;

public partial class MainForm : ReaLTaiizor.Forms.MaterialForm
{
    private const string Slogan = "Ignite Your Network. Discover. Analyze. Optimize.";
    private const string DefaultDns1 = "8.8.4.4";
    private const string DefaultDns2 = "1.0.0.3";

    private readonly List<AdapterCard> _cards = new();
    private AdapterCard _selected;
    private StatusRenderer statusRenderer;
    private bool _wasMinimized;

    private readonly List<DnsCard> _dnsCards = new();
    private DnsCard _selectedDns;
    private bool _suppressDnsEvent;
    private int _pingVersion;
    private bool _startHidden;
    private bool _exit;
    private bool _loaded;
    private TrayIcon _tray;
    private string _updateUrl;
    private readonly ToolTip _tip = CreateTip();

    private static ToolTip CreateTip()
    {
        var t = new ToolTip();
        UiFont.StyleTip(t);
        return t;
    }

    [DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("kernel32.dll")] private static extern bool SetProcessWorkingSetSize(IntPtr proc, IntPtr min, IntPtr max);

    private static void TrimMemory()
    {
        Task.Run(() =>
        {
            try
            {
                GC.Collect();
                using var p = System.Diagnostics.Process.GetCurrentProcess();
                SetProcessWorkingSetSize(p.Handle, (IntPtr)(-1), (IntPtr)(-1));
            }
            catch { }
        });
    }

    public MainForm() : this(false) { }

    public MainForm(bool startHidden)
    {
        _startHidden = startHidden;
        InitializeComponent();
        FormMemory.Restore(this, "main");

        statusRenderer = new StatusRenderer();
        statusStrip.Renderer = statusRenderer;
        lblStatusIcon.Font = Icons.GetFont(13F);

        ReaLTaiizor.Manager.MaterialSkinManager.Instance.AddFormToManage(this);
        ThemeManager.ApplyMaterial();

        UiFont.TryApplyToMaterialSkin(ReaLTaiizor.Manager.MaterialSkinManager.Instance);
        UiFont.ApplyTo(this);
        UiFont.Guard(this);
        HookLabels();
        ThemeManager.Changed += OnThemeChanged;

        SizeChanged += (s, e) =>
        {
            if (WindowState == FormWindowState.Minimized) { _wasMinimized = true; return; }
            if (!_wasMinimized) return;
            _wasMinimized = false;
            BeginInvoke(new Action(() =>
            {
                UiFont.ApplyTo(this);
                FixLabelColors();
                Invalidate(true);
            }));
        };
        Shown += (s, e) =>
        {
            UiFont.TryApplyToMaterialSkin(ReaLTaiizor.Manager.MaterialSkinManager.Instance);
            UiFont.ApplyTo(this);
            FixLabelColors();
            Invalidate(true);
        };

        ApplyIcons();
        SetupScrollBars();
        _tray = new TrayIcon(this);
        DnsProbe.CustomDomain = AppSettings.TestDomain;
        ConfigureAutoTimer();
        ConfigureWatcher();
        UpdateMini();
        RefreshTrayInfo();
        L.Changed += OnLanguageChanged;
        ApplyLanguage();

        DoubleBuffered = true;
        SetStyle(ControlStyles.ResizeRedraw, true);

        txtDns1.Text = DefaultDns1;
        txtDns2.Text = DefaultDns2;
        txtDns1.TextChanged += DnsTextChanged;
        txtDns2.TextChanged += DnsTextChanged;

        boxActions.SizeChanged += (s, e) => LayoutActions();
        LayoutActions();

        flowAdapters.SizeChanged += (s, e) => ResizeCards();
        flowDns.SizeChanged += (s, e) => ResizeDnsCards();
        btnView.Glyph = AppSettings.CompactCards ? Icons.Grid : Icons.List;

        Load += (s, e) => InitData();

        if (AppSettings.CheckUpdates) _ = CheckUpdatesDelayedAsync();
        if (startHidden && AppSettings.AutoApplyOnStart) _ = AutoApplyAtStartupAsync();
    }

    private async Task AutoApplyAtStartupAsync()
    {
        try
        {
            var dns = AppSettings.LastDns;
            if (dns == null) return;
            for (int attempt = 0; attempt < 8; attempt++)
            {
                await Task.Delay(attempt == 0 ? 6000 : 8000);
                if (IsDisposed) return;
                var adapters = await Task.Run(NetworkHelper.GetPhysicalAdapters);
                var target = adapters.FirstOrDefault(a => a.IsConnected && a.Id == AppSettings.LastAdapterId)
                             ?? adapters.FirstOrDefault(a => a.IsConnected);
                if (target == null) continue;
                if (!StartupDns.IsAutomatic(target.Id)) return;
                var (ok, msg) = ApplyServers(target, dns);
                if (!ok) { _tray?.Notify("DNSphere", msg(), null); return; }
                string name = DnsListService.LoadAll().FirstOrDefault(d => string.Equals(d.Primary, dns[0], StringComparison.OrdinalIgnoreCase))?.Name ?? dns[0];
                string adapterName = target.Name;
                Func<string> build = () => L.F("autoApplied", name, adapterName);
                SetStatusF(build, false);
                _tray?.Notify("DNSphere", build(), null);
                return;
            }
        }
        catch { }
    }

    private void InitData()
    {
        if (_loaded) return;
        _loaded = true;
        LoadAdapters();
        BuildDnsCards(DnsListService.LoadAll());
        FillDnsFromSelected();
    }

    protected override void SetVisibleCore(bool value)
    {
        if (_startHidden)
        {
            if (!IsHandleCreated) CreateHandle();
            value = false;
        }
        base.SetVisibleCore(value);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!_exit && AppSettings.CloseToTray && e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            Hide();
            _tray?.ShowHint();
            BeginInvoke(new Action(TrimMemory));
            return;
        }
        base.OnFormClosing(e);
    }

    public void ShowFromTray()
    {
        _startHidden = false;
        InitData();
        if (!Visible) Show();
        if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
        Activate();
        BringToFront();
        SetForegroundWindow(Handle);
    }

    public void ExitApp()
    {
        _exit = true;
        StatsStore.Flush();
        HookNet(false);
        _mini?.Close();
        _alert?.Close();
        Close();
        Application.Exit();
    }

    private void OnLanguageChanged()
    {
        ApplyLanguage();
        if (_statusBuilder != null) SetStatusF(_statusBuilder, _statusError);
        foreach (var c in _cards) c.Invalidate();
        Invalidate(true);
    }

    private void ApplyLanguage()
    {
        btnAbout.Text = L.T("about");
        btnLang.Text = L.T("langBtn");
        btnProfiles.Text = L.T("profiles");
        btnSettings.Text = L.T("settings");
        btnStats.Text = L.T("stats");
        btnCompare.Text = L.T("compare");
        Tips.Set(btnCompare, "tipCompare");
        Tips.Set(btnStats, "tipStats");
        lblAdapters.Text = L.T("adapters");
        lblDnsList.Text = L.T("dnsList");
        btnDnsRefresh.Text = L.T("updateList");
        btnPingAll.Text = L.T("testAll");
        btnManage.Text = L.T("manage");
        btnBest.Text = L.T("best");
        btnRestore.Text = L.T("restore");
        txtDns1.Hint = L.T("hintDns1");
        txtDns2.Hint = L.T("hintDns2");
        btnDefault.Text = L.T("default");
        btnRefresh.Text = L.T("refresh");
        btnReset.Text = L.T("reset");
        btnApply.Text = L.T("apply");
        txtSearch.Hint = L.T("search");
        txtSearch.ApplyDirection();
        _tip.SetToolTip(btnView, L.T("tipView"));
        Tips.Set(btnApply, "tipApply");
        Tips.Set(btnReset, "tipReset");
        Tips.Set(btnRefresh, "tipRefresh");
        Tips.Set(btnFlush, "tipFlush");
        Tips.Set(btnManage, "tipManage");
        Tips.Set(btnAbout, "tipAbout");
        Tips.Set(btnProfiles, "tipProfiles");
        Tips.Set(btnSettings, "tipSettings");
        Tips.Set(btnPingAll, "tipPingAll");
        Tips.Set(btnBest, "tipBest");
        Tips.Set(btnRestore, "tipRestore");
        Tips.Set(btnDnsRefresh, "tipDnsUpdate");
        UpdateEmptyState();

        var rtl = L.Rtl ? RightToLeft.Yes : RightToLeft.No;
        var align = L.Rtl ? ContentAlignment.MiddleLeft : ContentAlignment.MiddleRight;
        lblAdapters.RightToLeft = rtl;
        lblAdapters.TextAlign = align;
        lblDnsList.RightToLeft = rtl;
        lblDnsList.TextAlign = align;
        statusStrip.RightToLeft = rtl;
        lblStatus.RightToLeft = rtl;
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;

        _tip.SetToolTip(lblDnsList, L.T("tipDnsList"));
        _tip.SetToolTip(btnLang, L.T("tipLang"));
        Invalidate(true);
    }

    private void btnLang_Click(object sender, EventArgs e) => L.Toggle();

    private async Task CheckUpdatesDelayedAsync()
    {
        try
        {
            await Task.Delay(5000);
            await CheckUpdatesAsync(true);
        }
        catch { }
    }

    public async Task CheckUpdatesAsync(bool silent)
    {
        if (!silent) SetStatusKey("checking", false);
        var r = await UpdateService.CheckAsync();
        if (IsDisposed) return;

        if (r.Success && r.IsNewer)
        {
            _updateUrl = r.Url;
            SetStatusKey("newVersion", false, r.Tag);
            _tray?.Notify("DNSphere", L.F("newVersion", r.Tag), r.Url);
        }
        else if (!silent)
        {
            if (r.Success) SetStatusKey("upToDate", false);
            else SetStatusF(() => L.T("updateFailed") + r.Error, true);
        }
    }

    private void LayoutActions()
    {
        const int pad = 16, gap = 16;
        int w = boxActions.ClientSize.Width;
        if (w < 400) return;

        boxActions.SuspendLayout();

        const int rightW = 220;
        int rx = w - pad - rightW;
        btnDefault.SetBounds(rx, 20, rightW, 36);
        btnApply.SetBounds(rx, 76, rightW, 42);

        const int txtW = 280;
        int x2 = pad + txtW + gap;
        txtDns1.SetBounds(pad, 14, txtW, 48);
        txtDns2.SetBounds(x2, 14, txtW, 48);
        btnFlush.SetBounds(pad, 76, txtW, 42);
        btnReset.SetBounds(x2, 76, txtW, 42);

        boxActions.ResumeLayout(true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        using (var f = new Font(UiFont.Get(10F).FontFamily, 9F, FontStyle.Regular))
        {
            var bar = new Rectangle(0, 24, ClientSize.Width, 40);
            TextRenderer.DrawText(e.Graphics, Slogan, f, bar, Color.FromArgb(235, 255, 255, 255),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        }
        using var pen = new Pen(ThemeManager.Current.Primary, 2F) { Alignment = System.Drawing.Drawing2D.PenAlignment.Inset };
        var r = ClientRectangle;
        e.Graphics.DrawRectangle(pen, r.X, r.Y, r.Width - 1, r.Height - 1);
    }

    private void HookLabels()
    {
        foreach (var l in new[] { lblAdapters, lblDnsList })
        {
            l.BackColorChanged += (s, e) => FixLabelColors();
            l.LocationChanged += (s, e) => FixLabelColors();
        }
        lblAdapters.ForeColorChanged += (s, e) => FixLabelColors();
        lblDnsList.ForeColorChanged += (s, e) => FixLabelColors();
        pnlBody.SizeChanged += (s, e) => FixLabelColors();
        FixLabelColors();
    }

    private void FixLabelColors()
    {
        foreach (var l in new[] { lblAdapters, lblDnsList })
        {
            var c = pnlBody.ColorAtY(l.Top + l.Height / 2);
            if (l.BackColor != c) l.BackColor = c;
        }

        var f1 = ThemeManager.Current.LabelColor(ThemeRole.Actions);
        var f2 = ThemeManager.Current.LabelColor(ThemeRole.Dns);
        if (lblAdapters.ForeColor != f1) lblAdapters.ForeColor = f1;
        if (lblDnsList.ForeColor != f2) lblDnsList.ForeColor = f2;
    }

    private void SetupScrollBars()
    {
        new ModernScrollBar { Role = ThemeRole.Adapters }.Attach(flowAdapters);
        new ModernScrollBar { Role = ThemeRole.Dns }.Attach(flowDns);
    }

    private bool _statusError;
    private string _statusRaw;

    private void OnThemeChanged()
    {
        FixLabelColors();
        var th = ThemeManager.Current;
        var color = _statusError ? th.ErrText : th.OkText;
        lblStatus.ForeColor = color;
        lblStatusIcon.ForeColor = color;
        lblStatus.Invalidate();
        lblStatusIcon.Invalidate();
        statusStrip.Invalidate(true);
        statusStrip.Update();
        Invalidate(true);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        ThemeManager.Changed -= OnThemeChanged;
        L.Changed -= OnLanguageChanged;
        _tray?.Dispose();
        base.OnFormClosed(e);
    }

    private void ApplyIcons()
    {
        Icon = Icons.AppIcon(Color.FromArgb(37, 99, 235));
    }

    private void LoadAdapters()
    {
        string previousId = _selected?.Adapter.Id;

        try
        {
            flowAdapters.SuspendLayout();
            foreach (var c in flowAdapters.Controls.Cast<Control>().ToList())
            {
                flowAdapters.Controls.Remove(c);
                c.Dispose();
            }
            _cards.Clear();
            _selected = null;

            var adapters = NetworkHelper.GetPhysicalAdapters();
            foreach (var a in adapters)
            {
                var card = new AdapterCard(a);
                card.Click += Card_Click;
                flowAdapters.Controls.Add(card);
                _cards.Add(card);
            }

            ResizeCards();
            flowAdapters.ResumeLayout(true);

            if (_cards.Count == 0)
            {
                SetStatusKey("noAdapters", true);
                return;
            }

            var target = _cards.FirstOrDefault(c => c.Adapter.Id == previousId)
                      ?? _cards.FirstOrDefault(c => c.Adapter.IsConnected)
                      ?? _cards[0];
            SelectCard(target);
            ApplyTrayInfo(_cards.Select(c => c.Adapter).ToList());

            SetStatusKey("adaptersFound", false, _cards.Count);
        }
        catch (Exception ex)
        {
            flowAdapters.ResumeLayout(true);
            SetStatusF(() => L.T("adaptersError") + ex.Message, true);
        }
    }

    private void ResizeCards()
    {
        int w = Math.Max(300, flowAdapters.Width - SystemInformation.VerticalScrollBarWidth - 6 - flowAdapters.Padding.Left);
        if (_cards.All(c => c.Width == w)) return;

        flowAdapters.SuspendLayout();
        foreach (var c in _cards) c.Width = w;
        flowAdapters.ResumeLayout(true);
    }

    private void Card_Click(object sender, EventArgs e)
    {
        if (sender is not AdapterCard card) return;
        SelectCard(card);

        var servers = card.Adapter.DnsServers ?? new List<string>();
        txtDns1.Text = servers.Count > 0 ? servers[0] : "";
        txtDns2.Text = servers.Count > 1 ? servers[1] : "";
    }

    private void FillDnsFromSelected()
    {
        var servers = _selected?.Adapter.DnsServers;
        string d1 = servers != null && servers.Count > 0 ? servers[0] : DefaultDns1;
        string d2 = servers != null && servers.Count > 0
            ? (servers.Count > 1 ? servers[1] : "")
            : DefaultDns2;

        _suppressDnsEvent = true;
        txtDns1.Text = d1;
        txtDns2.Text = d2;
        _suppressDnsEvent = false;
        SyncDnsSelectionWithText();
    }

    private void SelectCard(AdapterCard card)
    {
        foreach (var c in _cards) c.Selected = false;
        card.Selected = true;
        _selected = card;
    }

    private AdapterInfo SelectedAdapter() => _selected?.Adapter;

    private void BuildDnsCards(List<DnsEntry> list)
    {
        flowDns.SuspendLayout();
        foreach (var c in flowDns.Controls.Cast<Control>().ToList())
        {
            flowDns.Controls.Remove(c);
            c.Dispose();
        }
        _dnsCards.Clear();
        _selectedDns = null;
        _pingVersion++;

        var made = new List<Control>(list.Count);
        foreach (var entry in list)
        {
            var card = new DnsCard(entry) { Compact = AppSettings.CompactCards };
            card.Click += DnsCard_Click;
            card.HistoryRequested += DnsCard_History;
            made.Add(card);
            _dnsCards.Add(card);
        }
        flowDns.Controls.AddRange(made.ToArray());

        ResizeDnsCards();
        flowDns.ResumeLayout(true);

        SyncDnsSelectionWithText();
        if (!string.IsNullOrWhiteSpace(txtSearch.Text)) ApplyFilter();
        UpdateEmptyState();
    }

    private void UpdateEmptyState()
    {
        if (!_loaded) return;
        bool noCards = _dnsCards.Count == 0;
        bool noMatch = !noCards && !_dnsCards.Any(c => c.Visible);
        emptyDns.Text = L.T(noCards ? "emptyList" : "emptySearch");
        emptyDns.Glyph = noCards ? Icons.Globe : Icons.SearchGlyph;
        emptyDns.Visible = noCards || noMatch;
        if (emptyDns.Visible) emptyDns.BringToFront();
    }

    private void btnView_Click(object sender, EventArgs e)
    {
        AppSettings.CompactCards = !AppSettings.CompactCards;
        btnView.Glyph = AppSettings.CompactCards ? Icons.Grid : Icons.List;
        flowDns.SuspendLayout();
        foreach (var c in _dnsCards) c.Compact = AppSettings.CompactCards;
        flowDns.ResumeLayout(true);
        flowDns.AutoScrollPosition = new Point(0, 0);
        btnView.Invalidate();
    }

    private void ResizeDnsCards()
    {
        foreach (var c in _dnsCards)
            if (c.Width != 290) c.Width = 290;
    }

    private void DnsCard_Click(object sender, EventArgs e)
    {
        if (sender is not DnsCard card) return;

        _suppressDnsEvent = true;
        txtDns1.Text = card.Entry.Primary;
        txtDns2.Text = card.Entry.Secondary ?? "";
        _suppressDnsEvent = false;

        SelectDns(card);
        SetStatusKey("dnsSelected", false, card.Entry.Name);

        _ = PingCardAsync(card);
    }

    private async Task PingCardAsync(DnsCard card)
    {
        int ver = _pingVersion;
        card.SetPingMeasuring();
        long ms = await DnsProbe.AverageAsync(card.Entry.Primary, AppSettings.TestCount, AppSettings.TestTimeout);
        if (ver != _pingVersion || card.IsDisposed) return;
        card.SetPing(ms);
        PingHistory.Add(card.Entry.Primary, ms);
        StatsStore.RecordPing(card.Entry.Primary, card.Entry.Name, ms);
        PingHistory.Save();
    }

    private async void btnPingAll_Click(object sender, EventArgs e) => await RunTestAllAsync();

    private async Task<DnsCard> RunTestAllAsync()
    {
        if (_dnsCards.Count == 0) return null;

        int ver = _pingVersion;
        var cards = _dnsCards.ToList();

        btnPingAll.Enabled = false;
        btnBest.Enabled = false;
        btnDnsRefresh.Enabled = false;
        btnPingAll.Busy = true;
        progressDns.Running = true;
        foreach (var c0 in cards) c0.IsBest = false;
        SetStatusKey("testing", false);

        try
        {
            using var gate = new SemaphoreSlim(AppSettings.TestParallel);
            await Task.WhenAll(cards.Select(async c =>
            {
                await gate.WaitAsync();
                try
                {
                    c.SetPingMeasuring();
                    long ms = await DnsProbe.AverageAsync(c.Entry.Primary, AppSettings.TestCount, AppSettings.TestTimeout);
                    if (ver == _pingVersion && !c.IsDisposed)
                    {
                        c.SetPing(ms);
                        PingHistory.Add(c.Entry.Primary, ms);
                        StatsStore.RecordPing(c.Entry.Primary, c.Entry.Name, ms);
                    }
                }
                finally { gate.Release(); }
            }));

            PingHistory.Save();
            if (ver != _pingVersion) return null;

            SortByPing();
            var top = cards.Where(c => c.PingMs >= 0).OrderBy(c => c.PingMs).FirstOrDefault();
            if (top != null) top.IsBest = true;
            int ok = cards.Count(c => c.PingMs >= 0);
            if (ok == 0) SetStatusKey("noneResponded", true);
            else SetStatusKey("testDone", false, ok, cards.Count);
            return cards.Where(c => c.PingMs >= 0).OrderBy(c => c.PingMs).FirstOrDefault();
        }
        finally
        {
            btnPingAll.Busy = false;
            progressDns.Running = false;
            btnPingAll.Enabled = true;
            btnBest.Enabled = true;
            btnDnsRefresh.Enabled = true;
        }
    }

    private async void btnBest_Click(object sender, EventArgs e)
    {
        var adapter = SelectedAdapter();
        if (adapter == null)
        {
            SetStatusKey("pickAdapter", true);
            return;
        }

        var best = await RunTestAllAsync();
        if (best == null) return;

        _suppressDnsEvent = true;
        txtDns1.Text = best.Entry.Primary;
        txtDns2.Text = best.Entry.Secondary ?? "";
        _suppressDnsEvent = false;
        SelectDns(best);

        var list = new List<string> { best.Entry.Primary };
        if (!string.IsNullOrWhiteSpace(best.Entry.Secondary)) list.Add(best.Entry.Secondary);

        var (ok, msg) = ApplyServers(adapter, list.ToArray());
        string adapterName = adapter.Name;
        string bestName = best.Entry.Name;
        long bestMs = best.PingMs;
        SetStatusF(ok ? () => L.F("bestApplied", bestName, bestMs, adapterName) : msg, !ok);
    }

    private void ApplyFilter()
    {
        string q = (txtSearch.Text ?? "").Trim();
        int shown = 0;

        flowDns.SuspendLayout();
        foreach (var c in _dnsCards)
        {
            bool match = q.Length == 0 || MatchesQuery(c.Entry, q);
            if (c.Visible != match) c.Visible = match;
            if (match) shown++;
        }
        flowDns.ResumeLayout(true);
        flowDns.AutoScrollPosition = new Point(0, 0);
        UpdateEmptyState();

        if (q.Length > 0) SetStatusKey("searchCount", false, shown);
    }

    private static bool MatchesQuery(DnsEntry e, string q) =>
        Contains(e.Name, q) || Contains(e.Primary, q) || Contains(e.Secondary, q) || Contains(e.Description, q);

    private static bool Contains(string s, string q) =>
        !string.IsNullOrEmpty(s) && s.Contains(q, StringComparison.OrdinalIgnoreCase);

    private void txtSearch_TextChanged(object sender, EventArgs e) => ApplyFilter();

    private void SortByPing()
    {
        var sorted = _dnsCards
            .OrderBy(c => c.PingMs >= 0 ? c.PingMs : long.MaxValue)
            .ToList();

        flowDns.SuspendLayout();
        for (int i = 0; i < sorted.Count; i++)
            flowDns.Controls.SetChildIndex(sorted[i], i);
        flowDns.ResumeLayout(true);
        flowDns.AutoScrollPosition = new Point(0, 0);

        _dnsCards.Clear();
        _dnsCards.AddRange(sorted);
    }

    private void SelectDns(DnsCard card)
    {
        foreach (var c in _dnsCards) c.Selected = false;
        if (card != null) card.Selected = true;
        _selectedDns = card;
    }

    private void DnsTextChanged(object sender, EventArgs e)
    {
        if (_suppressDnsEvent) return;
        SyncDnsSelectionWithText();
    }

    private void SyncDnsSelectionWithText()
    {
        string p = txtDns1.Text.Trim();
        string s = txtDns2.Text.Trim();
        var match = _dnsCards.FirstOrDefault(c =>
            c.Entry.Primary == p && (c.Entry.Secondary ?? "") == s);
        SelectDns(match);
    }

    private async void btnDnsRefresh_Click(object sender, EventArgs e)
        => await RefreshDnsListAsync(true);

    private async Task RefreshDnsListAsync(bool userInitiated)
    {
        btnDnsRefresh.Enabled = false;
        btnDnsRefresh.Busy = true;
        progressDns.Running = true;
        SetStatusKey("downloading", false);
        try
        {
            var online = await DnsListService.DownloadAndSaveAsync();
            BuildDnsCards(DnsListService.LoadAll());
            SetStatusKey("listUpdated", false, online.Count);
        }
        catch (Exception ex)
        {
            SetStatusF(() => L.T("listFailed") + ex.Message + ")", true);
        }
        finally
        {
            btnDnsRefresh.Busy = false;
            progressDns.Running = false;
            btnDnsRefresh.Enabled = true;
        }
    }

    private static bool IsValidIPv4(string s, out string normalized)
    {
        normalized = null;
        s = s?.Trim();
        if (string.IsNullOrEmpty(s)) return false;
        if (s.Split('.').Length != 4) return false;
        if (!IPAddress.TryParse(s, out var ip)) return false;
        if (ip.AddressFamily != AddressFamily.InterNetwork) return false;
        normalized = ip.ToString();
        return true;
    }

    private string NameForDns(string primary)
    {
        var card = _dnsCards.FirstOrDefault(c => string.Equals(c.Entry.Primary, primary, StringComparison.OrdinalIgnoreCase));
        return card?.Entry.Name ?? primary;
    }

    private void PulseCard(string primary)
    {
        var card = _dnsCards.FirstOrDefault(c => string.Equals(c.Entry.Primary, primary, StringComparison.OrdinalIgnoreCase));
        if (card == null || !card.Visible) return;
        try { flowDns.ScrollControlIntoView(card); } catch { }
        card.Pulse();
    }

    private (bool ok, Func<string> message) ApplyServers(AdapterInfo adapter, string[] servers)
    {
        DnsBackup.Save(adapter, servers);
        bool wasDown = !adapter.IsUp;
        var previous = DnsBackup.CurrentServers(adapter);
        bool verify = AppSettings.AutoRollback && servers != null && servers.Length > 0 && adapter.IsConnected
                      && !previous.SequenceEqual(servers);
        string adapterId = adapter.Id;
        _suppressWatchUntil = DateTime.UtcNow.AddSeconds(20);

        Cursor = Cursors.WaitCursor;
        var (ok, msg) = NetworkHelper.SetDns(adapter, servers);
        Cursor = Cursors.Default;
        LoadAdapters();
        if (ok && wasDown)
        {
            var inner = msg;
            msg = () => inner() + L.T("adapterDisabledNote");
        }
        if (ok)
        {
            AppSettings.LastDns = servers != null && servers.Length > 0 ? servers : null;
            AppSettings.LastAdapterId = adapterId;
        }
        if (ok && servers != null && servers.Length > 0)
        {
            SoundHelper.PlayApply();
            PulseCard(servers[0]);
            StatsStore.RecordApply(servers[0], NameForDns(servers[0]));
        }
        if (ok && AppSettings.SmartDns && !_smartApplying) _ = LearnSmartAsync(adapter, servers);
        if (ok && verify) _ = VerifyAfterApplyAsync(adapterId, servers, previous);
        return (ok, msg);
    }

    private void btnApply_Click(object sender, EventArgs e)
    {
        var adapter = SelectedAdapter();
        if (adapter == null)
        {
            SetStatusKey("pickAdapter", true);
            return;
        }

        if (!IsValidIPv4(txtDns1.Text, out string d1))
        {
            SetStatusKey("dns1Invalid", true);
            txtDns1.Focus();
            return;
        }

        var list = new List<string> { d1 };
        if (!string.IsNullOrWhiteSpace(txtDns2.Text))
        {
            if (!IsValidIPv4(txtDns2.Text, out string d2))
            {
                SetStatusKey("dns2Invalid", true);
                txtDns2.Focus();
                return;
            }
            list.Add(d2);
        }

        var (ok, msg) = ApplyServers(adapter, list.ToArray());
        SetStatusF(msg, !ok);
    }

    private void btnReset_Click(object sender, EventArgs e)
    {
        var adapter = SelectedAdapter();
        if (adapter == null)
        {
            SetStatusKey("pickAdapter", true);
            return;
        }

        var (ok, msg) = ApplyServers(adapter, null);
        SetStatusF(ok ? () => L.T("resetDone") : msg, !ok);
    }

    private void btnRestore_Click(object sender, EventArgs e)
    {
        var adapter = SelectedAdapter();
        if (adapter == null)
        {
            SetStatusKey("pickAdapter", true);
            return;
        }

        var entry = DnsBackup.Get(adapter.Id);
        if (entry == null)
        {
            SetStatusKey("noBackup", true);
            return;
        }

        var servers = entry.Servers.Count > 0 ? entry.Servers.ToArray() : null;
        var (ok, msg) = ApplyServers(adapter, servers);
        if (!ok)
        {
            SetStatusF(msg, true);
            return;
        }

        _suppressDnsEvent = true;
        txtDns1.Text = servers != null && servers.Length > 0 ? servers[0] : "";
        txtDns2.Text = servers != null && servers.Length > 1 ? servers[1] : "";
        _suppressDnsEvent = false;
        SyncDnsSelectionWithText();
        SetStatusKey("restored", false);
    }

    private MiniForm _mini;
    private AlertForm _alert;
    private System.Windows.Forms.Timer _watchTimer;
    private bool _watchBusy;
    private DateTime _suppressWatchUntil = DateTime.MinValue;
    private sealed class KnownDns { public string Key; public bool Static; public string[] Servers; }
    private readonly Dictionary<string, KnownDns> _known = new();

    private string GetTestServer()
    {
        string typed = txtDns1.Text.Trim();
        if (DnsListService.IsIPv4(typed)) return typed;
        var fromAdapter = SelectedAdapter()?.DnsServers?.FirstOrDefault(DnsListService.IsIPv4);
        return fromAdapter ?? "8.8.8.8";
    }

    private void btnCompare_Click(object sender, EventArgs e)
    {
        using var f = new CompareForm(_dnsCards.Select(c => c.Entry).ToList(), entry => TrayApply(entry));
        f.ShowDialog(this);
    }

    private void btnStats_Click(object sender, EventArgs e)
    {
        using var f = new StatsForm();
        f.ShowDialog(this);
    }

    private void btnSettings_Click(object sender, EventArgs e)
    {
        using var f = new SettingsForm(GetTestServer());
        f.SettingsImported += OnSettingsImported;
        f.ShowDialog(this);
    }

    private void OnSettingsImported()
    {
        DnsProbe.CustomDomain = AppSettings.TestDomain;
        ConfigureAutoTimer();
        ConfigureWatcher();
        UpdateMini();
        btnView.Glyph = AppSettings.CompactCards ? Icons.Grid : Icons.List;
        if (_loaded)
        {
            BuildDnsCards(DnsListService.LoadAll());
            foreach (var c in _dnsCards) c.Compact = AppSettings.CompactCards;
        }
    }

    public void UpdateMini()
    {
        if (AppSettings.MiniMode)
        {
            if (_mini != null && !_mini.IsDisposed) return;
            _mini = new MiniForm(this);
            _mini.FormClosed += (s, e) =>
            {
                _mini = null;
                if (!_exit && AppSettings.MiniMode) AppSettings.MiniMode = false;
            };
            _mini.Show();
        }
        else if (_mini != null && !_mini.IsDisposed)
        {
            _mini.Close();
        }
    }

    private System.Windows.Forms.Timer _watchDebounce;
    private bool _watchPending;
    private bool _netHooked;

    private void OnNetEvent(object sender, EventArgs e)
    {
        try
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke(new Action(() =>
            {
                if (_watchDebounce == null) return;
                _watchDebounce.Stop();
                _watchDebounce.Start();
            }));
        }
        catch { }
    }

    private void HookNet(bool on)
    {
        if (on == _netHooked) return;
        _netHooked = on;
        if (on)
        {
            System.Net.NetworkInformation.NetworkChange.NetworkAddressChanged += OnNetEvent;
            System.Net.NetworkInformation.NetworkChange.NetworkAvailabilityChanged += OnNetEvent;
        }
        else
        {
            System.Net.NetworkInformation.NetworkChange.NetworkAddressChanged -= OnNetEvent;
            System.Net.NetworkInformation.NetworkChange.NetworkAvailabilityChanged -= OnNetEvent;
        }
    }

    public void ConfigureWatcher()
    {
        _watchTimer?.Stop();
        _watchDebounce?.Stop();
        _known.Clear();
        bool watch = AppSettings.WatchDnsChanges;
        bool smart = AppSettings.SmartDns;
        if (!watch && !smart)
        {
            HookNet(false);
            return;
        }
        if (_watchTimer == null)
        {
            _watchTimer = new System.Windows.Forms.Timer { Interval = 8000 };
            _watchTimer.Tick += async (s, e) => await WatchTickAsync();
        }
        if (_watchDebounce == null)
        {
            _watchDebounce = new System.Windows.Forms.Timer { Interval = 500 };
            _watchDebounce.Tick += async (s, e) =>
            {
                _watchDebounce.Stop();
                if (AppSettings.WatchDnsChanges) await WatchTickAsync();
                if (AppSettings.SmartDns) await SmartDnsTickAsync();
            };
        }
        if (watch) _watchTimer.Start();
        HookNet(true);
        if (watch) _ = WatchTickAsync();
        if (smart)
        {
            _smartLastKey = null;
            _ = SmartDnsTickAsync();
        }
    }

    private bool _smartBusy;
    private bool _smartApplying;
    private string _smartLastKey;

    private async Task LearnSmartAsync(AdapterInfo adapter, string[] servers)
    {
        try
        {
            string key = await Task.Run(() => NetKey.Get(adapter));
            if (string.IsNullOrEmpty(key)) return;
            AppSettings.SmartSet(key, servers != null && servers.Length > 0 ? servers : null);
        }
        catch { }
    }

    private async Task SmartDnsTickAsync()
    {
        if (_smartBusy || IsDisposed) return;
        _smartBusy = true;
        try
        {
            var adapters = await Task.Run(() => NetworkHelper.GetPhysicalAdapters());
            var a = adapters.FirstOrDefault(x => x.IsConnected);
            if (a == null)
            {
                _smartLastKey = null;
                return;
            }
            string key = await Task.Run(() => NetKey.Get(a));
            if (string.IsNullOrEmpty(key) || key == _smartLastKey) return;
            _smartLastKey = key;

            var map = AppSettings.SmartGet(key);
            if (map == null) return;
            var cur = (a.DnsServers ?? new List<string>()).ToArray();
            if (a.IsStaticDns && cur.SequenceEqual(map)) return;

            _smartApplying = true;
            (bool ok, Func<string> msg) r;
            try { r = ApplyServers(a, map); }
            finally { _smartApplying = false; }

            string net = NetKey.Pretty(key);
            Func<string> build = r.ok ? () => L.F("smartApplied", net, map[0]) : r.msg;
            SetStatusF(build, !r.ok);
            _tray?.Notify("DNSphere", build(), null);
        }
        catch { }
        finally { _smartBusy = false; }
    }

    private async Task WatchTickAsync()
    {
        if (IsDisposed) return;
        if (_watchBusy)
        {
            _watchPending = true;
            return;
        }
        _watchBusy = true;
        try
        {
            var adapters = await Task.Run(() => NetworkHelper.GetPhysicalAdapters());
            bool suppress = DateTime.UtcNow < _suppressWatchUntil;
            foreach (var a in adapters.Where(x => x.IsConnected))
            {
                var servers = (a.DnsServers ?? new List<string>()).ToArray();
                string key = string.Join(",", servers);
                if (_known.TryGetValue(a.Id, out var old) && old.Key != key && !suppress && (a.IsStaticDns || old.Static))
                {
                    string id = a.Id, name = a.Name;
                    var prev = old;
                    string was = prev.Static ? prev.Key : L.T("dnsAutoWord");
                    string now = a.IsStaticDns ? key : L.T("dnsAutoWord");
                    StatsStore.RecordExternal();
                    ShowAlert(name, was, now, () => RevertExternal(id, prev));
                }
                _known[a.Id] = new KnownDns { Key = key, Static = a.IsStaticDns, Servers = servers };
            }
        }
        catch { }
        finally
        {
            _watchBusy = false;
            if (_watchPending && !IsDisposed)
            {
                _watchPending = false;
                _ = WatchTickAsync();
            }
        }
    }

    private void ShowAlert(string name, string was, string now, Action revert)
    {
        _alert?.Close();
        var f = new AlertForm(name, was, now, revert);
        f.FormClosed += (s, e) => { if (_alert == f) _alert = null; };
        _alert = f;
        f.AvoidOverlap(_mini);
        f.Show();
    }

    private void ShowNotice(string message, bool isError)
    {
        _alert?.Close();
        var f = new AlertForm(message, isError);
        f.FormClosed += (s, e) => { if (_alert == f) _alert = null; };
        _alert = f;
        f.AvoidOverlap(_mini);
        f.Show();
    }

    private async void RevertExternal(string id, KnownDns prev)
    {
        try
        {
            var adapter = await Task.Run(() => NetworkHelper.GetPhysicalAdapters().FirstOrDefault(a => a.Id == id));
            if (adapter == null) return;
            _suppressWatchUntil = DateTime.UtcNow.AddSeconds(20);
            var target = prev.Static ? prev.Servers : null;
            var (ok, _) = await Task.Run(() => NetworkHelper.SetDns(adapter, target));
            if (IsDisposed) return;
            LoadAdapters();
            ShowNotice(ok ? L.F("dnsRestoredExt", adapter.Name) : L.T("rollbackFail"), !ok);
        }
        catch { }
    }

    public DnsEntry AutoBest { get; private set; }
    public long AutoBestMs { get; private set; }

    private System.Windows.Forms.Timer _autoTimer;
    private bool _autoBusy;
    private bool _tipBusy;

    private void DnsCard_History(DnsCard card)
    {
        using var f = new HistoryForm(card.Entry);
        f.ShowDialog(this);
    }

    private async Task VerifyAfterApplyAsync(string adapterId, string[] servers, List<string> previous)
    {
        try
        {
            await Task.Delay(1200);
            bool alive = false;
            foreach (var sv in servers)
            {
                if (await DnsProbe.AverageAsync(sv, 2, 1500) >= 0) { alive = true; break; }
            }
            if (alive || IsDisposed) return;

            var target = previous.Count > 0 ? previous.ToArray() : null;
            var fresh = await Task.Run(() => NetworkHelper.GetPhysicalAdapters().FirstOrDefault(a => a.Id == adapterId));
            if (fresh == null) return;
            _suppressWatchUntil = DateTime.UtcNow.AddSeconds(20);
            var (ok, _) = await Task.Run(() => NetworkHelper.SetDns(fresh, target));
            if (IsDisposed) return;
            LoadAdapters();
            if (ok) FillDnsFromSelected();
            if (ok) StatsStore.RecordRollback();
            string key = ok ? "rolledBack" : "rollbackFail";
            SetStatusKey(key, true);
            ShowNotice(L.T(key), !ok);
        }
        catch { }
    }

    public void SetAutoTest(int minutes)
    {
        AppSettings.AutoTestMinutes = minutes;
        ConfigureAutoTimer();
    }

    private void ConfigureAutoTimer()
    {
        _autoTimer?.Stop();
        int h = AppSettings.AutoTestMinutes;
        if (h <= 0) return;
        if (_autoTimer == null)
        {
            _autoTimer = new System.Windows.Forms.Timer();
            _autoTimer.Tick += async (s, e) => await RunAutoTestAsync(false);
        }
        _autoTimer.Interval = (int)Math.Min(int.MaxValue, h * 60_000L);
        _autoTimer.Start();
    }

    public async Task RunAutoTestAsync(bool manual)
    {
        if (_autoBusy) return;
        _autoBusy = true;
        try
        {
            var list = DnsListService.LoadAll();
            if (list.Count == 0) return;

            var results = new long[list.Count];
            using var gate = new SemaphoreSlim(AppSettings.TestParallel);
            await Task.WhenAll(list.Select(async (entry, i) =>
            {
                await gate.WaitAsync();
                try
                {
                    results[i] = await DnsProbe.AverageAsync(entry.Primary, AppSettings.TestCount, AppSettings.TestTimeout);
                    PingHistory.Add(entry.Primary, results[i]);
                    StatsStore.RecordPing(entry.Primary, entry.Name, results[i]);
                }
                finally { gate.Release(); }
            }));
            PingHistory.Save();

            int bi = -1;
            for (int i = 0; i < results.Length; i++)
                if (results[i] >= 0 && (bi < 0 || results[i] < results[bi])) bi = i;
            int okCount = results.Count(r => r >= 0);

            var adapters = await Task.Run(() => NetworkHelper.GetPhysicalAdapters());
            var cur = PickTrayAdapter(adapters);
            string curDns = cur?.DnsServers?.FirstOrDefault();
            long curMs = curDns != null ? await DnsProbe.AverageAsync(curDns, AppSettings.TestCount, AppSettings.TestTimeout) : -1;

            if (bi >= 0 && curDns != list[bi].Primary && (curMs < 0 || results[bi] + AppSettings.AutoMinGain < curMs))
            {
                AutoBest = list[bi];
                AutoBestMs = results[bi];
                string curText = curMs >= 0 ? curMs + " ms" : L.T("autoCurrentNone");
                var bestEntry = AutoBest;
                if (AppSettings.AutoApplyBest && cur != null && cur.IsConnected)
                {
                    var servers = new List<string> { bestEntry.Primary };
                    if (!string.IsNullOrWhiteSpace(bestEntry.Secondary)) servers.Add(bestEntry.Secondary);
                    string adapterName = cur.Name;
                    var (ok, msg) = ApplyServers(cur, servers.ToArray());
                    Func<string> done = ok ? () => L.F("autoBestApplied", bestEntry.Name, adapterName) : msg;
                    SetStatusF(done, !ok);
                    _tray?.Notify("DNSphere", done(), null);
                    if (ok) AutoBest = null;
                    return;
                }
                _tray?.NotifyAction("DNSphere", L.F("autoFound", bestEntry.Name, AutoBestMs, curText), () => TrayApply(bestEntry));
            }
            else
            {
                AutoBest = null;
                if (manual) _tray?.Notify("DNSphere", L.F("testDone", okCount, list.Count), null);
            }
        }
        catch { }
        finally { _autoBusy = false; }
    }

    private AdapterInfo PickTrayAdapter(List<AdapterInfo> adapters)
    {
        if (adapters == null || adapters.Count == 0) return null;
        string sel = _selected?.Adapter.Id;
        return adapters.FirstOrDefault(a => a.Id == sel)
            ?? adapters.FirstOrDefault(a => a.IsConnected)
            ?? adapters[0];
    }

    public async void RefreshTrayInfo()
    {
        try
        {
            var adapters = await Task.Run(() => NetworkHelper.GetPhysicalAdapters());
            if (!IsDisposed) ApplyTrayInfo(adapters);
        }
        catch { }
    }

    private void ApplyTrayInfo(List<AdapterInfo> adapters)
    {
        if (_tray == null) return;
        var state = adapters.Any(a => a.IsConnected) ? TrayIcon.TrayState.Ok
                  : adapters.Any(a => a.IsUp) ? TrayIcon.TrayState.Warn
                  : TrayIcon.TrayState.Off;
        _tray.SetState(state);

        var cur = PickTrayAdapter(adapters);
        string dns = cur?.DnsServers?.FirstOrDefault();
        long last = dns != null ? PingHistory.Last(dns) : -1;
        string label = dns ?? L.T("trayNoDns");
        _tray.SetTip(last >= 0 ? $"DNSphere — {label} ({last} ms)" : $"DNSphere — {label}");

        if (dns != null && !_tipBusy) _ = ProbeTipAsync(dns);
    }

    private async Task ProbeTipAsync(string dns)
    {
        _tipBusy = true;
        try
        {
            long ms = await DnsProbe.AverageAsync(dns, 1, 1200);
            if (IsDisposed) return;
            _tray?.SetTip(ms >= 0 ? $"DNSphere — {dns} ({ms} ms)" : $"DNSphere — {dns}");
        }
        catch { }
        finally { _tipBusy = false; }
    }

    private void btnProfiles_Click(object sender, EventArgs e)
    {
        var menu = new ContextMenuStrip
        {
            Font = UiFont.Get(10F),
            RightToLeft = L.Rtl ? RightToLeft.Yes : RightToLeft.No,
            ShowImageMargin = true
        };
        var imgs = new List<Image>();
        Image Ic(string glyph)
        {
            var bmp = Icons.Render(glyph, 18, ThemeManager.Current.A1);
            imgs.Add(bmp);
            return bmp;
        }
        menu.Closed += (s, a) => BeginInvoke(new Action(() =>
        {
            menu.Dispose();
            foreach (var im in imgs) im.Dispose();
        }));

        var list = ProfileStore.Load();
        if (list.Count == 0) menu.Items.Add(new ToolStripMenuItem(L.T("profileNone")) { Enabled = false, Image = Ic(Icons.Info) });
        foreach (var pr in list)
        {
            var cp = pr;
            var it = new ToolStripMenuItem(pr.Name + "  (" + pr.Dns1 + ")") { Image = Ic(Icons.Person) };
            it.Click += (s, a) =>
            {
                _suppressDnsEvent = true;
                txtDns1.Text = cp.Dns1 ?? "";
                txtDns2.Text = cp.Dns2 ?? "";
                _suppressDnsEvent = false;
                SyncDnsSelectionWithText();
                btnApply_Click(this, EventArgs.Empty);
            };
            menu.Items.Add(it);
        }

        menu.Items.Add(new ToolStripSeparator());
        var save = new ToolStripMenuItem(L.T("profileSave")) { Image = Ic("\uE74E") };
        save.Click += (s, a) => SaveProfile();
        menu.Items.Add(save);

        if (list.Count > 0)
        {
            var del = new ToolStripMenuItem(L.T("profileDelete")) { Image = Ic(Icons.Delete) };
            foreach (var pr in list)
            {
                string name = pr.Name;
                var di = new ToolStripMenuItem(name) { Image = Ic(Icons.Delete) };
                di.Click += (s, a) =>
                {
                    ProfileStore.Delete(name);
                    SetStatusKey("profileDeleted", false, name);
                };
                del.DropDownItems.Add(di);
            }
            menu.Items.Add(del);
        }

        UiFont.ApplyMenu(menu);
        menu.Show(btnProfiles, new Point(0, 0), ToolStripDropDownDirection.AboveRight);
    }

    private void SaveProfile()
    {
        if (!IsValidIPv4(txtDns1.Text, out string d1))
        {
            SetStatusKey("dns1Invalid", true);
            txtDns1.Focus();
            return;
        }
        string d2 = "";
        if (!string.IsNullOrWhiteSpace(txtDns2.Text))
        {
            if (!IsValidIPv4(txtDns2.Text, out d2))
            {
                SetStatusKey("dns2Invalid", true);
                txtDns2.Focus();
                return;
            }
        }

        string name = PromptForm.Ask(this, L.T("profiles"), L.T("profileName"));
        if (string.IsNullOrWhiteSpace(name)) return;
        ProfileStore.Save(name, d1, d2);
        SetStatusKey("profileSaved", false, name);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Control | Keys.F:
                txtSearch.FocusInput();
                return true;
            case Keys.F5:
                btnRefresh_Click(this, EventArgs.Empty);
                return true;
            case Keys.Control | Keys.Return:
                btnApply_Click(this, EventArgs.Empty);
                return true;
            case Keys.Control | Keys.T:
                if (btnPingAll.Enabled) btnPingAll_Click(this, EventArgs.Empty);
                return true;
            case Keys.Control | Keys.B:
                if (btnBest.Enabled) btnBest_Click(this, EventArgs.Empty);
                return true;
            case Keys.Control | Keys.L:
                L.Toggle();
                return true;
            case Keys.Escape:
                if (!string.IsNullOrEmpty(txtSearch.Text))
                {
                    txtSearch.Text = "";
                    return true;
                }
                break;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    public void TrayApply(DnsEntry entry)
    {
        InitData();
        var adapter = SelectedAdapter();
        if (adapter == null)
        {
            _tray?.Notify("DNSphere", L.T("pickAdapter"), null);
            return;
        }

        var list = new List<string> { entry.Primary };
        if (!string.IsNullOrWhiteSpace(entry.Secondary)) list.Add(entry.Secondary);

        string adapterName = adapter.Name;
        AutoBest = null;
        var (ok, msg) = ApplyServers(adapter, list.ToArray());
        string entryName = entry.Name;
        Func<string> build = ok ? () => L.F("trayApplied", entryName, adapterName) : msg;
        SetStatusF(build, !ok);
        _tray?.Notify("DNSphere", build(), null);
    }

    public void TrayReset()
    {
        InitData();
        var adapter = SelectedAdapter();
        if (adapter == null)
        {
            _tray?.Notify("DNSphere", L.T("pickAdapter"), null);
            return;
        }

        var (ok, msg) = ApplyServers(adapter, null);
        Func<string> build = ok ? () => L.T("resetDone") : msg;
        SetStatusF(build, !ok);
        _tray?.Notify("DNSphere", build(), null);
    }

    public async void TrayFlush()
    {
        var (ok, msg) = await Task.Run(NetworkHelper.FlushDnsCache);
        if (ok) SoundHelper.PlayFlush();
        SetStatusF(msg, !ok);
        _tray?.Notify("DNSphere", msg(), null);
    }

    private void btnDefault_Click(object sender, EventArgs e)
    {
        txtDns1.Text = DefaultDns1;
        txtDns2.Text = DefaultDns2;
    }

    private void btnRefresh_Click(object sender, EventArgs e) => LoadAdapters();

    private async void btnFlush_Click(object sender, EventArgs e)
    {
        btnFlush.Enabled = false;
        SetStatusKey("flushing", false);
        try
        {
            var (ok, msg) = await Task.Run(NetworkHelper.FlushDnsCache);
            if (ok) SoundHelper.PlayFlush();
            SetStatusF(msg, !ok);
        }
        finally { btnFlush.Enabled = true; }
    }

    private void btnManage_Click(object sender, EventArgs e)
    {
        using var f = new DnsManagerForm();
        f.ShowDialog(this);
        if (!f.Changed) return;

        BuildDnsCards(DnsListService.LoadAll());
        SetStatusKey("customSaved", false);
    }

    private void btnAbout_Click(object sender, EventArgs e)
    {
        using var f = new AboutForm();
        f.ShowDialog(this);
    }

    private static readonly Regex LatinRun = new(
        @"[A-Za-z0-9](?:[A-Za-z0-9_.:/\\']*[A-Za-z0-9_/\\'])?(?:[ ]+(?:[-–][ ]+)?[A-Za-z0-9](?:[A-Za-z0-9_.:/\\']*[A-Za-z0-9_/\\'])?)*",
        RegexOptions.Compiled);

    internal static string FixBidi(string s) =>
        string.IsNullOrEmpty(s) ? s : LatinRun.Replace(s, m => "\u202A" + m.Value + "\u202C");

    private Func<string> _statusBuilder;

    private void SetStatusF(Func<string> build, bool error)
    {
        SetStatus(build(), error);
        _statusBuilder = build;
    }

    private void SetStatusKey(string key, bool error, params object[] args) =>
        SetStatusF(() => L.F(key, args), error);

    private void SetStatus(string text, bool error)
    {
        _statusBuilder = null;
        bool empty = string.IsNullOrWhiteSpace(text);
        _statusRaw = text;
        _statusError = error;
        var color = error ? ThemeManager.Current.ErrText : ThemeManager.Current.OkText;

        lblStatus.Text = L.Rtl ? FixBidi(text) : text;
        lblStatus.ForeColor = color;
        lblStatusIcon.ForeColor = color;
        lblStatusIcon.Text = empty ? "" : (error ? Icons.Warning : Icons.Check);

        statusRenderer.Kind = empty ? StatusKind.Neutral : (error ? StatusKind.Error : StatusKind.Ok);
        statusStrip.Invalidate();
    }

    private void MainForm_Shown(object sender, EventArgs e)
    {
        this.TopMost = true;
        this.Activate();
        this.TopMost = false;
        this.Focus();
    }
}
