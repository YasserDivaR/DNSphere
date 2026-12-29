namespace DNSphere;

partial class PromptForm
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
        txtValue = new IconTextBox();
        btnOk = new IconButton();
        btnCancel = new IconButton();

        body.SuspendLayout();
        card.SuspendLayout();
        SuspendLayout();

        body.Location = new Point(2, 64);
        body.Size = new Size(416, 156);
        body.TabIndex = 0;

        card.Radius = 16;
        card.Location = new Point(16, 16);
        card.Size = new Size(384, 80);
        card.TabIndex = 0;

        txtValue.Glyph = Icons.Person;
        txtValue.Hint = "";
        txtValue.Location = new Point(16, 16);
        txtValue.Size = new Size(352, 48);
        txtValue.TabIndex = 0;

        btnOk.Glyph = Icons.Check;
        btnOk.Primary = true;
        btnOk.Text = "تأیید";
        btnOk.Radius = 17;
        btnOk.Location = new Point(216, 108);
        btnOk.Size = new Size(184, 36);
        btnOk.TabIndex = 1;
        btnOk.Click += btnOk_Click;

        btnCancel.Primary = false;
        btnCancel.Text = "انصراف";
        btnCancel.Radius = 17;
        btnCancel.Location = new Point(16, 108);
        btnCancel.Size = new Size(184, 36);
        btnCancel.TabIndex = 2;
        btnCancel.Click += btnCancel_Click;

        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(420, 222);
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = " ";

        card.Controls.Add(txtValue);

        body.Controls.Add(card);
        body.Controls.Add(btnOk);
        body.Controls.Add(btnCancel);
        Controls.Add(body);

        card.ResumeLayout(false);
        body.ResumeLayout(false);
        ResumeLayout(false);
    }

    private BodyPanel body;
    private BoxPanel card;
    private IconTextBox txtValue;
    private IconButton btnOk;
    private IconButton btnCancel;
}
