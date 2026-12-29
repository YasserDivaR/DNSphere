namespace DNSphere;

public partial class CompareForm : ReaLTaiizor.Forms.MaterialForm
{
    private readonly List<DnsEntry> _all;
    private readonly Action<DnsEntry> _apply;
    private Action _pinLabels;
    private bool _mirrored;
    private bool _top = true;
    private int _reps = 3;
    private bool _running;
    private bool _cancel;
    private DnsEntry _best;
    private long _bestMs;
    private Func<string> _status = () => "";

    public CompareForm(List<DnsEntry> all, Action<DnsEntry> apply)
    {
        _all = all ?? new();
        _apply = apply;
        InitializeComponent();
        new ModernScrollBar { Role = ThemeRole.Dns }.Attach(flowChart);

        ReaLTaiizor.Manager.MaterialSkinManager.Instance.AddFormToManage(this);
        ThemeManager.ApplyMaterial();
        UiFont.TryApplyToMaterialSkin(ReaLTaiizor.Manager.MaterialSkinManager.Instance);

        Text = " ";
        MinimumSize = MaximumSize = Size;
        MaximizeBox = false;
        Icon = Icons.AppIcon(Color.FromArgb(37, 99, 235));

        var pins = new List<Action>
        {
            ThemeGuard.Pin(lblOpt, () => cardOpts.FillColor, () => ThemeManager.Current.LabelColor(ThemeRole.Primary)),
            ThemeGuard.Pin(lblScope, () => cardOpts.FillColor, () => ThemeManager.Current.Text),
            ThemeGuard.Pin(lblRepeat, () => cardOpts.FillColor, () => ThemeManager.Current.Text),
            ThemeGuard.Pin(lblRes, () => cardChart.FillColor, () => ThemeManager.Current.LabelColor(ThemeRole.Dns)),
            ThemeGuard.Pin(lblProg, () => cardChart.FillColor, () => ThemeManager.Current.TextSub),
            ThemeGuard.Pin(lblStatus, () => cardChart.FillColor, () => ThemeManager.Current.TextSub),
        };
        _pinLabels = () => pins.ForEach(p => p());

        _status = () => L.T("cmpIdle");
        ApplyLanguage();
        RefreshChoices();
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

    private static void Mirror(Control parent)
    {
        foreach (Control c in parent.Controls) c.Left = parent.Width - c.Left - c.Width;
    }

    private void ApplyLanguage()
    {
        bool rtl = L.Rtl;
        if (rtl != _mirrored)
        {
            Mirror(cardOpts);
            Mirror(cardChart);
            Mirror(body);
            _mirrored = rtl;
        }

        var ra = rtl ? RightToLeft.Yes : RightToLeft.No;
        foreach (var l in new[] { lblOpt, lblScope, lblRepeat, lblRes, lblStatus })
        {
            l.RightToLeft = ra;
            l.TextAlign = ContentAlignment.MiddleLeft;
        }
        lblProg.RightToLeft = ra;
        lblProg.TextAlign = ContentAlignment.MiddleRight;

        lblOpt.Text = L.T("cmpOptTitle");
        lblScope.Text = L.T("cmpScope");
        lblRepeat.Text = L.T("cmpRepeat");
        btnTop.Text = L.T("cmpTop");
        btnAll.Text = L.T("cmpAll");
        btnRep1.Text = L.F("cmpTimes", 1);
        btnRep3.Text = L.F("cmpTimes", 3);
        btnRep5.Text = L.F("cmpTimes", 5);
        lblRes.Text = L.T("cmpResult");
        btnStart.Text = L.T(_running ? "cmpStop" : "cmpStart");
        btnApply.Text = L.T("cmpApply");
        btnClose.Text = L.T("close");
        chart.EmptyText = L.T("cmpIdle");
        lblStatus.Text = _status();
        Tips.Set(btnApply, "tipCmpApply");
        chart.Invalidate();
    }

    private void RefreshChoices()
    {
        btnTop.Primary = _top;
        btnAll.Primary = !_top;
        btnRep1.Primary = _reps == 1;
        btnRep3.Primary = _reps == 3;
        btnRep5.Primary = _reps == 5;
    }

    private void btnScope_Click(object sender, EventArgs e)
    {
        if (_running) return;
        _top = sender == btnTop;
        RefreshChoices();
    }

    private void btnRep_Click(object sender, EventArgs e)
    {
        if (_running) return;
        _reps = sender == btnRep1 ? 1 : sender == btnRep5 ? 5 : 3;
        RefreshChoices();
    }

    private List<DnsEntry> Candidates()
    {
        if (!_top) return _all.ToList();
        var list = _all.Where(x => x.IsCustom).ToList();
        foreach (var x in _all.Where(x => !x.IsCustom)
                     .OrderBy(x => { long l = PingHistory.Last(x.Primary); return l >= 0 ? l : long.MaxValue; }))
        {
            if (list.Count >= 10) break;
            list.Add(x);
        }
        return list;
    }

    private async void btnStart_Click(object sender, EventArgs e)
    {
        if (_running)
        {
            _cancel = true;
            return;
        }
        await RunAsync();
    }

    private async Task RunAsync()
    {
        var list = Candidates();
        if (list.Count == 0) return;

        _running = true;
        _cancel = false;
        _best = null;
        btnApply.Enabled = false;
        btnStart.Busy = true;
        btnStart.Text = L.T("cmpStop");
        var items = list.Select(x => new CompareChart.Item { Entry = x }).ToList();
        chart.Items = items;
        int total = items.Count, done = 0;
        lblProg.Text = "0 / " + total;
        _status = () => "";
        lblStatus.Text = "";

        var gate = new SemaphoreSlim(AppSettings.TestParallel);
        try
        {
            await Task.WhenAll(items.Select(async it =>
            {
                await gate.WaitAsync();
                try
                {
                    if (_cancel || IsDisposed) return;
                    it.Ms = -3;
                    chart.Invalidate();
                    long sum = 0;
                    int ok = 0;
                    for (int r = 0; r < _reps && !_cancel && !IsDisposed; r++)
                    {
                        long ms = await DnsProbe.AverageAsync(it.Entry.Primary, 1, AppSettings.TestTimeout);
                        if (ms >= 0)
                        {
                            sum += ms;
                            ok++;
                        }
                    }
                    if (IsDisposed) return;
                    if (_cancel && ok == 0)
                    {
                        it.Ms = -2;
                        return;
                    }
                    it.Ms = ok > 0 ? sum / ok : -1;
                    PingHistory.Add(it.Entry.Primary, it.Ms);
                    StatsStore.RecordPing(it.Entry.Primary, it.Entry.Name, it.Ms);
                    done++;
                    lblProg.Text = done + " / " + total;
                    chart.Kick();
                }
                finally { gate.Release(); }
            }));
        }
        catch { }

        if (IsDisposed) return;
        PingHistory.Save();
        _running = false;
        btnStart.Busy = false;
        btnStart.Text = L.T("cmpStart");

        var sorted = items.OrderBy(i => i.Ms >= 0 ? 0 : i.Ms == -1 ? 1 : 2).ThenBy(i => i.Ms).ToList();
        var best = sorted.FirstOrDefault(i => i.Ms >= 0);
        foreach (var i in sorted) i.Best = false;
        if (best != null)
        {
            best.Best = true;
            _best = best.Entry;
            _bestMs = best.Ms;
            btnApply.Enabled = true;
        }
        chart.Items = sorted;

        string bestName = best?.Entry.Name;
        long bestMs = best?.Ms ?? 0;
        _status = _cancel ? () => L.T("cmpStopped")
                : best != null ? () => L.F("cmpBest", bestName, bestMs)
                : () => L.T("cmpNoFast");
        lblStatus.Text = _status();
    }

    private void btnApply_Click(object sender, EventArgs e)
    {
        if (_best == null) return;
        _apply?.Invoke(_best);
        string name = _best.Name;
        _status = () => L.F("cmpApplied", name);
        lblStatus.Text = _status();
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
        _cancel = true;
        ThemeManager.Changed -= OnThemeChanged;
        L.Changed -= OnLanguageChanged;
        base.OnFormClosed(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        FormTitle.Draw(e.Graphics, L.T("compare"), ClientSize.Width);
        using var pen = new Pen(ThemeManager.Current.Primary, 2F) { Alignment = System.Drawing.Drawing2D.PenAlignment.Inset };
        var r = ClientRectangle;
        e.Graphics.DrawRectangle(pen, r.X, r.Y, r.Width - 1, r.Height - 1);
    }
}
