using System.Text.RegularExpressions;

namespace DNSphere;

public partial class SettingsForm : ReaLTaiizor.Forms.MaterialForm
{
    private static readonly Regex DomainRx = new(
        @"^(?=.{1,253}$)([a-z0-9]([a-z0-9-]{0,61}[a-z0-9])?\.)+[a-z]{2,63}$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private readonly string _server;
    private Action _pinLabels;
    private Func<string> _resultBuilder;
    private bool _resultError;
    private long _pingMs = -2;
    private bool _testing;

    public event Action SettingsImported;

    public SettingsForm(string testServer)
    {
        _server = testServer;
        InitializeComponent();

        ReaLTaiizor.Manager.MaterialSkinManager.Instance.AddFormToManage(this);
        ThemeManager.ApplyMaterial();
        UiFont.TryApplyToMaterialSkin(ReaLTaiizor.Manager.MaterialSkinManager.Instance);

        Text = " ";
        MinimumSize = MaximumSize = Size;
        MaximizeBox = false;
        Icon = Icons.AppIcon(Color.FromArgb(37, 99, 235));

        Func<Color> fill = () => cardDomain.FillColor;
        var pins = new List<Action>
        {
            ThemeGuard.Pin(lblDomTitle, fill, () => ThemeManager.Current.LabelColor(ThemeRole.Dns)),
            ThemeGuard.Pin(lblDomHint, fill, () => ThemeManager.Current.TextSub),
            ThemeGuard.Pin(lblDomResult, () => pnlDomResult.FillColor, () => _resultError ? ThemeManager.Current.ErrText : ThemeManager.Current.OkText),
            ThemeGuard.Pin(lblDomPing, () => pnlDomResult.FillColor, () => { var t = ThemeManager.Current; return _pingMs < 0 ? t.ErrText : _pingMs < 80 ? t.PingGood : _pingMs < 200 ? t.PingMid : t.PingBad; }),
            ThemeGuard.Pin(lblSound, () => cardSound.FillColor, () => ThemeManager.Current.Text),
            ThemeGuard.Pin(lblBackupTitle, () => cardBackup.FillColor, () => ThemeManager.Current.LabelColor(ThemeRole.Secondary)),
            ThemeGuard.Pin(lblBackupHint, () => cardBackup.FillColor, () => ThemeManager.Current.TextSub),
            ThemeGuard.Pin(lblFeatTitle, () => cardFeatures.FillColor, () => ThemeManager.Current.LabelColor(ThemeRole.Primary)),
            ThemeGuard.Pin(lblMini, () => cardFeatures.FillColor, () => ThemeManager.Current.Text),
            ThemeGuard.Pin(lblMiniDesc, () => cardFeatures.FillColor, () => ThemeManager.Current.TextSub),
            ThemeGuard.Pin(lblWatch, () => cardFeatures.FillColor, () => ThemeManager.Current.Text),
            ThemeGuard.Pin(lblWatchDesc, () => cardFeatures.FillColor, () => ThemeManager.Current.TextSub),
            ThemeGuard.Pin(lblAuto, () => cardFeatures.FillColor, () => ThemeManager.Current.Text),
            ThemeGuard.Pin(lblAutoDesc, () => cardFeatures.FillColor, () => ThemeManager.Current.TextSub),
            ThemeGuard.Pin(lblGenTitle, () => cardGeneral.FillColor, () => ThemeManager.Current.LabelColor(ThemeRole.Actions)),
            ThemeGuard.Pin(lblStartup, () => cardGeneral.FillColor, () => ThemeManager.Current.Text),
            ThemeGuard.Pin(lblUpdate, () => cardGeneral.FillColor, () => ThemeManager.Current.Text),
            ThemeGuard.Pin(lblRollback, () => cardGeneral.FillColor, () => ThemeManager.Current.Text),
            ThemeGuard.Pin(lblAutoTest, () => cardGeneral.FillColor, () => ThemeManager.Current.Text),
            ThemeGuard.Pin(lblApplyBest, () => cardGeneral.FillColor, () => ThemeManager.Current.Text),
            ThemeGuard.Pin(lblSmartTitle, () => cardSmart.FillColor, () => ThemeManager.Current.LabelColor(ThemeRole.Dns)),
            ThemeGuard.Pin(lblSmart, () => cardSmart.FillColor, () => ThemeManager.Current.Text),
            ThemeGuard.Pin(lblSmartDesc, () => cardSmart.FillColor, () => ThemeManager.Current.TextSub),
            ThemeGuard.Pin(lblAlertsTitle, () => cardAlerts.FillColor, () => ThemeManager.Current.LabelColor(ThemeRole.Secondary)),
            ThemeGuard.Pin(lblNotify, () => cardAlerts.FillColor, () => ThemeManager.Current.Text),
            ThemeGuard.Pin(lblGain, () => cardAlerts.FillColor, () => ThemeManager.Current.Text),
            ThemeGuard.Pin(lblAdvTitle, () => cardAdv.FillColor, () => ThemeManager.Current.LabelColor(ThemeRole.Primary)),
            ThemeGuard.Pin(lblTestCount, () => cardAdv.FillColor, () => ThemeManager.Current.Text),
            ThemeGuard.Pin(lblTestTimeout, () => cardAdv.FillColor, () => ThemeManager.Current.Text),
            ThemeGuard.Pin(lblTestParallel, () => cardAdv.FillColor, () => ThemeManager.Current.Text),
            ThemeGuard.Pin(lblThemeTitle, () => cardTheme.FillColor, () => ThemeManager.Current.LabelColor(ThemeRole.Primary)),
        };
        _pinLabels = () => pins.ForEach(p => p());

        tglMini.SetCheckedSilent(AppSettings.MiniMode);
        tglWatch.SetCheckedSilent(AppSettings.WatchDnsChanges);
        tglSound.SetCheckedSilent(AppSettings.AlertSound);
        tglAuto.SetCheckedSilent(AppSettings.AutoApplyOnStart);
        LoadGeneral();

        ApplyLanguage();
        RefreshSoundButtons();
        RefreshDomainButtons();
        L.Changed += OnLanguageChanged;
        ThemeManager.Changed += OnThemeChanged;

        DoubleBuffered = true;
        SetStyle(ControlStyles.ResizeRedraw, true);

        KeyPreview = true;
        KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };

        UiFont.ApplyTo(this);
        UiFont.Guard(this);

        Shown += (s, e) =>
        {
            UiFont.TryApplyToMaterialSkin(ReaLTaiizor.Manager.MaterialSkinManager.Instance);
            UiFont.ApplyTo(this);
            _pinLabels();
            Invalidate(true);
        };
    }

