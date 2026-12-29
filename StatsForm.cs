namespace DNSphere;

public partial class StatsForm : ReaLTaiizor.Forms.MaterialForm
{
    private Action _pinLabels;

    public StatsForm()
    {
        InitializeComponent();

        ReaLTaiizor.Manager.MaterialSkinManager.Instance.AddFormToManage(this);
        ThemeManager.ApplyMaterial();
        UiFont.TryApplyToMaterialSkin(ReaLTaiizor.Manager.MaterialSkinManager.Instance);

        Text = " ";
        MinimumSize = MaximumSize = Size;
        MaximizeBox = false;
        Icon = Icons.AppIcon(Color.FromArgb(37, 99, 235));

        var pins = new List<Action>
        {
            ThemeGuard.Pin(lblWeek, () => cardWeek.FillColor, () => ThemeManager.Current.LabelColor(ThemeRole.Primary)),
            ThemeGuard.Pin(lblTop, () => cardTop.FillColor, () => ThemeManager.Current.LabelColor(ThemeRole.Dns)),
            ThemeGuard.Pin(lblBest, () => cardBest.FillColor, () => ThemeManager.Current.LabelColor(ThemeRole.Actions)),
            ThemeGuard.Pin(lblEvents, () => cardEvents.FillColor, () => ThemeManager.Current.LabelColor(ThemeRole.Secondary)),
        };
        _pinLabels = () => pins.ForEach(p => p());

        Fill();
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

    private static Color PingColor(long ms)
    {
        var th = ThemeManager.Current;
        return ms < 80 ? th.PingGood : ms < 200 ? th.PingMid : th.PingBad;
    }

    private void Fill()
    {
        bool rtl = L.Rtl;
        var th = ThemeManager.Current;
        var s = StatsStore.Get();
        string unit = " " + L.T("histMs");

        lblWeek.Text = L.T("statTitleWeek");
        lblTop.Text = L.T("statTopTitle");
        lblBest.Text = L.T("statBestTitle");
        lblEvents.Text = L.T("statEventsTitle");
        foreach (var l in new[] { lblWeek, lblTop, lblBest, lblEvents })
        {
            l.RightToLeft = rtl ? RightToLeft.Yes : RightToLeft.No;
            l.TextAlign = ContentAlignment.MiddleLeft;
        }

        var all = new[] { tileApplies, tileTests, tileAvg, tileFast, tileSlow, tileRollbacks, tileExternal, tileTimeouts };
        foreach (var t in all)
        {
            t.Rtl = rtl;
            t.ValueColor = Color.Empty;
        }

        tileApplies.Title = L.T("statApplies");
        tileApplies.Value = s.WeekApplies.ToString();
        tileTests.Title = L.T("statTests");
        tileTests.Value = s.WeekTests.ToString();
        tileAvg.Title = L.T("statAvg");
        if (s.WeekAvg >= 0)
        {
            tileAvg.Value = s.WeekAvg + unit;
            tileAvg.ValueColor = PingColor(s.WeekAvg);
        }
        else tileAvg.Value = "-";

        int max = s.Top.Count > 0 ? s.Top.Max(r => r.Count) : 1;
        barTop.EmptyText = L.T("statNone");
        barTop.Items = s.Top.Select(r => new BarList.Item
        {
            Label = r.Name,
            Value = r.Count + " " + L.T("statTimes"),
            Fraction = r.Count / (float)max
        }).ToList();

        tileFast.Title = L.T("statFast");
        tileSlow.Title = L.T("statSlow");
        if (s.Fastest != null)
        {
            tileFast.Value = s.Fastest.Avg + unit;
            tileFast.Caption = s.Fastest.Name;
            tileFast.ValueColor = PingColor(s.Fastest.Avg);
            tileSlow.Value = s.Slowest.Avg + unit;
            tileSlow.Caption = s.Slowest.Name;
            tileSlow.ValueColor = PingColor(s.Slowest.Avg);
        }
        else
        {
            tileFast.Value = "-";
            tileFast.Caption = "";
            tileSlow.Value = "-";
            tileSlow.Caption = "";
        }

        tileRollbacks.Title = L.T("statRollbacks");
        tileRollbacks.Value = s.Rollbacks.ToString();
        if (s.Rollbacks > 0) tileRollbacks.ValueColor = th.PingMid;
        tileExternal.Title = L.T("statExternal");
        tileExternal.Value = s.External.ToString();
        if (s.External > 0) tileExternal.ValueColor = th.PingMid;
        tileTimeouts.Title = L.T("statTimeouts");
        if (s.TimeoutPercent >= 0)
        {
            tileTimeouts.Value = s.TimeoutPercent + "%";
            tileTimeouts.ValueColor = s.TimeoutPercent == 0 ? th.PingGood : s.TimeoutPercent < 5 ? th.PingMid : th.PingBad;
        }
        else tileTimeouts.Value = "-";

        btnClear.Text = L.T("statClear");
        btnClose.Text = L.T("close");
        btnClear.Left = rtl ? 324 : 132;
        btnClose.Left = rtl ? 132 : 324;
        Tips.Set(btnClear, "tipStatsClear");
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        if (!ConfirmForm.Ask(this, L.T("statClearTitle"), L.T("statClearAsk"))) return;
        StatsStore.Clear();
        Fill();
    }

    private void btnClose_Click(object sender, EventArgs e) => Close();

    private void OnLanguageChanged()
    {
        Fill();
        Invalidate(true);
    }

    private void OnThemeChanged()
    {
        _pinLabels();
        Fill();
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
        FormTitle.Draw(e.Graphics, L.T("stats"), ClientSize.Width);
        using var pen = new Pen(ThemeManager.Current.Primary, 2F) { Alignment = System.Drawing.Drawing2D.PenAlignment.Inset };
        var r = ClientRectangle;
        e.Graphics.DrawRectangle(pen, r.X, r.Y, r.Width - 1, r.Height - 1);
    }
}
