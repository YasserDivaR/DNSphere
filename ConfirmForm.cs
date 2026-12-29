namespace DNSphere;

public partial class ConfirmForm : ReaLTaiizor.Forms.MaterialForm
{
    private readonly string _title;
    private Action _pinLabels;

    public ConfirmForm(string title, string message)
    {
        _title = title;
        InitializeComponent();

        ReaLTaiizor.Manager.MaterialSkinManager.Instance.AddFormToManage(this);
        ThemeManager.ApplyMaterial();
        UiFont.TryApplyToMaterialSkin(ReaLTaiizor.Manager.MaterialSkinManager.Instance);

        MinimumSize = MaximumSize = Size;
        MaximizeBox = false;
        Icon = Icons.AppIcon(Color.FromArgb(37, 99, 235));

        Text = " ";
        lblMessage.Text = message;
        lblMessage.RightToLeft = L.Rtl ? RightToLeft.Yes : RightToLeft.No;
        lblMessage.TextAlign = L.Rtl ? ContentAlignment.MiddleLeft : ContentAlignment.MiddleLeft;
        btnYes.Text = L.T("promptOk");
        btnNo.Text = L.T("promptCancel");

        var pin = ThemeGuard.Pin(lblMessage, () => card.FillColor, () => ThemeManager.Current.Text);
        _pinLabels = () => pin();
        ThemeManager.Changed += OnThemeChanged;

        DoubleBuffered = true;
        SetStyle(ControlStyles.ResizeRedraw, true);

        KeyPreview = true;
        KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Escape) { DialogResult = DialogResult.No; Close(); }
        };

        UiFont.ApplyTo(this);
        UiFont.Guard(this);

        Shown += (s, e) =>
        {
            UiFont.TryApplyToMaterialSkin(ReaLTaiizor.Manager.MaterialSkinManager.Instance);
            UiFont.ApplyTo(this);
            _pinLabels();
            Invalidate(true);
            btnNo.Focus();
        };
    }

    private void btnYes_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Yes;
        Close();
    }

    private void btnNo_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.No;
        Close();
    }

    private void OnThemeChanged()
    {
        _pinLabels();
        Invalidate(true);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        ThemeManager.Changed -= OnThemeChanged;
        base.OnFormClosed(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        FormTitle.Draw(e.Graphics, _title, ClientSize.Width);
        using var pen = new Pen(ThemeManager.Current.Primary, 2F) { Alignment = System.Drawing.Drawing2D.PenAlignment.Inset };
        var r = ClientRectangle;
        e.Graphics.DrawRectangle(pen, r.X, r.Y, r.Width - 1, r.Height - 1);
    }

    public static bool Ask(IWin32Window owner, string title, string message)
    {
        using var f = new ConfirmForm(title, message);
        return f.ShowDialog(owner) == DialogResult.Yes;
    }
}
