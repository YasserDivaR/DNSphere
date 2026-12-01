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
    private readonly ToolTip _tip = new();

    [DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr hWnd);

    public MainForm() : this(false) { }

    public MainForm(bool startHidden)
    {
        _startHidden = startHidden;
        InitializeComponent();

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

        Load += (s, e) => InitData();

        if (AppSettings.CheckUpdates) _ = CheckUpdatesDelayedAsync();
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
        statusStrip.Invalidate();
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

        foreach (var entry in list)
        {
            var card = new DnsCard(entry);
            card.Click += DnsCard_Click;
            flowDns.Controls.Add(card);
            _dnsCards.Add(card);
        }

        ResizeDnsCards();
        flowDns.ResumeLayout(true);

        SyncDnsSelectionWithText();
        if (!string.IsNullOrWhiteSpace(txtSearch.Text)) ApplyFilter();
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
        long ms = await DnsProbe.AverageAsync(card.Entry.Primary);
        if (ver != _pingVersion || card.IsDisposed) return;
        card.SetPing(ms);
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
        SetStatusKey("testing", false);

        try
        {
            using var gate = new SemaphoreSlim(8);
            await Task.WhenAll(cards.Select(async c =>
            {
                await gate.WaitAsync();
                try
                {
                    c.SetPingMeasuring();
                    long ms = await DnsProbe.AverageAsync(c.Entry.Primary, 2, 1500);
                    if (ver == _pingVersion && !c.IsDisposed) c.SetPing(ms);
                }
                finally { gate.Release(); }
            }));

            if (ver != _pingVersion) return null;

            SortByPing();
            int ok = cards.Count(c => c.PingMs >= 0);
            if (ok == 0) SetStatusKey("noneResponded", true);
            else SetStatusKey("testDone", false, ok, cards.Count);
            return cards.Where(c => c.PingMs >= 0).OrderBy(c => c.PingMs).FirstOrDefault();
        }
        finally
        {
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

        if (q.Length > 0) SetStatusKey("searchCount", shown == 0, shown);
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

    private (bool ok, Func<string> message) ApplyServers(AdapterInfo adapter, string[] servers)
    {
        DnsBackup.Save(adapter, servers);
        bool wasDown = !adapter.IsUp;

        Cursor = Cursors.WaitCursor;
        var (ok, msg) = NetworkHelper.SetDns(adapter, servers);
        Cursor = Cursors.Default;
        LoadAdapters();
        if (ok && wasDown)
        {
            var inner = msg;
            msg = () => inner() + L.T("adapterDisabledNote");
        }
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
}
