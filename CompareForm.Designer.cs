namespace DNSphere;

partial class CompareForm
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
        cardOpts = new BoxPanel();
        cardChart = new BoxPanel();
        lblOpt = new Label();
        lblScope = new Label();
        lblRepeat = new Label();
        btnTop = new IconButton();
        btnAll = new IconButton();
        btnRep1 = new IconButton();
        btnRep3 = new IconButton();
        btnRep5 = new IconButton();
        lblRes = new Label();
        lblProg = new Label();
        frameChart = new BoxPanel();
        flowChart = new ThemeFlowPanel();
        chart = new CompareChart();
        lblStatus = new Label();
        btnStart = new IconButton();
        btnApply = new IconButton();
        btnClose = new IconButton();

        body.SuspendLayout();
        cardOpts.SuspendLayout();
        cardChart.SuspendLayout();
        SuspendLayout();

        body.Location = new Point(2, 64);
        body.Size = new Size(676, 640);
        body.TabIndex = 0;

        cardOpts.Radius = 16;
        cardOpts.Location = new Point(16, 16);
        cardOpts.Size = new Size(644, 138);
        cardOpts.TabIndex = 0;

        lblOpt.Tag = "medium";
        lblOpt.AutoSize = false;
        lblOpt.Location = new Point(16, 10);
        lblOpt.Size = new Size(612, 24);
        lblOpt.Text = "";

        lblScope.AutoSize = false;
        lblScope.Location = new Point(16, 48);
        lblScope.Size = new Size(150, 28);
        lblScope.Text = "";

        lblRepeat.AutoSize = false;
        lblRepeat.Location = new Point(16, 92);
        lblRepeat.Size = new Size(150, 28);
        lblRepeat.Text = "";

        btnTop.Role = ThemeRole.Dns;
        btnTop.Radius = 15;
        btnTop.Text = "10";
        btnTop.Location = new Point(176, 44);
        btnTop.Size = new Size(140, 34);
        btnTop.TabIndex = 1;
        btnTop.Click += btnScope_Click;

        btnAll.Role = ThemeRole.Dns;
        btnAll.Radius = 15;
        btnAll.Text = "All";
        btnAll.Location = new Point(324, 44);
        btnAll.Size = new Size(120, 34);
        btnAll.TabIndex = 2;
        btnAll.Click += btnScope_Click;

        btnRep1.Role = ThemeRole.Dns;
        btnRep1.Radius = 15;
        btnRep1.Text = "1";
        btnRep1.Location = new Point(176, 88);
        btnRep1.Size = new Size(90, 34);
        btnRep1.TabIndex = 3;
        btnRep1.Click += btnRep_Click;

        btnRep3.Role = ThemeRole.Dns;
        btnRep3.Radius = 15;
        btnRep3.Text = "3";
        btnRep3.Location = new Point(274, 88);
        btnRep3.Size = new Size(90, 34);
        btnRep3.TabIndex = 4;
        btnRep3.Click += btnRep_Click;

        btnRep5.Role = ThemeRole.Dns;
        btnRep5.Radius = 15;
        btnRep5.Text = "5";
        btnRep5.Location = new Point(372, 88);
        btnRep5.Size = new Size(90, 34);
        btnRep5.TabIndex = 5;
        btnRep5.Click += btnRep_Click;

        cardChart.Radius = 16;
        cardChart.Location = new Point(16, 170);
        cardChart.Size = new Size(644, 400);
        cardChart.TabIndex = 1;

        lblRes.Tag = "medium";
        lblRes.AutoSize = false;
        lblRes.Location = new Point(16, 10);
        lblRes.Size = new Size(480, 24);
        lblRes.Text = "";

        lblProg.AutoSize = false;
        lblProg.Location = new Point(504, 10);
        lblProg.Size = new Size(124, 24);
        lblProg.Text = "";

        frameChart.Role = ThemeRole.Dns;
        frameChart.Radius = 10;
        frameChart.Location = new Point(16, 44);
        frameChart.Size = new Size(612, 316);
        frameChart.TabIndex = 0;

        flowChart.Role = ThemeRole.Dns;
        flowChart.AutoScroll = true;
        flowChart.FlowDirection = FlowDirection.TopDown;
        flowChart.WrapContents = false;
        flowChart.Padding = new Padding(0);
        flowChart.Location = new Point(4, 4);
        flowChart.Size = new Size(604, 308);
        flowChart.TabIndex = 0;

        chart.Margin = new Padding(0);
        chart.Size = new Size(587, 308);
        chart.TabIndex = 0;

        lblStatus.AutoSize = false;
        lblStatus.Location = new Point(16, 366);
        lblStatus.Size = new Size(612, 24);
        lblStatus.Text = "";

        btnStart.Primary = true;
        btnStart.Role = ThemeRole.Actions;
        btnStart.Glyph = Icons.Speed;
        btnStart.Text = "شروع تست";
        btnStart.Radius = 17;
        btnStart.Location = new Point(83, 588);
        btnStart.Size = new Size(170, 36);
        btnStart.TabIndex = 2;
        btnStart.Click += btnStart_Click;

        btnApply.Role = ThemeRole.Dns;
        btnApply.Glyph = Icons.Check;
        btnApply.Text = "اعمال سریع‌ترین";
        btnApply.Radius = 17;
        btnApply.Location = new Point(263, 588);
        btnApply.Size = new Size(190, 36);
        btnApply.TabIndex = 3;
        btnApply.Enabled = false;
        btnApply.Click += btnApply_Click;

        btnClose.Role = ThemeRole.Primary;
        btnClose.Text = "بستن";
        btnClose.Radius = 17;
        btnClose.Location = new Point(463, 588);
        btnClose.Size = new Size(130, 36);
        btnClose.TabIndex = 4;
        btnClose.Click += btnClose_Click;

        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(680, 706);
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = " ";

        cardOpts.Controls.Add(lblOpt);
        cardOpts.Controls.Add(lblScope);
        cardOpts.Controls.Add(btnTop);
        cardOpts.Controls.Add(btnAll);
        cardOpts.Controls.Add(lblRepeat);
        cardOpts.Controls.Add(btnRep1);
        cardOpts.Controls.Add(btnRep3);
        cardOpts.Controls.Add(btnRep5);

        cardChart.Controls.Add(lblRes);
        cardChart.Controls.Add(lblProg);
        flowChart.Controls.Add(chart);
        frameChart.Controls.Add(flowChart);
        cardChart.Controls.Add(frameChart);
        cardChart.Controls.Add(lblStatus);

        body.Controls.Add(cardOpts);
        body.Controls.Add(cardChart);
        body.Controls.Add(btnStart);
        body.Controls.Add(btnApply);
        body.Controls.Add(btnClose);
        Controls.Add(body);

        cardChart.ResumeLayout(false);
        cardOpts.ResumeLayout(false);
        body.ResumeLayout(false);
        ResumeLayout(false);
    }

    private BodyPanel body;
    private BoxPanel cardOpts;
    private BoxPanel cardChart;
    private Label lblOpt;
    private Label lblScope;
    private Label lblRepeat;
    private IconButton btnTop;
    private IconButton btnAll;
    private IconButton btnRep1;
    private IconButton btnRep3;
    private IconButton btnRep5;
    private Label lblRes;
    private Label lblProg;
    private BoxPanel frameChart;
    private ThemeFlowPanel flowChart;
    private CompareChart chart;
    private Label lblStatus;
    private IconButton btnStart;
    private IconButton btnApply;
    private IconButton btnClose;
}
