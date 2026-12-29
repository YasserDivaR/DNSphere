namespace DNSphere;

partial class AlertForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        btnRevert = new IconButton();
        btnIgnore = new IconButton();
        SuspendLayout();

        btnRevert.Glyph = Icons.Refresh;
        btnRevert.Primary = true;
        btnRevert.Role = ThemeRole.Actions;
        btnRevert.Text = "بازگرداندن";
        btnRevert.Radius = 15;
        btnRevert.Location = new Point(16, 192);
        btnRevert.Size = new Size(196, 32);
        btnRevert.TabIndex = 0;
        btnRevert.Click += btnRevert_Click;

        btnIgnore.Glyph = "";
        btnIgnore.Primary = false;
        btnIgnore.Role = ThemeRole.Primary;
        btnIgnore.Text = "نادیده گرفتن";
        btnIgnore.Radius = 15;
        btnIgnore.Location = new Point(220, 192);
        btnIgnore.Size = new Size(196, 32);
        btnIgnore.TabIndex = 1;
        btnIgnore.Click += btnIgnore_Click;

        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(432, 240);
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        TopMost = true;
        Text = "DNSphere";

        Controls.Add(btnRevert);
        Controls.Add(btnIgnore);

        ResumeLayout(false);
    }

    private IconButton btnRevert;
    private IconButton btnIgnore;
}
