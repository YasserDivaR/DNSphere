namespace DNSphere;

partial class HistoryForm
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
        lblName = new Label();
        tileAvg = new StatTile();
        tileBest = new StatTile();
        tileWorst = new StatTile();
        tileFail = new StatTile();
        chart = new PingChart();
        btnLive = new IconButton();
        btnClose = new IconButton();

        body.SuspendLayout();
        card.SuspendLayout();
        SuspendLayout();

        body.Location = new Point(2, 64);
        body.Size = new Size(540, 386);
        body.TabIndex = 0;

        card.Radius = 16;
        card.Location = new Point(20, 20);
        card.Size = new Size(500, 296);
        card.TabIndex = 0;

        lblName.Tag = "medium";
        lblName.AutoSize = false;
        lblName.Location = new Point(16, 12);
        lblName.Size = new Size(468, 26);
        lblName.Text = "DNS";

        tileAvg.Location = new Point(16, 46);
        tileAvg.Size = new Size(111, 52);
        tileAvg.TabIndex = 0;

        tileBest.Location = new Point(135, 46);
        tileBest.Size = new Size(111, 52);
        tileBest.TabIndex = 1;

        tileWorst.Location = new Point(254, 46);
        tileWorst.Size = new Size(111, 52);
        tileWorst.TabIndex = 2;

        tileFail.Location = new Point(373, 46);
        tileFail.Size = new Size(111, 52);
        tileFail.TabIndex = 3;

        chart.Location = new Point(16, 108);
        chart.Size = new Size(468, 174);
        chart.TabIndex = 0;

        btnLive.Glyph = Icons.Speed;
        btnLive.Role = ThemeRole.Dns;
        btnLive.Text = "نمودار زنده";
        btnLive.Radius = 17;
        btnLive.Location = new Point(110, 336);
        btnLive.Size = new Size(150, 36);
        btnLive.TabIndex = 2;
        btnLive.Click += btnLive_Click;

        btnClose.Glyph = Icons.Check;
        btnClose.Primary = true;
        btnClose.Text = "بستن";
        btnClose.Radius = 17;
        btnClose.Location = new Point(270, 336);
        btnClose.Size = new Size(160, 36);
        btnClose.TabIndex = 1;
        btnClose.Click += btnClose_Click;

        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(544, 452);
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = " ";

        card.Controls.Add(lblName);
        card.Controls.Add(tileAvg);
        card.Controls.Add(tileBest);
        card.Controls.Add(tileWorst);
        card.Controls.Add(tileFail);
        card.Controls.Add(chart);

        body.Controls.Add(card);
        body.Controls.Add(btnLive);
        body.Controls.Add(btnClose);
        Controls.Add(body);

        card.ResumeLayout(false);
        body.ResumeLayout(false);
        ResumeLayout(false);
    }

    private BodyPanel body;
    private BoxPanel card;
    private Label lblName;
    private StatTile tileAvg;
    private StatTile tileBest;
    private StatTile tileWorst;
    private StatTile tileFail;
    private PingChart chart;
    private IconButton btnLive;
    private IconButton btnClose;
}