    private void ApplyLanguage()
    {
        bool rtl = L.Rtl;
        var ra = rtl ? RightToLeft.Yes : RightToLeft.No;
        var al = ContentAlignment.MiddleLeft;

        foreach (var l in new[] { lblDomTitle, lblDomHint, lblDomResult, lblBackupTitle, lblBackupHint,
                                  lblFeatTitle, lblMini, lblMiniDesc, lblWatch, lblWatchDesc, lblSound, lblAuto, lblAutoDesc, lblThemeTitle,
                                  lblGenTitle, lblStartup, lblUpdate, lblRollback, lblAutoTest, lblApplyBest,
                                  lblSmartTitle, lblSmart, lblSmartDesc, lblAlertsTitle, lblNotify, lblGain,
                                  lblAdvTitle, lblTestCount, lblTestTimeout, lblTestParallel })
        {
            l.RightToLeft = ra;
            l.TextAlign = al;
        }

        lblDomTitle.Text = L.T("setDomTitle");
        lblDomHint.Text = L.T("setDomHint");
        btnDomAuto.Text = L.T("setDomAuto");
        txtDomain.Hint = L.T("setDomPlaceholder");
        btnDomApply.Text = L.T("setDomUse");
        btnDomTest.Text = L.T("setDomTest");
        lblBackupTitle.Text = L.T("setBackupTitle");
        lblBackupHint.Text = L.T("setBackupHint");
        btnExport.Text = L.T("setExport");
        btnImport.Text = L.T("setImport");
        lblFeatTitle.Text = L.T("setFeatTitle");
        lblMini.Text = L.T("setMini");
        lblMiniDesc.Text = L.T("setMiniDesc");
        lblWatch.Text = L.T("setWatch");
        lblWatchDesc.Text = L.T("setWatchDesc");
        lblSound.Text = L.T("setSoundSwitch");
        lblAuto.Text = L.T("setAutoStart");
        lblAutoDesc.Text = L.T("setAutoStartDesc");
        lblThemeTitle.Text = L.T("setThemeTitle");
        lblThemeTitle.TextAlign = ContentAlignment.MiddleLeft;
        int tw = TextRenderer.MeasureText(lblThemeTitle.Text, lblThemeTitle.Font).Width + 14;
        lblThemeTitle.Width = tw;
        themePicker.Width = ThemePicker.PreferredWidth;
        int cw = cardAlerts.Width;
        cardTheme.Width = cw;
        cardTheme.Left = cardAlerts.Left;
        themePicker.Left = 16;
        themePicker.Top = 4;
        lblThemeTitle.Left = cw - 16 - tw;
        lblThemeTitle.Top = 10;
        lblGenTitle.Text = L.T("setGenTitle");
        lblStartup.Text = L.T("trayStartup");
        lblUpdate.Text = L.T("trayAutoUpdate");
        lblRollback.Text = L.T("trayRollback");
        lblAutoTest.Text = L.T("trayAutoTest");
        lblApplyBest.Text = L.T("trayAutoApplyBest");
        foreach (var b in AutoTestButtons())
        {
            int m = int.Parse((string)b.Tag);
            b.Text = m == 0 ? L.T("trayAutoOff") : m < 60 ? L.F("setAtMin", m) : L.F("setAtHour", m / 60);
            Tips.Set(b, "tipAutoTest");
        }
        lblSmartTitle.Text = L.T("setSmartTitle");
        lblSmart.Text = L.T("setSmart");
        lblSmartDesc.Text = L.T("setSmartDesc");
        lblAlertsTitle.Text = L.T("setAlertsTitle");
        lblNotify.Text = L.T("setNotify");
        lblGain.Text = L.T("setGain");
        foreach (var b in GainButtons()) b.Text = L.F("setGainMs", (string)b.Tag);
        lblAdvTitle.Text = L.T("setAdvTitle");
        lblTestCount.Text = L.T("setTestCount");
        lblTestTimeout.Text = L.T("setTestTimeout");
        lblTestParallel.Text = L.T("setTestParallel");
        foreach (var b in TcButtons()) Tips.Set(b, "tipTestCount");
        foreach (var b in TtButtons()) Tips.Set(b, "tipTestTimeout");
        foreach (var b in TpButtons()) Tips.Set(b, "tipTestParallel");
        UpdateSmartButton();
        Tips.Set(tglSmart, "tipSmart");
        Tips.Set(btnSmartClear, "tipSmartClear");
        Tips.Set(tglNotify, "tipNotify");
        foreach (var b in GainButtons()) Tips.Set(b, "tipGain");
        Tips.Set(tglStartup, "tipStartup");
        Tips.Set(tglUpdate, "tipUpdate");
        Tips.Set(tglRollback, "tipRollback");
        Tips.Set(tglApplyBest, "tipApplyBest");
        foreach (var b in SoundButtons()) b.Text = L.T("snd_" + (string)b.Tag);
        btnClose.Text = L.T("close");
        Tips.Set(btnDomAuto, "tipDomAuto");
        foreach (var b in DomainPresets()) Tips.Set(b, "tipDomPreset");
        Tips.Set(btnDomApply, "tipDomApply");
        Tips.Set(btnDomTest, "tipDomTest");
        Tips.Set(btnExport, "tipExport");
        Tips.Set(btnImport, "tipImport");
        Tips.Set(tglMini, "tipMini");
        Tips.Set(tglWatch, "tipWatch");
        Tips.Set(tglSound, "tipSound");
        Tips.Set(tglAuto, "tipAutoStart");
        foreach (var b in SoundButtons()) Tips.Set(b, "tipSndPick");
        if (_resultBuilder != null) lblDomResult.Text = _resultBuilder();

        lblDomResult.Left = rtl ? 110 : 12;
        lblDomPing.Left = rtl ? 12 : 430;
        lblDomPing.TextAlign = rtl ? ContentAlignment.MiddleLeft : ContentAlignment.MiddleRight;
        int toggleX = rtl ? 16 : 520;
        int labelX = rtl ? 76 : 16;
        tglMini.Left = toggleX;
        tglWatch.Left = toggleX;
        tglSound.Left = toggleX;
        tglAuto.Left = toggleX;
        foreach (var t in new[] { tglStartup, tglUpdate, tglRollback, tglApplyBest, tglSmart, tglNotify }) t.Left = toggleX;
        lblSound.Left = labelX;
        foreach (var l in new[] { lblMini, lblMiniDesc, lblWatch, lblWatchDesc, lblAuto, lblAutoDesc, lblStartup, lblUpdate, lblRollback, lblApplyBest, lblSmart, lblSmartDesc, lblNotify }) l.Left = labelX;
    }

