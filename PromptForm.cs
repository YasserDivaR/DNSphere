namespace DNSphere;

public partial class PromptForm : ReaLTaiizor.Forms.MaterialForm
{
    private readonly string _title;
    private readonly string _label;

    public string Value => txtValue.Text.Trim();

    public PromptForm(string title, string label)
    {
        _title = title;
        _label = label;
        InitializeComponent();

        ReaLTaiizor.Manager.MaterialSkinManager.Instance.AddFormToManage(this);
        ThemeManager.ApplyMaterial();
        UiFont.TryApplyToMaterialSkin(ReaLTaiizor.Manager.MaterialSkinManager.Instance);

        MinimumSize = MaximumSize = Size;
        MaximizeBox = false;
        Icon = Icons.AppIcon(Color.FromArgb(37, 99, 235));

        Text = " ";
        btnOk.Text = L.T("promptOk");
        btnCancel.Text = L.T("promptCancel");
        txtValue.Hint = _label.TrimEnd(':', '：');

        ThemeManager.Changed += OnThemeChanged;

        DoubleBuffered = true;
        SetStyle(ControlStyles.ResizeRedraw, true);

        KeyPreview = true;
        KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Escape) { DialogResult = DialogResult.Cancel; Close(); }
            else if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Accept(); }
        };

        UiFont.ApplyTo(this);
        UiFont.Guard(this);

        Shown += (s, e) =>
        {
            UiFont.TryApplyToMaterialSkin(ReaLTaiizor.Manager.MaterialSkinManager.Instance);
            UiFont.ApplyTo(this);
            Invalidate(true);
            txtValue.Focus();
        };
    }

    private void Accept()
    {
        if (Value.Length == 0) return;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnOk_Click(object sender, EventArgs e) => Accept();

    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private void OnThemeChanged()
    {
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

    public static string Ask(IWin32Window owner, string title, string label)
    {
        using var f = new PromptForm(title, label);
        return f.ShowDialog(owner) == DialogResult.OK ? f.Value : null;
    }
}
