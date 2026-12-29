namespace DNSphere;

partial class ConfirmForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        body = new BodyPanel();
        card = new BoxPanel();
        lblMessage = new Label();
        btnYes = new IconButton();
        btnNo = new IconButton();

        body.SuspendLayout();
        card.SuspendLayout();
        SuspendLayout();

        body.Location = new Point(2, 64);
        body.Size = new Size(416, 168);
        body.TabIndex = 0;

        card.Radius = 16;
        card.Location = new Point(16, 16);
        card.Size = new Size(384, 80);
        card.TabIndex = 0;

        lblMessage.AutoSize = false;
        lblMessage.Location = new Point(16, 8);
        lblMessage.Size = new Size(352, 64);
        lblMessage.Text = "";
        lblMessage.TextAlign = ContentAlignment.MiddleLeft;

        btnYes.Glyph = Icons.Check;
        btnYes.Primary = true;
        btnYes.Role = ThemeRole.Danger;
        btnYes.Text = "تأیید";
        btnYes.Radius = 17;
        btnYes.Location = new Point(216, 112);
        btnYes.Size = new Size(184, 36);
        btnYes.TabIndex = 1;
        btnYes.Click += btnYes_Click;

        btnNo.Primary = false;
        btnNo.Text = "انصراف";
        btnNo.Radius = 17;
        btnNo.Location = new Point(16, 112);
        btnNo.Size = new Size(184, 36);
        btnNo.TabIndex = 0;
        btnNo.Click += btnNo_Click;

        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(420, 234);
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = " ";

        card.Controls.Add(lblMessage);

        body.Controls.Add(card);
        body.Controls.Add(btnYes);
        body.Controls.Add(btnNo);
        Controls.Add(body);

        card.ResumeLayout(false);
        body.ResumeLayout(false);
        ResumeLayout(false);
    }

    private BodyPanel body;
    private BoxPanel card;
    private Label lblMessage;
    private IconButton btnYes;
    private IconButton btnNo;
}