    private void SetPing(long ms)
    {
        _pingMs = ms;
        lblDomPing.Text = ms == -2 ? "" : ms < 0 ? "timeout" : ms + " ms";
        _pinLabels();
        lblDomPing.Invalidate();
    }

    private void SetResult(Func<string> builder, bool error)
    {
        _resultBuilder = builder;
        _resultError = error;
        lblDomResult.Text = builder();
        _pinLabels();
        lblDomResult.Invalidate();
    }

    private IconButton[] DomainPresets() => new[]
    {
        btnDomGoogle, btnDomCloudflare, btnDomWiki, btnDomChat, btnDomMs,
        btnDomPs, btnDomXbox, btnDomGithub, btnDomYoutube
    };

    private void RefreshDomainButtons()
    {
        string d = AppSettings.TestDomain;
        btnDomAuto.Primary = d.Length == 0;
        bool preset = btnDomAuto.Primary;
        foreach (var b in DomainPresets())
        {
            b.Primary = d.Equals((string)b.Tag, StringComparison.OrdinalIgnoreCase);
            preset |= b.Primary;
        }
        if (!preset && txtDomain.Text.Length == 0) txtDomain.Text = d;
    }

    private void SaveDomain(string domain)
    {
        AppSettings.TestDomain = domain;
        DnsProbe.CustomDomain = domain;
        RefreshDomainButtons();
        if (domain.Length == 0) SetResult(() => L.T("setDomAutoSaved"), false);
        else SetResult(() => L.F("setDomSaved", domain), false);
    }

