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
        pnlBottom = new SolidPanel();
        pnlAbout = new SolidPanel();
        pnlTheme = new SolidPanel();
        themePicker = new ThemePicker();
        lblAdapters = new Label();
        frameAdapters = new BoxPanel();
        flowAdapters = new ThemeFlowPanel();
        lblDnsList = new Label();
        btnPingAll = new IconButton();
        btnDnsRefresh = new IconButton();
        frameDns = new BoxPanel();
        flowDns = new ThemeFlowPanel();
        boxActions = new BoxPanel();
        txtDns1 = new IconTextBox();
        txtDns2 = new IconTextBox();
        btnDefault = new IconButton();
        btnRefresh = new IconButton();
        btnReset = new IconButton();
        btnFlush = new IconButton();
        btnManage = new IconButton();
        btnAbout = new IconButton();
        btnApply = new IconButton();
        btnRestore = new IconButton();
        btnBest = new IconButton();
        btnLang = new IconButton();
        txtSearch = new SearchBox();
        statusStrip = new StatusStrip();
        lblStatusIcon = new ToolStripStatusLabel();
        lblStatus = new ToolStripStatusLabel();
        pnlBody.SuspendLayout();
        boxActions.SuspendLayout();
        SuspendLayout();

        pnlBody.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlBody.Location = new Point(2, 64);
        pnlBody.Size = new Size(968, 752);
        pnlBody.TabIndex = 0;

        btnAbout.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        btnAbout.Role = ThemeRole.Primary;
        btnAbout.Radius = 15;
        btnAbout.Glyph = Icons.Info;
        btnAbout.Text = "درباره";
        btnAbout.Location = new Point(16, 5);
        btnAbout.Size = new Size(104, 32);
        btnAbout.TabIndex = 7;
        btnAbout.Click += btnAbout_Click;

        pnlBottom.Dock = DockStyle.Bottom;
        pnlBottom.Height = 42;
        pnlBottom.Role = ThemeRole.Bar;

        pnlAbout.Dock = DockStyle.Left;
        pnlAbout.Width = 204;
        pnlAbout.Role = ThemeRole.Bar;

        pnlTheme.Dock = DockStyle.Right;
        pnlTheme.Width = 240;
        pnlTheme.Role = ThemeRole.Bar;

        themePicker.Dock = DockStyle.Fill;
        themePicker.TabIndex = 8;

        lblAdapters.AutoSize = false;
        lblAdapters.RightToLeft = RightToLeft.Yes;
        lblAdapters.TextAlign = ContentAlignment.MiddleLeft;
        lblAdapters.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblAdapters.Size = new Size(252, 24);
        lblAdapters.BackColor = Color.Transparent;
        lblAdapters.ForeColor = Color.FromArgb(91, 75, 200);
        lblAdapters.Location = new Point(700, 11);
        lblAdapters.Text = "کارت‌های شبکه";

        frameAdapters.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        frameAdapters.Role = ThemeRole.Adapters;
        frameAdapters.Radius = 16;
        frameAdapters.Location = new Point(16, 52);
        frameAdapters.Size = new Size(936, 250);
        frameAdapters.TabIndex = 0;

        flowAdapters.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        flowAdapters.AutoScroll = true;
        flowAdapters.FlowDirection = FlowDirection.TopDown;
        flowAdapters.WrapContents = false;
        flowAdapters.Padding = new Padding(4, 8, 0, 0);
        flowAdapters.Location = new Point(12, 6);
        flowAdapters.Size = new Size(924, 238);
        flowAdapters.TabIndex = 0;

        lblDnsList.AutoSize = false;
        lblDnsList.RightToLeft = RightToLeft.Yes;
        lblDnsList.TextAlign = ContentAlignment.MiddleLeft;
        lblDnsList.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblDnsList.Size = new Size(114, 24);
        lblDnsList.BackColor = Color.Transparent;
        lblDnsList.ForeColor = Color.FromArgb(13, 148, 136);
        lblDnsList.Location = new Point(838, 320);
        lblDnsList.Text = "DNSهای عمومی";

        btnDnsRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnDnsRefresh.Primary = true;
        btnDnsRefresh.Role = ThemeRole.Dns;
        btnDnsRefresh.Radius = 17;
        btnDnsRefresh.Glyph = Icons.Download;
        btnDnsRefresh.Text = "بروزرسانی لیست DNS";
        btnDnsRefresh.Location = new Point(16, 314);
        btnDnsRefresh.Size = new Size(172, 36);
        btnDnsRefresh.TabIndex = 1;
        btnDnsRefresh.Click += btnDnsRefresh_Click;

        btnPingAll.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnPingAll.Primary = false;
        btnPingAll.Role = ThemeRole.Dns;
        btnPingAll.Radius = 17;
        btnPingAll.Glyph = Icons.Speed;
        btnPingAll.Text = "پینگ همه و مرتب‌سازی";
        btnPingAll.Location = new Point(196, 314);
        btnPingAll.Size = new Size(178, 36);
        btnPingAll.TabIndex = 2;
        btnPingAll.Click += btnPingAll_Click;

        btnManage.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnManage.Primary = false;
        btnManage.Role = ThemeRole.Dns;
        btnManage.Radius = 17;
        btnManage.Glyph = Icons.Edit;
        btnManage.Text = "مدیریت لیست";
        btnManage.Location = new Point(382, 314);
        btnManage.Size = new Size(140, 36);
        btnManage.TabIndex = 8;
        btnManage.Click += btnManage_Click;

        btnBest.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnBest.Primary = false;
        btnBest.Role = ThemeRole.Dns;
        btnBest.Radius = 17;
        btnBest.Glyph = "\uE734";
        btnBest.Text = "بهترین DNS";
        btnBest.Location = new Point(530, 314);
        btnBest.Size = new Size(120, 36);
        btnBest.TabIndex = 9;
        btnBest.Click += btnBest_Click;

        txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        txtSearch.Location = new Point(658, 314);
        txtSearch.Size = new Size(168, 36);
        txtSearch.TabIndex = 10;
        txtSearch.TextChanged += txtSearch_TextChanged;

        btnRestore.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnRestore.Primary = false;
        btnRestore.Role = ThemeRole.Adapters;
        btnRestore.Radius = 17;
        btnRestore.Glyph = Icons.Restore;
        btnRestore.Text = "بازگشت DNS قبلی";
        btnRestore.Location = new Point(144, 5);
        btnRestore.Size = new Size(120, 36);
        btnRestore.TabIndex = 11;
        btnRestore.Click += btnRestore_Click;

        btnLang.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        btnLang.Role = ThemeRole.Primary;
        btnLang.Radius = 15;
        btnLang.Text = "EN";
        btnLang.Location = new Point(126, 5);
        btnLang.Size = new Size(62, 32);
        btnLang.TabIndex = 12;
        btnLang.Click += btnLang_Click;

        frameDns.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        frameDns.Role = ThemeRole.Dns;
        frameDns.Radius = 16;
        frameDns.Location = new Point(16, 358);
        frameDns.Size = new Size(936, 198);
        frameDns.TabIndex = 3;

        flowDns.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        flowDns.Role = ThemeRole.Dns;
        flowDns.AutoScroll = true;
        flowDns.FlowDirection = FlowDirection.LeftToRight;
        flowDns.WrapContents = true;
        flowDns.Padding = new Padding(4, 8, 0, 0);
        flowDns.Location = new Point(12, 6);
        flowDns.Size = new Size(924, 186);
        flowDns.TabIndex = 0;

        boxActions.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        boxActions.Role = ThemeRole.Actions;
        boxActions.Radius = 16;
        boxActions.Location = new Point(16, 566);
        boxActions.Size = new Size(936, 134);
        boxActions.TabIndex = 4;

        txtDns1.Hint = "Preferred DNS";
        txtDns1.Location = new Point(16, 14);
        txtDns1.Size = new Size(250, 48);
        txtDns1.TabIndex = 0;

        txtDns2.Hint = "Alternate DNS";
        txtDns2.Location = new Point(282, 14);
        txtDns2.Size = new Size(250, 48);
        txtDns2.TabIndex = 1;

        btnDefault.Glyph = Icons.Restore;
        btnDefault.Text = "مقادیر پیش‌فرض";
        btnDefault.Location = new Point(548, 20);
        btnDefault.Size = new Size(284, 36);
        btnDefault.TabIndex = 2;
        btnDefault.Click += btnDefault_Click;

        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnRefresh.Primary = false;
        btnRefresh.Role = ThemeRole.Adapters;
        btnRefresh.Radius = 17;
        btnRefresh.Glyph = Icons.Refresh;
        btnRefresh.Text = "بروزرسانی لیست";
        btnRefresh.Location = new Point(16, 5);
        btnRefresh.Size = new Size(120, 36);
        btnRefresh.TabIndex = 3;
        btnRefresh.Click += btnRefresh_Click;

        btnFlush.Glyph = Icons.Flush;
        btnFlush.Text = "Flush DNS";
        btnFlush.Location = new Point(174, 76);
        btnFlush.Size = new Size(150, 42);
        btnFlush.TabIndex = 6;
        btnFlush.Click += btnFlush_Click;

        btnReset.Glyph = Icons.Settings;
        btnReset.Text = "DNS خودکار (DHCP)";
        btnReset.Location = new Point(332, 76);
        btnReset.Size = new Size(200, 42);
        btnReset.TabIndex = 4;
        btnReset.Click += btnReset_Click;

        btnApply.Glyph = Icons.Check;
        btnApply.Primary = true;
        btnApply.Text = "اعمال DNS";
        btnApply.Location = new Point(548, 76);
        btnApply.Size = new Size(284, 42);
        btnApply.TabIndex = 5;
        btnApply.Click += btnApply_Click;

        statusStrip.Dock = DockStyle.Fill;
        statusStrip.AutoSize = false;
        statusStrip.SizingGrip = false;
        statusStrip.GripStyle = ToolStripGripStyle.Hidden;
        statusStrip.RightToLeft = RightToLeft.Yes;
        statusStrip.Padding = new Padding(28, 3, 28, 9);

        statusStrip.Items.Add(lblStatusIcon);
        statusStrip.Items.Add(lblStatus);
        statusStrip.TabIndex = 6;

        lblStatusIcon.Margin = new Padding(0, 3, 8, 2);
        lblStatusIcon.Text = "";

        lblStatus.Spring = true;
        lblStatus.RightToLeft = RightToLeft.Yes;
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        lblStatus.Text = "";

        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(972, 818);
        MinimumSize = new Size(972, 804);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "DNSphere";

        boxActions.Controls.Add(txtDns1);
        boxActions.Controls.Add(txtDns2);
        boxActions.Controls.Add(btnDefault);
        boxActions.Controls.Add(btnFlush);
        boxActions.Controls.Add(btnReset);
        boxActions.Controls.Add(btnApply);

        pnlBody.Controls.Add(btnRefresh);
        pnlBody.Controls.Add(btnRestore);
        pnlBody.Controls.Add(lblAdapters);
        frameAdapters.Controls.Add(flowAdapters);
        frameDns.Controls.Add(flowDns);

        pnlBody.Controls.Add(frameAdapters);
        pnlBody.Controls.Add(lblDnsList);
        pnlBody.Controls.Add(btnPingAll);
        pnlBody.Controls.Add(btnManage);
        pnlBody.Controls.Add(btnBest);
        pnlBody.Controls.Add(txtSearch);
        pnlBody.Controls.Add(btnDnsRefresh);
        pnlBody.Controls.Add(frameDns);
        pnlBody.Controls.Add(boxActions);
        pnlAbout.Controls.Add(btnAbout);
        pnlAbout.Controls.Add(btnLang);
        pnlBottom.Controls.Add(statusStrip);
        pnlTheme.Controls.Add(themePicker);
        pnlBottom.Controls.Add(pnlAbout);
        pnlBottom.Controls.Add(pnlTheme);
        pnlBody.Controls.Add(pnlBottom);

        Controls.Add(pnlBody);

        boxActions.ResumeLayout(false);
        pnlBody.ResumeLayout(false);
        pnlBody.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private BodyPanel pnlBody;
    private BoxPanel boxActions;
    private BoxPanel frameAdapters;
    private BoxPanel frameDns;
    private Label lblAdapters;
    private SolidPanel pnlBottom;
    private SolidPanel pnlAbout;
    private SolidPanel pnlTheme;
    private ThemePicker themePicker;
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
    private SearchBox txtSearch;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblStatusIcon;
    private ToolStripStatusLabel lblStatus;
}
