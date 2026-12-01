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
        body = new BodyPanel();
        card = new BoxPanel();
        logo = new Label();
        lblName = new Label();
        lblSlogan = new Label();
        lblVersion = new Label();
        lblDev = new Label();
        lblDesc = new Label();
        lblSite = new LinkLabel();
        btnClose = new IconButton();
        btnUpdate = new IconButton();

        body.SuspendLayout();
        card.SuspendLayout();
        SuspendLayout();

        body.Location = new Point(2, 64);
        body.Size = new Size(540, 574);
        body.TabIndex = 0;

        card.Radius = 16;
        card.Location = new Point(20, 20);
        card.Size = new Size(500, 470);
        card.TabIndex = 0;

        logo.AutoSize = false;
        logo.Text = Icons.Globe;
        logo.TextAlign = ContentAlignment.MiddleCenter;
        logo.Location = new Point(214, 20);
        logo.Size = new Size(72, 72);

        lblName.AutoSize = false;
        lblName.Text = "DNSphere";
        lblName.TextAlign = ContentAlignment.MiddleCenter;
        lblName.Location = new Point(10, 104);
        lblName.Size = new Size(480, 28);

        lblSlogan.AutoSize = false;
        lblSlogan.Text = "Ignite Your Network. Discover. Analyze. Optimize.";
        lblSlogan.TextAlign = ContentAlignment.MiddleCenter;
        lblSlogan.Location = new Point(10, 134);
        lblSlogan.Size = new Size(480, 24);

        lblVersion.AutoSize = false;
        lblVersion.Text = "Version 2026.11";
        lblVersion.TextAlign = ContentAlignment.MiddleCenter;
        lblVersion.Location = new Point(10, 160);
        lblVersion.Size = new Size(480, 24);

        lblDev.AutoSize = false;
        lblDev.RightToLeft = RightToLeft.Yes;
        lblDev.Text = "توسعه دهنده : YasserDivar";
        lblDev.TextAlign = ContentAlignment.MiddleCenter;
        lblDev.Location = new Point(10, 186);
        lblDev.Size = new Size(480, 24);

        lblDesc.AutoSize = false;
        lblDesc.RightToLeft = RightToLeft.Yes;
        lblDesc.TextAlign = ContentAlignment.TopLeft;
        lblDesc.Location = new Point(20, 214);
        lblDesc.Size = new Size(460, 216);
        lblDesc.Text =
            "DNSphere ابزاری برای مشاهده و تنظیم سریع DNS روی کارت‌های شبکه است.\r\n\r\n" +
            "• نمایش کارت‌های شبکه‌ی فعال و غیرفعال\r\n" +
            "• انتخاب خودکار کارت متصل به اینترنت\r\n" +
            "• لیست DNSهای عمومی با بروزرسانی آنلاین\r\n" +
            "• پینگ و مرتب‌سازی DNSها بر اساس سرعت\r\n" +
            "• مدیریت لیست DNS شخصی (Import و Export)\r\n" +
            "• پاک‌سازی کش DNS (Flush DNS)";

        lblSite.AutoSize = false;
        lblSite.Text = "https://yasserdivar.ir/best-dns-configuration/";
        lblSite.TextAlign = ContentAlignment.MiddleCenter;
        lblSite.LinkBehavior = LinkBehavior.HoverUnderline;
        lblSite.Location = new Point(10, 436);
        lblSite.Size = new Size(480, 26);
        lblSite.TabIndex = 1;
        lblSite.TabStop = true;
        lblSite.LinkClicked += lblSite_LinkClicked;

        btnUpdate.Glyph = Icons.Refresh;
        btnUpdate.Primary = false;
        btnUpdate.Text = "بررسی بروزرسانی";
        btnUpdate.Radius = 17;
        btnUpdate.Location = new Point(60, 508);
        btnUpdate.Size = new Size(250, 36);
        btnUpdate.TabIndex = 2;
        btnUpdate.Click += btnUpdate_Click;

        btnClose.Glyph = Icons.Check;
        btnClose.Primary = true;
        btnClose.Text = "بستن";
        btnClose.Radius = 17;
        btnClose.Location = new Point(324, 508);
        btnClose.Size = new Size(160, 36);
        btnClose.TabIndex = 1;
        btnClose.Click += btnClose_Click;

        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(544, 640);
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "DNSphere";

        card.Controls.Add(logo);
        card.Controls.Add(lblName);
        card.Controls.Add(lblSlogan);
        card.Controls.Add(lblVersion);
        card.Controls.Add(lblDev);
        card.Controls.Add(lblDesc);
        card.Controls.Add(lblSite);

        body.Controls.Add(card);
        body.Controls.Add(btnUpdate);
        body.Controls.Add(btnClose);
        Controls.Add(body);

        card.ResumeLayout(false);
        body.ResumeLayout(false);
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
    private IconButton btnClose;
    private IconButton btnUpdate;
}