    private void btnDomAuto_Click(object sender, EventArgs e)
    {
        txtDomain.Text = "";
        SaveDomain("");
    }

    private void btnDomPreset_Click(object sender, EventArgs e)
    {
        txtDomain.Text = "";
        SaveDomain(((string)((IconButton)sender).Tag).ToLowerInvariant());
    }

    private bool TryReadCustom(out string domain)
    {
        domain = txtDomain.Text.Trim().ToLowerInvariant();
        return DomainRx.IsMatch(domain);
    }

    private void btnDomApply_Click(object sender, EventArgs e)
    {
        if (!TryReadCustom(out string d))
        {
            SetResult(() => L.T("setDomInvalid"), true);
            return;
        }
        SaveDomain(d);
    }

    private async void btnDomTest_Click(object sender, EventArgs e)
    {
        if (_testing) return;

        string domain;
        if (txtDomain.Text.Trim().Length > 0)
        {
            if (!TryReadCustom(out domain))
            {
                SetResult(() => L.T("setDomInvalid"), true);
                return;
            }
        }
        else domain = AppSettings.TestDomain;

        string server = _server;
        Func<string> shown = () => domain.Length == 0 ? L.T("setDomAutoName") : domain;

        _testing = true;
        btnDomTest.Busy = true;
        btnDomTest.Enabled = false;
        SetPing(-2);
        SetResult(() => L.F("setDomTesting", shown(), server), false);
        try
        {
            long ms = await DnsProbe.AverageAsync(server, 3, 2000, domain.Length == 0 ? null : domain);
            if (IsDisposed) return;
            SetPing(ms);
            if (ms >= 0) SetResult(() => L.F("setDomResult", shown(), server), false);
            else SetResult(() => L.F("setDomFail", shown(), server), true);
        }
        finally
        {
            if (!IsDisposed)
            {
                btnDomTest.Busy = false;
                btnDomTest.Enabled = true;
            }
            _testing = false;
        }
    }

    private void btnExport_Click(object sender, EventArgs e)
    {
        using var dlg = new SaveFileDialog
        {
            Filter = "ZIP (*.zip)|*.zip",
            FileName = "DNSphere-backup-" + DateTime.Now.ToString("yyyyMMdd") + ".zip",
            Title = L.T("setExport")
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            BackupService.Export(dlg.FileName);
            SetResult(() => L.T("setExported"), false);
        }
        catch (Exception ex)
        {
            string m = ex.Message;
            SetResult(() => m, true);
        }
    }

