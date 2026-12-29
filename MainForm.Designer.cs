namespace DNSphere;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlBody = new BodyPanel();
        btnRefresh = new IconButton();
        btnRestore = new IconButton();
        lblAdapters = new Label();
        frameAdapters = new BoxPanel();
        flowAdapters = new ThemeFlowPanel();
        lblDnsList = new Label();
        btnPingAll = new IconButton();
        btnManage = new IconButton();
        btnBest = new IconButton();
        txtSearch = new SearchBox();
        btnView = new IconButton();
        progressDns = new ProgressLine();
        btnDnsRefresh = new IconButton();
        frameDns = new BoxPanel();
        flowDns = new ThemeFlowPanel();
        emptyDns = new EmptyView();
        boxActions = new BoxPanel();
        txtDns1 = new IconTextBox();
        txtDns2 = new IconTextBox();
        btnDefault = new IconButton();
        btnFlush = new IconButton();
        btnReset = new IconButton();
        btnApply = new IconButton();
        pnlBottom = new SolidPanel();
        pnlAbout = new SolidPanel();
        btnAbout = new IconButton();
        btnLang = new IconButton();
        btnProfiles = new IconButton();
        btnSettings = new IconButton();
        btnStats = new IconButton();
        btnCompare = new IconButton();
        statusStrip = new StatusStrip();
        lblStatusIcon = new ToolStripStatusLabel();
        lblStatus = new ToolStripStatusLabel();
        pnlBody.SuspendLayout();
        frameAdapters.SuspendLayout();
        frameDns.SuspendLayout();
        boxActions.SuspendLayout();
        pnlBottom.SuspendLayout();
        pnlAbout.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        // 
        // pnlBody
        // 
        pnlBody.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlBody.Controls.Add(btnRefresh);
        pnlBody.Controls.Add(btnRestore);
        pnlBody.Controls.Add(lblAdapters);
        pnlBody.Controls.Add(frameAdapters);
        pnlBody.Controls.Add(lblDnsList);
        pnlBody.Controls.Add(btnPingAll);
        pnlBody.Controls.Add(btnManage);
        pnlBody.Controls.Add(btnBest);
        pnlBody.Controls.Add(txtSearch);
        pnlBody.Controls.Add(btnView);
        pnlBody.Controls.Add(progressDns);
        pnlBody.Controls.Add(btnDnsRefresh);
        pnlBody.Controls.Add(frameDns);
        pnlBody.Controls.Add(boxActions);
        pnlBody.Controls.Add(pnlBottom);
        pnlBody.Location = new Point(2, 64);
        pnlBody.Name = "pnlBody";
        pnlBody.Size = new Size(968, 794);
        pnlBody.TabIndex = 0;
        // 
        // btnRefresh
        // 
        btnRefresh.Busy = false;
        btnRefresh.Glyph = "";
        btnRefresh.Location = new Point(16, 5);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Primary = false;
        btnRefresh.Radius = 17;
        btnRefresh.Role = ThemeRole.Adapters;
        btnRefresh.Size = new Size(120, 36);
        btnRefresh.TabIndex = 3;
        btnRefresh.Text = "بروزرسانی لیست";
        btnRefresh.Click += btnRefresh_Click;
        // 
        // btnRestore
        // 
        btnRestore.Busy = false;
        btnRestore.Glyph = "";
        btnRestore.Location = new Point(144, 5);
        btnRestore.Name = "btnRestore";
        btnRestore.Primary = false;
        btnRestore.Radius = 17;
        btnRestore.Role = ThemeRole.Adapters;
        btnRestore.Size = new Size(120, 36);
        btnRestore.TabIndex = 11;
        btnRestore.Text = "بازگشت DNS قبلی";
        btnRestore.Click += btnRestore_Click;
        // 
        // lblAdapters
        // 
        lblAdapters.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblAdapters.BackColor = Color.Transparent;
        lblAdapters.ForeColor = Color.FromArgb(91, 75, 200);
        lblAdapters.Location = new Point(700, 11);
        lblAdapters.Name = "lblAdapters";
        lblAdapters.RightToLeft = RightToLeft.Yes;
        lblAdapters.Size = new Size(252, 24);
        lblAdapters.TabIndex = 12;
        lblAdapters.Tag = "medium";
        lblAdapters.Text = "کارت‌های شبکه";
        lblAdapters.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // frameAdapters
        // 
        frameAdapters.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        frameAdapters.BorderColor = Color.FromArgb(189, 208, 249);
        frameAdapters.Controls.Add(flowAdapters);
        frameAdapters.FillColor = Color.FromArgb(237, 242, 253);
        frameAdapters.Location = new Point(16, 52);
        frameAdapters.Name = "frameAdapters";
        frameAdapters.Radius = 16;
        frameAdapters.Role = ThemeRole.Adapters;
        frameAdapters.Size = new Size(936, 250);
        frameAdapters.StripeColor = Color.Empty;
        frameAdapters.TabIndex = 0;
        // 
        // flowAdapters
        // 
        flowAdapters.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        flowAdapters.AutoScroll = true;
        flowAdapters.FillColor = Color.FromArgb(237, 242, 253);
        flowAdapters.FlowDirection = FlowDirection.TopDown;
        flowAdapters.Location = new Point(12, 6);
        flowAdapters.Name = "flowAdapters";
        flowAdapters.Padding = new Padding(4, 8, 0, 0);
        flowAdapters.Role = ThemeRole.Adapters;
        flowAdapters.Size = new Size(924, 238);
        flowAdapters.TabIndex = 0;
        flowAdapters.WrapContents = false;
        // 
        // lblDnsList
        // 
        lblDnsList.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblDnsList.BackColor = Color.Transparent;
        lblDnsList.ForeColor = Color.FromArgb(13, 148, 136);
        lblDnsList.Location = new Point(838, 320);
        lblDnsList.Name = "lblDnsList";
        lblDnsList.RightToLeft = RightToLeft.Yes;
        lblDnsList.Size = new Size(114, 24);
        lblDnsList.TabIndex = 13;
        lblDnsList.Tag = "medium";
        lblDnsList.Text = "DNSهای عمومی";
        lblDnsList.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnPingAll
        // 
        btnPingAll.Busy = false;
        btnPingAll.Glyph = "";
        btnPingAll.Location = new Point(196, 314);
        btnPingAll.Name = "btnPingAll";
        btnPingAll.Primary = false;
        btnPingAll.Radius = 17;
        btnPingAll.Role = ThemeRole.Dns;
        btnPingAll.Size = new Size(178, 36);
        btnPingAll.TabIndex = 2;
        btnPingAll.Text = "پینگ همه و مرتب‌سازی";
        btnPingAll.Click += btnPingAll_Click;
        // 
        // btnManage
        // 
        btnManage.Busy = false;
        btnManage.Glyph = "";
        btnManage.Location = new Point(382, 314);
        btnManage.Name = "btnManage";
        btnManage.Primary = false;
        btnManage.Radius = 17;
        btnManage.Role = ThemeRole.Dns;
        btnManage.Size = new Size(140, 36);
        btnManage.TabIndex = 8;
        btnManage.Text = "مدیریت لیست";
        btnManage.Click += btnManage_Click;
        // 
        // btnBest
        // 
        btnBest.Busy = false;
        btnBest.Glyph = "";
        btnBest.Location = new Point(530, 314);
        btnBest.Name = "btnBest";
        btnBest.Primary = false;
        btnBest.Radius = 17;
        btnBest.Role = ThemeRole.Dns;
        btnBest.Size = new Size(120, 36);
        btnBest.TabIndex = 9;
        btnBest.Text = "بهترین DNS";
        btnBest.Click += btnBest_Click;
        // 
        // txtSearch
        // 
        txtSearch.Hint = "";
        txtSearch.Location = new Point(658, 314);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(128, 36);
        txtSearch.TabIndex = 10;
        txtSearch.TextChanged += txtSearch_TextChanged;
        // 
        // btnView
        // 
        btnView.Busy = false;
        btnView.Glyph = "";
        btnView.Location = new Point(794, 314);
        btnView.Name = "btnView";
        btnView.Primary = false;
        btnView.Radius = 17;
        btnView.Role = ThemeRole.Dns;
        btnView.Size = new Size(36, 36);
        btnView.TabIndex = 11;
        btnView.Click += btnView_Click;
        // 
        // progressDns
        // 
        progressDns.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        progressDns.Location = new Point(16, 353);
        progressDns.Name = "progressDns";
        progressDns.Role = ThemeRole.Dns;
        progressDns.Running = false;
        progressDns.Size = new Size(936, 3);
        progressDns.TabIndex = 14;
        progressDns.TabStop = false;
        progressDns.Visible = false;
        // 
        // btnDnsRefresh
        // 
        btnDnsRefresh.Busy = false;
        btnDnsRefresh.Glyph = "";
        btnDnsRefresh.Location = new Point(16, 314);
        btnDnsRefresh.Name = "btnDnsRefresh";
        btnDnsRefresh.Primary = true;
        btnDnsRefresh.Radius = 17;
        btnDnsRefresh.Role = ThemeRole.Dns;
        btnDnsRefresh.Size = new Size(172, 36);
        btnDnsRefresh.TabIndex = 1;
        btnDnsRefresh.Text = "بروزرسانی لیست DNS";
        btnDnsRefresh.Click += btnDnsRefresh_Click;
        // 
        // frameDns
        // 
        frameDns.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        frameDns.BorderColor = Color.FromArgb(179, 218, 238);
        frameDns.Controls.Add(flowDns);
        frameDns.Controls.Add(emptyDns);
        frameDns.FillColor = Color.FromArgb(234, 245, 250);
        frameDns.Location = new Point(16, 358);
        frameDns.Name = "frameDns";
        frameDns.Radius = 16;
        frameDns.Role = ThemeRole.Dns;
        frameDns.Size = new Size(936, 198);
        frameDns.StripeColor = Color.Empty;
        frameDns.TabIndex = 3;
        // 
        // flowDns
        // 
        flowDns.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        flowDns.AutoScroll = true;
        flowDns.FillColor = Color.FromArgb(234, 245, 250);
        flowDns.Location = new Point(12, 6);
        flowDns.Name = "flowDns";
        flowDns.Padding = new Padding(4, 8, 0, 0);
        flowDns.Role = ThemeRole.Dns;
        flowDns.Size = new Size(924, 186);
        flowDns.TabIndex = 0;
        // 
        // emptyDns
        // 
        emptyDns.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        emptyDns.Glyph = "";
        emptyDns.Location = new Point(12, 6);
        emptyDns.Name = "emptyDns";
        emptyDns.Role = ThemeRole.Dns;
        emptyDns.Size = new Size(924, 186);
        emptyDns.TabIndex = 1;
        emptyDns.TabStop = false;
        emptyDns.Visible = false;
        // 
        // boxActions
        // 
        boxActions.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        boxActions.BorderColor = Color.FromArgb(189, 208, 249);
        boxActions.Controls.Add(txtDns1);
        boxActions.Controls.Add(txtDns2);
        boxActions.Controls.Add(btnDefault);
        boxActions.Controls.Add(btnFlush);
        boxActions.Controls.Add(btnReset);
        boxActions.Controls.Add(btnApply);
        boxActions.FillColor = Color.FromArgb(237, 242, 253);
        boxActions.Location = new Point(16, 566);
        boxActions.Name = "boxActions";
        boxActions.Radius = 16;
        boxActions.Role = ThemeRole.Actions;
        boxActions.Size = new Size(936, 134);
        boxActions.StripeColor = Color.Empty;
        boxActions.TabIndex = 4;
        // 
        // txtDns1
        // 
        txtDns1.Glyph = "";
        txtDns1.Hint = "Preferred DNS";
        txtDns1.Location = new Point(16, 14);
        txtDns1.Name = "txtDns1";
        txtDns1.Size = new Size(250, 48);
        txtDns1.TabIndex = 0;
        // 
        // txtDns2
        // 
        txtDns2.Glyph = "";
        txtDns2.Hint = "Alternate DNS";
        txtDns2.Location = new Point(282, 14);
        txtDns2.Name = "txtDns2";
        txtDns2.Size = new Size(250, 48);
        txtDns2.TabIndex = 1;
        // 
        // btnDefault
        // 
        btnDefault.Busy = false;
        btnDefault.Glyph = "";
        btnDefault.Location = new Point(548, 20);
        btnDefault.Name = "btnDefault";
        btnDefault.Primary = false;
        btnDefault.Radius = 8;
        btnDefault.Role = ThemeRole.Primary;
        btnDefault.Size = new Size(284, 36);
        btnDefault.TabIndex = 2;
        btnDefault.Text = "مقادیر پیش‌فرض";
        btnDefault.Click += btnDefault_Click;
        // 
        // btnFlush
        // 
        btnFlush.Busy = false;
        btnFlush.Glyph = "";
        btnFlush.Location = new Point(174, 76);
        btnFlush.Name = "btnFlush";
        btnFlush.Primary = false;
        btnFlush.Radius = 8;
        btnFlush.Role = ThemeRole.Primary;
        btnFlush.Size = new Size(150, 42);
        btnFlush.TabIndex = 6;
        btnFlush.Text = "Flush DNS";
        btnFlush.Click += btnFlush_Click;
        // 
        // btnReset
        // 
        btnReset.Busy = false;
        btnReset.Glyph = "";
        btnReset.Location = new Point(332, 76);
        btnReset.Name = "btnReset";
        btnReset.Primary = false;
        btnReset.Radius = 8;
        btnReset.Role = ThemeRole.Primary;
        btnReset.Size = new Size(200, 42);
        btnReset.TabIndex = 4;
        btnReset.Text = "DNS خودکار (DHCP)";
        btnReset.Click += btnReset_Click;
        // 
        // btnApply
        // 
        btnApply.Busy = false;
        btnApply.Glyph = "";
        btnApply.Location = new Point(548, 76);
        btnApply.Name = "btnApply";
        btnApply.Primary = true;
        btnApply.Radius = 8;
        btnApply.Role = ThemeRole.Primary;
        btnApply.Size = new Size(284, 42);
        btnApply.TabIndex = 5;
        btnApply.Text = "اعمال DNS";
        btnApply.Click += btnApply_Click;
        // 
        // pnlBottom
        // 
        pnlBottom.Controls.Add(pnlAbout);
        pnlBottom.Controls.Add(statusStrip);
        pnlBottom.Dock = DockStyle.Bottom;
        pnlBottom.FillColor = Color.FromArgb(224, 233, 250);
        pnlBottom.Location = new Point(0, 710);
        pnlBottom.Name = "pnlBottom";
        pnlBottom.Role = ThemeRole.Bar;
        pnlBottom.Size = new Size(968, 84);
        pnlBottom.TabIndex = 15;
        // 
        // pnlAbout
        // 
        pnlAbout.Controls.Add(btnAbout);
        pnlAbout.Controls.Add(btnLang);
        pnlAbout.Controls.Add(btnProfiles);
        pnlAbout.Controls.Add(btnSettings);
        pnlAbout.Controls.Add(btnStats);
        pnlAbout.Controls.Add(btnCompare);
        pnlAbout.Dock = DockStyle.Fill;
        pnlAbout.FillColor = Color.FromArgb(224, 233, 250);
        pnlAbout.Location = new Point(0, 0);
        pnlAbout.Name = "pnlAbout";
        pnlAbout.Role = ThemeRole.Bar;
        pnlAbout.Size = new Size(968, 42);
        pnlAbout.TabIndex = 0;
        // 
        // btnAbout
        // 
        btnAbout.Busy = false;
        btnAbout.Glyph = "";
        btnAbout.Location = new Point(10, 5);
        btnAbout.Name = "btnAbout";
        btnAbout.Primary = false;
        btnAbout.Radius = 15;
        btnAbout.Role = ThemeRole.Primary;
        btnAbout.Size = new Size(84, 32);
        btnAbout.TabIndex = 7;
        btnAbout.Text = "درباره";
        btnAbout.Click += btnAbout_Click;
        // 
        // btnLang
        // 
        btnLang.Busy = false;
        btnLang.Glyph = "";
        btnLang.Location = new Point(98, 5);
        btnLang.Name = "btnLang";
        btnLang.Primary = false;
        btnLang.Radius = 15;
        btnLang.Role = ThemeRole.Primary;
        btnLang.Size = new Size(52, 32);
        btnLang.TabIndex = 12;
        btnLang.Text = "EN";
        btnLang.Click += btnLang_Click;
        // 
        // btnProfiles
        // 
        btnProfiles.Busy = false;
        btnProfiles.Glyph = "";
        btnProfiles.Location = new Point(155, 5);
        btnProfiles.Name = "btnProfiles";
        btnProfiles.Primary = false;
        btnProfiles.Radius = 15;
        btnProfiles.Role = ThemeRole.Primary;
        btnProfiles.Size = new Size(120, 32);
        btnProfiles.TabIndex = 13;
        btnProfiles.Text = "پروفایل‌ها";
        btnProfiles.Click += btnProfiles_Click;
        // 
        // btnSettings
        // 
        btnSettings.Busy = false;
        btnSettings.Glyph = "";
        btnSettings.Location = new Point(281, 5);
        btnSettings.Name = "btnSettings";
        btnSettings.Primary = false;
        btnSettings.Radius = 15;
        btnSettings.Role = ThemeRole.Primary;
        btnSettings.Size = new Size(120, 32);
        btnSettings.TabIndex = 14;
        btnSettings.Text = "تنظیمات";
        btnSettings.Click += btnSettings_Click;
        // 
        // btnStats
        // 
        btnStats.Busy = false;
        btnStats.Glyph = "";
        btnStats.Location = new Point(404, 5);
        btnStats.Name = "btnStats";
        btnStats.Primary = false;
        btnStats.Radius = 15;
        btnStats.Role = ThemeRole.Primary;
        btnStats.Size = new Size(120, 32);
        btnStats.TabIndex = 15;
        btnStats.Text = "آمار";
        btnStats.Click += btnStats_Click;
        // 
        // btnCompare
        // 
        btnCompare.Busy = false;
        btnCompare.Glyph = "";
        btnCompare.Location = new Point(530, 5);
        btnCompare.Name = "btnCompare";
        btnCompare.Primary = false;
        btnCompare.Radius = 15;
        btnCompare.Role = ThemeRole.Primary;
        btnCompare.Size = new Size(120, 32);
        btnCompare.TabIndex = 16;
        btnCompare.Text = "مقایسه";
        btnCompare.Click += btnCompare_Click;
        // 
        // statusStrip
        // 
        statusStrip.AutoSize = false;
        statusStrip.Items.AddRange(new ToolStripItem[] { lblStatusIcon, lblStatus });
        statusStrip.Location = new Point(0, 42);
        statusStrip.Name = "statusStrip";
        statusStrip.Padding = new Padding(28, 3, 28, 9);
        statusStrip.RightToLeft = RightToLeft.Yes;
        statusStrip.Size = new Size(968, 42);
        statusStrip.SizingGrip = false;
        statusStrip.TabIndex = 6;
        // 
        // lblStatusIcon
        // 
        lblStatusIcon.Margin = new Padding(0, 3, 8, 2);
        lblStatusIcon.Name = "lblStatusIcon";
        lblStatusIcon.Size = new Size(0, 25);
        // 
        // lblStatus
        // 
        lblStatus.Name = "lblStatus";
        lblStatus.RightToLeft = RightToLeft.Yes;
        lblStatus.Size = new Size(904, 25);
        lblStatus.Spring = true;
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // MainForm
        // 
        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(972, 860);
        Controls.Add(pnlBody);
        MinimumSize = new Size(972, 846);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "DNSphere";
        Shown += MainForm_Shown;
        pnlBody.ResumeLayout(false);
        frameAdapters.ResumeLayout(false);
        frameDns.ResumeLayout(false);
        boxActions.ResumeLayout(false);
        pnlBottom.ResumeLayout(false);
        pnlAbout.ResumeLayout(false);
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
    }

    private BodyPanel pnlBody;
    private BoxPanel boxActions;
    private BoxPanel frameAdapters;
    private BoxPanel frameDns;
    private Label lblAdapters;
    private SolidPanel pnlBottom;
    private SolidPanel pnlAbout;
    private ThemeFlowPanel flowAdapters;
    private Label lblDnsList;
    private IconButton btnPingAll;
    private IconButton btnDnsRefresh;
    private ThemeFlowPanel flowDns;
    private IconTextBox txtDns1;
    private IconTextBox txtDns2;
    private IconButton btnDefault;
    private IconButton btnRefresh;
    private IconButton btnReset;
    private IconButton btnFlush;
    private IconButton btnManage;
    private IconButton btnAbout;
    private IconButton btnApply;
    private IconButton btnRestore;
    private IconButton btnBest;
    private IconButton btnLang;
    private IconButton btnProfiles;
    private IconButton btnSettings;
    private IconButton btnStats;
    private IconButton btnCompare;
    private SearchBox txtSearch;
    private IconButton btnView;
    private ProgressLine progressDns;
    private EmptyView emptyDns;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblStatusIcon;
    private ToolStripStatusLabel lblStatus;
}
