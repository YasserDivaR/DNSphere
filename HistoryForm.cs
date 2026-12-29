namespace DNSphere;

public partial class HistoryForm : ReaLTaiizor.Forms.MaterialForm
{
    private readonly DnsEntry _entry;
    private Action _pinLabels;
    private List<long> _history;
    private readonly List<long> _liveData = new();
    private readonly System.Windows.Forms.Timer _liveTimer = new() { Interval = 1500 };
    private bool _live;
    private bool _liveBusy;

    public HistoryForm(DnsEntry entry)
    {
        _entry = entry;
        InitializeComponent();

        ReaLTaiizor.Manager.MaterialSkinManager.Instance.AddFormToManage(this);
        ThemeManager.ApplyMaterial();
        UiFont.TryApplyToMaterialSkin(ReaLTaiizor.Manager.MaterialSkinManager.Instance);

        MinimumSize = MaximumSize = Size;
        MaximizeBox = false;
        Icon = Icons.AppIcon(Color.FromArgb(37, 99, 235));

        chart.Data = PingHistory.Get(entry.Primary);
        _history = chart.Data;
        _liveTimer.Tick += async (s, e) => await LiveTickAsync();

        Func<Color> cardFill = () => card.FillColor;
        var pins = new List<Action>
        {
            ThemeGuard.Pin(lblName, cardFill, () => ThemeManager.Current.Text),
        };
        _pinLabels = () => pins.ForEach(p => p());

        ApplyLanguage();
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
        Text = " ";
        btnClose.Text = L.T("close");
        btnLive.Text = L.T(_live ? "histLiveStop" : "histLive");
        btnLive.Primary = _live;
        Tips.Set(btnLive, "tipLive");
        btnLive.Left = L.Rtl ? 270 : 110;
        btnClose.Left = L.Rtl ? 110 : 270;
        lblName.Text = _entry.Name + "   " + _entry.Primary;

        var data = chart.Data;
        var ok = data.Where(v => v >= 0).ToList();
        var th = ThemeManager.Current;
        string unit = " " + L.T("histMs");
        Color Pc(long ms) => ms < 80 ? th.PingGood : ms < 200 ? th.PingMid : th.PingBad;

        tileAvg.Title = L.T("histAvg");
        tileBest.Title = L.T("histBest");
        tileWorst.Title = L.T("histWorst");
        tileFail.Title = L.T("histFail");
        if (ok.Count == 0)
        {
            foreach (var t in new[] { tileAvg, tileBest, tileWorst }) { t.Value = "-"; t.ValueColor = Color.Empty; }
            tileFail.Value = "-";
            tileFail.ValueColor = Color.Empty;
        }
        else
        {
            long avg = (long)ok.Average(), best = ok.Min(), worst = ok.Max();
            tileAvg.Value = avg + unit;
            tileAvg.ValueColor = Pc(avg);
            tileBest.Value = best + unit;
            tileBest.ValueColor = Pc(best);
            tileWorst.Value = worst + unit;
            tileWorst.ValueColor = Pc(worst);
            int fail = data.Count - ok.Count;
            tileFail.Value = fail + " / " + data.Count;
            tileFail.ValueColor = fail > 0 ? th.PingBad : th.PingGood;
        }

        bool rtl = L.Rtl;
        var tiles = new[] { tileAvg, tileBest, tileWorst, tileFail };
        foreach (var t in tiles) t.Rtl = rtl;
        for (int k = 0; k < tiles.Length; k++) tiles[k].Left = 16 + (rtl ? tiles.Length - 1 - k : k) * 119;

        lblName.RightToLeft = RightToLeft.No;
        lblName.TextAlign = ContentAlignment.MiddleLeft;
        chart.Invalidate();
    }

    private void btnLive_Click(object sender, EventArgs e) => SetLive(!_live);

    private void SetLive(bool on)
    {
        _live = on;
        if (on)
        {
            _liveData.Clear();
            chart.Data = new List<long>();
            chart.Window = 40;
            chart.Live = true;
            _liveTimer.Start();
            _ = LiveTickAsync();
        }
        else
        {
            _liveTimer.Stop();
            chart.Live = false;
            chart.Window = 0;
            chart.Data = _history;
        }
        ApplyLanguage();
    }

    private async Task LiveTickAsync()
    {
        if (!_live || _liveBusy || IsDisposed) return;
        _liveBusy = true;
        try
        {
            long ms = await DnsProbe.AverageAsync(_entry.Primary, 1, 1200);
            if (!_live || IsDisposed) return;
            _liveData.Add(ms);
            if (_liveData.Count > 40) _liveData.RemoveAt(0);
            chart.Data = new List<long>(_liveData);
            ApplyLanguage();
        }
        catch { }
        finally { _liveBusy = false; }
    }

    private static string Bidi(string s) => L.Rtl ? MainForm.FixBidi(s) : s;

    private void OnLanguageChanged()
    {
        ApplyLanguage();
        Invalidate(true);
    }

    private void OnThemeChanged()
    {
        ApplyLanguage();
        _pinLabels();
        Invalidate(true);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _live = false;
        _liveTimer.Stop();
        _liveTimer.Dispose();
        ThemeManager.Changed -= OnThemeChanged;
        L.Changed -= OnLanguageChanged;
        base.OnFormClosed(e);
    }

    private void btnClose_Click(object sender, EventArgs e) => Close();

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        FormTitle.Draw(e.Graphics, L.T("histTitle"), ClientSize.Width);
        using var pen = new Pen(ThemeManager.Current.Primary, 2F) { Alignment = System.Drawing.Drawing2D.PenAlignment.Inset };
        var r = ClientRectangle;
        e.Graphics.DrawRectangle(pen, r.X, r.Y, r.Width - 1, r.Height - 1);
    }
}