    private void btnImport_Click(object sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog { Filter = "ZIP (*.zip)|*.zip", Title = L.T("setImport") };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        if (!ConfirmForm.Ask(this, L.T("setImportTitle"), L.T("setImportAsk"))) return;

        try
        {
            if (!BackupService.Import(dlg.FileName))
            {
                SetResult(() => L.T("setImportBad"), true);
                return;
            }
        }
        catch
        {
            SetResult(() => L.T("setImportBad"), true);
            return;
        }

        AppSettings.Load();
        PingHistory.Reload();
        DnsProbe.CustomDomain = AppSettings.TestDomain;
        var theme = ThemeManager.All.FirstOrDefault(t => t.Key == AppSettings.Theme);
        if (theme != null) ThemeManager.Set(theme);
        L.Set(AppSettings.Lang);

        tglMini.SetCheckedSilent(AppSettings.MiniMode);
        tglWatch.SetCheckedSilent(AppSettings.WatchDnsChanges);
        tglSound.SetCheckedSilent(AppSettings.AlertSound);
        tglAuto.SetCheckedSilent(AppSettings.AutoApplyOnStart);
        LoadGeneral();
        RefreshSoundButtons();
        txtDomain.Text = "";
        RefreshDomainButtons();
        SettingsImported?.Invoke();
        SetResult(() => L.T("setImported"), false);
    }

    private void tglMini_CheckedChanged(object sender, EventArgs e)
    {
        AppSettings.MiniMode = tglMini.Checked;
        (Owner as MainForm)?.UpdateMini();
    }

    private void tglWatch_CheckedChanged(object sender, EventArgs e)
    {
        AppSettings.WatchDnsChanges = tglWatch.Checked;
        (Owner as MainForm)?.ConfigureWatcher();
    }

    private IconButton[] AutoTestButtons() => new[] { btnAt0, btnAt1, btnAt2, btnAt3, btnAt4, btnAt5 };

    private void LoadGeneral()
    {
        tglStartup.SetCheckedSilent(StartupManager.IsEnabled());
        tglUpdate.SetCheckedSilent(AppSettings.CheckUpdates);
        tglRollback.SetCheckedSilent(AppSettings.AutoRollback);
        tglApplyBest.SetCheckedSilent(AppSettings.AutoApplyBest);
        tglSmart.SetCheckedSilent(AppSettings.SmartDns);
        tglNotify.SetCheckedSilent(AppSettings.TrayNotify);
        RefreshAutoTestButtons();
        RefreshGainButtons();
        RefreshAdvButtons();
        UpdateSmartButton();
    }

    private IconButton[] TcButtons() => new[] { btnTc0, btnTc1, btnTc2, btnTc3 };
    private IconButton[] TtButtons() => new[] { btnTt0, btnTt1, btnTt2, btnTt3 };
    private IconButton[] TpButtons() => new[] { btnTp0, btnTp1, btnTp2, btnTp3 };

    private void RefreshAdvButtons()
    {
        foreach (var b in TcButtons()) b.Primary = int.Parse((string)b.Tag) == AppSettings.TestCount;
        foreach (var b in TtButtons()) b.Primary = int.Parse((string)b.Tag) == AppSettings.TestTimeout;
        foreach (var b in TpButtons()) b.Primary = int.Parse((string)b.Tag) == AppSettings.TestParallel;
    }

    private void btnTc_Click(object sender, EventArgs e)
    {
        if (sender is not IconButton b) return;
        AppSettings.TestCount = int.Parse((string)b.Tag);
        RefreshAdvButtons();
    }

    private void btnTt_Click(object sender, EventArgs e)
    {
        if (sender is not IconButton b) return;
        AppSettings.TestTimeout = int.Parse((string)b.Tag);
        RefreshAdvButtons();
    }

    private void btnTp_Click(object sender, EventArgs e)
    {
        if (sender is not IconButton b) return;
        AppSettings.TestParallel = int.Parse((string)b.Tag);
        RefreshAdvButtons();
    }

    private IconButton[] GainButtons() => new[] { btnGain0, btnGain1, btnGain2, btnGain3 };

