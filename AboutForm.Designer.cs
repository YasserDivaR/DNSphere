namespace DNSphere;

partial class AboutForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutForm));
        body = new BodyPanel();
        card = new BoxPanel();
        logo = new Label();
        lblName = new Label();
        lblSlogan = new Label();
        lblVersion = new Label();
        lblDev = new Label();
        lblDesc = new Label();
        lblSite = new LinkLabel();
        boxKeys = new BoxPanel();
        keys = new KeysView();
        btnUpdate = new IconButton();
        btnClose = new IconButton();
        body.SuspendLayout();
        card.SuspendLayout();
        boxKeys.SuspendLayout();
        SuspendLayout();
        // 
        // body
        // 
        body.Controls.Add(card);
        body.Controls.Add(boxKeys);
        body.Controls.Add(btnUpdate);
        body.Controls.Add(btnClose);
        body.Location = new Point(2, 64);
        body.Name = "body";
        body.Size = new Size(786, 574);
        body.TabIndex = 0;
        // 
        // card
        // 
        card.BorderColor = Color.FromArgb(189, 208, 249);
        card.Controls.Add(logo);
        card.Controls.Add(lblName);
        card.Controls.Add(lblSlogan);
        card.Controls.Add(lblVersion);
        card.Controls.Add(lblDev);
        card.Controls.Add(lblDesc);
        card.Controls.Add(lblSite);
        card.FillColor = Color.FromArgb(237, 242, 253);
        card.Location = new Point(20, 20);
        card.Name = "card";
        card.Radius = 16;
        card.Role = ThemeRole.Adapters;
        card.Size = new Size(500, 470);
        card.StripeColor = Color.Empty;
        card.TabIndex = 0;
        // 
        // logo
        // 
        logo.Location = new Point(214, 20);
        logo.Name = "logo";
        logo.Size = new Size(72, 72);
        logo.TabIndex = 0;
        logo.Text = "";
        logo.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblName
        // 
        lblName.Location = new Point(10, 104);
        lblName.Name = "lblName";
        lblName.Size = new Size(480, 28);
        lblName.TabIndex = 1;
        lblName.Tag = "medium";
        lblName.Text = "DNSphere";
        lblName.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblSlogan
        // 
        lblSlogan.Location = new Point(10, 134);
        lblSlogan.Name = "lblSlogan";
        lblSlogan.Size = new Size(480, 24);
        lblSlogan.TabIndex = 2;
        lblSlogan.Text = "Ignite Your Network. Discover. Analyze. Optimize.";
        lblSlogan.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblVersion
        // 
        lblVersion.Location = new Point(10, 160);
        lblVersion.Name = "lblVersion";
        lblVersion.Size = new Size(480, 24);
        lblVersion.TabIndex = 3;
        lblVersion.Text = "Version 2027.1";
        lblVersion.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblDev
        // 
        lblDev.Location = new Point(10, 186);
        lblDev.Name = "lblDev";
        lblDev.RightToLeft = RightToLeft.Yes;
        lblDev.Size = new Size(480, 24);
        lblDev.TabIndex = 4;
        lblDev.Text = "توسعه دهنده : YasserDivar";
        lblDev.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblDesc
        // 
        lblDesc.Location = new Point(20, 214);
        lblDesc.Name = "lblDesc";
        lblDesc.RightToLeft = RightToLeft.Yes;
        lblDesc.Size = new Size(460, 216);
        lblDesc.TabIndex = 5;
        lblDesc.Text = resources.GetString("lblDesc.Text");
        // 
        // lblSite
        // 
        lblSite.LinkBehavior = LinkBehavior.HoverUnderline;
        lblSite.Location = new Point(10, 436);
        lblSite.Name = "lblSite";
        lblSite.Size = new Size(480, 26);
        lblSite.TabIndex = 1;
        lblSite.TabStop = true;
        lblSite.Text = "https://yasserdivar.ir/dnsphere/";
        lblSite.TextAlign = ContentAlignment.MiddleCenter;
        lblSite.LinkClicked += lblSite_LinkClicked;
        // 
        // boxKeys
        // 
        boxKeys.BorderColor = Color.FromArgb(189, 208, 249);
        boxKeys.Controls.Add(keys);
        boxKeys.FillColor = Color.FromArgb(237, 242, 253);
        boxKeys.Location = new Point(534, 20);
        boxKeys.Name = "boxKeys";
        boxKeys.Radius = 16;
        boxKeys.Role = ThemeRole.Adapters;
        boxKeys.Size = new Size(232, 470);
        boxKeys.StripeColor = Color.Empty;
        boxKeys.TabIndex = 3;
        // 
        // keys
        // 
        keys.Location = new Point(3, 3);
        keys.Name = "keys";
        keys.Size = new Size(226, 464);
        keys.TabIndex = 0;
        keys.TabStop = false;
        keys.Title = "";
        // 
        // btnUpdate
        // 
        btnUpdate.Busy = false;
        btnUpdate.Glyph = "";
        btnUpdate.Location = new Point(20, 508);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Primary = false;
        btnUpdate.Radius = 17;
        btnUpdate.Role = ThemeRole.Primary;
        btnUpdate.Size = new Size(330, 36);
        btnUpdate.TabIndex = 2;
        btnUpdate.Text = "بررسی بروزرسانی";
        btnUpdate.Click += btnUpdate_Click;
        // 
        // btnClose
        // 
        btnClose.Busy = false;
        btnClose.Glyph = "";
        btnClose.Location = new Point(366, 508);
        btnClose.Name = "btnClose";
        btnClose.Primary = true;
        btnClose.Radius = 17;
        btnClose.Role = ThemeRole.Primary;
        btnClose.Size = new Size(154, 36);
        btnClose.TabIndex = 1;
        btnClose.Text = "بستن";
        btnClose.Click += btnClose_Click;
        // 
        // AboutForm
        // 
        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(790, 640);
        Controls.Add(body);
        Name = "AboutForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "DNSphere";
        body.ResumeLayout(false);
        card.ResumeLayout(false);
        boxKeys.ResumeLayout(false);
        ResumeLayout(false);
    }

    private BodyPanel body;
    private BoxPanel card;
    private Label logo;
    private Label lblName;
    private Label lblSlogan;
    private Label lblVersion;
    private Label lblDev;
    private Label lblDesc;
    private LinkLabel lblSite;
    private BoxPanel boxKeys;
    private KeysView keys;
    private IconButton btnClose;
    private IconButton btnUpdate;
}
