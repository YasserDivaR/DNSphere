using System.Reflection;

namespace DNSphere;

public partial class AboutForm : ReaLTaiizor.Forms.MaterialForm
{
    private const string AppVersion = "2027.1";
    private const string Slogan = "Ignite Your Network. Discover. Analyze. Optimize.";
    private Action _pinLabels;

    public AboutForm()
    {
        InitializeComponent();

        ReaLTaiizor.Manager.MaterialSkinManager.Instance.AddFormToManage(this);
        ThemeManager.ApplyMaterial();
        UiFont.TryApplyToMaterialSkin(ReaLTaiizor.Manager.MaterialSkinManager.Instance);

        MinimumSize = MaximumSize = Size;
        MaximizeBox = false;
        Icon = Icons.AppIcon(Color.FromArgb(37, 99, 235));

        lblVersion.Text = "Version " + AppVersion;
        ApplyLanguage();
        L.Changed += OnLanguageChanged;

        var path = new System.Drawing.Drawing2D.GraphicsPath();
        path.AddEllipse(0, 0, logo.Width, logo.Height);
        logo.Region = new Region(path);

        Func<Color> cardFill = () => card.FillColor;
        var pins = new List<Action>
        {
            ThemeGuard.Pin(logo, () => ThemeManager.Current.Primary, () => Color.White),
            ThemeGuard.Pin(lblName, cardFill, () => ThemeManager.Current.Text),
            ThemeGuard.Pin(lblSlogan, cardFill, () => ThemeManager.Current.LabelColor(ThemeRole.Primary)),
            ThemeGuard.Pin(lblVersion, cardFill, () => ThemeManager.Current.TextMuted),
            ThemeGuard.Pin(lblDev, cardFill, () => ThemeManager.Current.TextSub),
            ThemeGuard.Pin(lblDesc, cardFill, () => ThemeManager.Current.TextSub),
            ThemeGuard.Pin(lblSite, cardFill, () => ThemeManager.Current.LabelColor(ThemeRole.Primary)),
        };
        _pinLabels = () =>
        {
            pins.ForEach(p => p());
            var lc = ThemeManager.Current.LabelColor(ThemeRole.Primary);
            lblSite.LinkColor = lc;
            lblSite.VisitedLinkColor = lc;
            lblSite.ActiveLinkColor = ThemeManager.Current.A1;
        };
        _pinLabels();
        ThemeManager.Changed += OnThemeChanged;

        DoubleBuffered = true;
        SetStyle(ControlStyles.ResizeRedraw, true);

        KeyPreview = true;
        KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };

        UiFont.ApplyTo(this);
        logo.Font = Icons.GetFont(30F);
        UiFont.Guard(this);

        Shown += (s, e) =>
        {
            UiFont.TryApplyToMaterialSkin(ReaLTaiizor.Manager.MaterialSkinManager.Instance);
            UiFont.ApplyTo(this);
            logo.Font = Icons.GetFont(30F);
            _pinLabels();
            Invalidate(true);
        };
    }

    private string _updateUrl;

    private void OnLanguageChanged()
    {
        ApplyLanguage();
        Invalidate(true);
    }

    private void ApplyLanguage()
    {
        lblDev.Text = L.T("aboutDev");
        lblDesc.Text = L.T("aboutDesc");
        btnClose.Text = L.T("close");
        btnUpdate.Text = _updateUrl == null ? L.T("checkUpdate") : L.T("openDownload");
        lblDev.RightToLeft = L.Rtl ? RightToLeft.Yes : RightToLeft.No;
        lblDesc.RightToLeft = L.Rtl ? RightToLeft.Yes : RightToLeft.No;
        keys.Title = L.T("keysTitle");
        keys.Items = new[]
        {
            ("Ctrl+F", L.T("keySearch")),
            ("F5", L.T("keyRefresh")),
            ("Ctrl+Enter", L.T("keyApply")),
            ("Ctrl+T", L.T("keyTest")),
            ("Ctrl+B", L.T("keyBest")),
            ("Ctrl+L", L.T("keyLang")),
            ("Esc", L.T("keyEsc")),
        };
        keys.Invalidate();
    }

    private async void btnUpdate_Click(object sender, EventArgs e)
    {
        if (_updateUrl != null)
        {
            TrayIcon.OpenUrl(_updateUrl);
            return;
        }

        btnUpdate.Enabled = false;
        btnUpdate.Text = L.T("checking");
        var r = await UpdateService.CheckAsync();
        if (IsDisposed) return;
        btnUpdate.Enabled = true;

        if (r.Success && r.IsNewer)
        {
            _updateUrl = r.Url;
            btnUpdate.Text = L.T("openDownload") + " " + r.Tag;
            return;
        }

        btnUpdate.Text = r.Success ? L.T("upToDate") : L.T("updateFailed") + r.Error;
        await Task.Delay(3500);
        if (!IsDisposed) btnUpdate.Text = L.T("checkUpdate");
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

    private void btnClose_Click(object sender, EventArgs e) => Close();

    private void lblSite_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(lblSite.Text) { UseShellExecute = true });
        }
        catch {  }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        using (var f = new Font(UiFont.Get(10F).FontFamily, 9F, FontStyle.Regular))
        {
            const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix;
            var size = TextRenderer.MeasureText(e.Graphics, Slogan, f, new Size(int.MaxValue, int.MaxValue), flags);

            int x = (ClientSize.Width - size.Width) / 2;
            int y = 24 + (40 - size.Height) / 2;
            TextRenderer.DrawText(e.Graphics, Slogan, f, new Point(x, y), Color.FromArgb(235, 255, 255, 255), flags);
        }

        using var pen = new Pen(ThemeManager.Current.Primary, 2F) { Alignment = System.Drawing.Drawing2D.PenAlignment.Inset };
        var r = ClientRectangle;
        e.Graphics.DrawRectangle(pen, r.X, r.Y, r.Width - 1, r.Height - 1);
    }
}
