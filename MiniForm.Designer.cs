namespace DNSphere;

partial class MiniForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        btnSwitch = new IconButton();
        btnMain = new IconButton();
        btnClose = new IconButton();
        SuspendLayout();

        btnSwitch.Glyph = Icons.Speed;
        btnSwitch.Primary = true;
        btnSwitch.Role = ThemeRole.Actions;
        btnSwitch.Text = "تعویض DNS";
        btnSwitch.Radius = 15;
        btnSwitch.Location = new Point(138, 84);
        btnSwitch.Size = new Size(150, 32);
        btnSwitch.TabIndex = 0;
        btnSwitch.Click += btnSwitch_Click;

        btnMain.Glyph = "";
        btnMain.Primary = false;
        btnMain.Role = ThemeRole.Primary;
        btnMain.Text = "";
        btnMain.Radius = 15;
        btnMain.Location = new Point(60, 84);
        btnMain.Size = new Size(70, 32);
        btnMain.TabIndex = 1;
        btnMain.Click += btnMain_Click;

        btnClose.Glyph = "";
        btnClose.Primary = false;
        btnClose.Role = ThemeRole.Danger;
        btnClose.Text = "";
        btnClose.Radius = 15;
        btnClose.Location = new Point(12, 84);
        btnClose.Size = new Size(40, 32);
        btnClose.TabIndex = 2;
        btnClose.Click += btnClose_Click;

        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(300, 128);
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        TopMost = true;
        Text = "DNSphere";

        Controls.Add(btnSwitch);
        Controls.Add(btnMain);
        Controls.Add(btnClose);

        ResumeLayout(false);
    }

    private IconButton btnSwitch;
    private IconButton btnMain;
    private IconButton btnClose;
}