    private void RefreshGainButtons()
    {
        int cur = AppSettings.AutoMinGain;
        foreach (var b in GainButtons()) b.Primary = int.Parse((string)b.Tag) == cur;
    }

    private void btnGain_Click(object sender, EventArgs e)
    {
        if (sender is not IconButton b) return;
        AppSettings.AutoMinGain = int.Parse((string)b.Tag);
        RefreshGainButtons();
    }

    private void UpdateSmartButton()
    {
        int n = AppSettings.SmartCount;
        btnSmartClear.Text = L.F("setSmartClear", n);
        btnSmartClear.Enabled = n > 0;
    }

    private void tglSmart_CheckedChanged(object sender, EventArgs e)
    {
        AppSettings.SmartDns = tglSmart.Checked;
        (Owner as MainForm)?.ConfigureWatcher();
    }

    private void tglNotify_CheckedChanged(object sender, EventArgs e)
    {
        AppSettings.TrayNotify = tglNotify.Checked;
    }

    private void btnSmartClear_Click(object sender, EventArgs e)
    {
        if (!ConfirmForm.Ask(this, L.T("setSmartClearTitle"), L.T("setSmartClearAsk"))) return;
        AppSettings.SmartClear();
        UpdateSmartButton();
    }

    private void RefreshAutoTestButtons()
    {
        int cur = AppSettings.AutoTestMinutes;
        foreach (var b in AutoTestButtons()) b.Primary = int.Parse((string)b.Tag) == cur;
    }

    private void btnAt_Click(object sender, EventArgs e)
    {
        if (sender is not IconButton b) return;
        int m = int.Parse((string)b.Tag);
        if (Owner is MainForm mf) mf.SetAutoTest(m);
        else AppSettings.AutoTestMinutes = m;
        RefreshAutoTestButtons();
    }

    private void tglStartup_CheckedChanged(object sender, EventArgs e)
    {
        bool want = tglStartup.Checked;
        bool ok = want ? StartupManager.Enable() : StartupManager.Disable();
        if (ok) AppSettings.StartWithWindows = want;
        else tglStartup.SetCheckedSilent(!want);
    }

    private void tglUpdate_CheckedChanged(object sender, EventArgs e)
    {
        AppSettings.CheckUpdates = tglUpdate.Checked;
    }

    private void tglRollback_CheckedChanged(object sender, EventArgs e)
    {
        AppSettings.AutoRollback = tglRollback.Checked;
    }

    private void tglApplyBest_CheckedChanged(object sender, EventArgs e)
    {
        AppSettings.AutoApplyBest = tglApplyBest.Checked;
    }

    private void tglAuto_CheckedChanged(object sender, EventArgs e)
    {
        AppSettings.AutoApplyOnStart = tglAuto.Checked;
    }

    private IconButton[] SoundButtons() => new[] { btnSnd0, btnSnd1, btnSnd2, btnSnd3, btnSnd4, btnSnd5, btnSnd6, btnSnd7 };

    private void RefreshSoundButtons()
    {
        string cur = AppSettings.AlertSoundName;
        foreach (var b in SoundButtons()) b.Primary = (string)b.Tag == cur;
    }

    private void tglSound_CheckedChanged(object sender, EventArgs e)
    {
        AppSettings.AlertSound = tglSound.Checked;
    }

    private void btnSnd_Click(object sender, EventArgs e)
    {
        if (sender is not IconButton b) return;
        AppSettings.AlertSoundName = (string)b.Tag;
        RefreshSoundButtons();
        SoundHelper.Play(AppSettings.AlertSoundName);
    }

    private void btnClose_Click(object sender, EventArgs e) => Close();

    private void OnLanguageChanged()
    {
        ApplyLanguage();
        Invalidate(true);
    }

    private void OnThemeChanged()
    {
        _pinLabels();
        Invalidate(true);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        ThemeManager.Changed -= OnThemeChanged;
        L.Changed -= OnLanguageChanged;
        base.OnFormClosed(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        FormTitle.Draw(e.Graphics, L.T("settings"), ClientSize.Width);
        using var pen = new Pen(ThemeManager.Current.Primary, 2F) { Alignment = System.Drawing.Drawing2D.PenAlignment.Inset };
        var r = ClientRectangle;
        e.Graphics.DrawRectangle(pen, r.X, r.Y, r.Width - 1, r.Height - 1);
    }
}
