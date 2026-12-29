namespace DNSphere;

partial class StatsForm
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
        cardWeek = new BoxPanel();
        lblWeek = new Label();
        cardTop = new BoxPanel();
        lblTop = new Label();
        cardBest = new BoxPanel();
        lblBest = new Label();
        cardEvents = new BoxPanel();
        lblEvents = new Label();
        tileApplies = new StatTile();
        tileTests = new StatTile();
        tileAvg = new StatTile();
        tileFast = new StatTile();
        tileSlow = new StatTile();
        tileRollbacks = new StatTile();
        tileExternal = new StatTile();
        tileTimeouts = new StatTile();
        barTop = new BarList();
        btnClear = new IconButton();
        btnClose = new IconButton();

        body.SuspendLayout();
        cardWeek.SuspendLayout();
        cardTop.SuspendLayout();
        cardBest.SuspendLayout();
        cardEvents.SuspendLayout();
        SuspendLayout();

        body.Location = new Point(2, 64);
        body.Size = new Size(616, 660);
        body.TabIndex = 0;

        cardWeek.Radius = 16;
        cardWeek.Location = new Point(16, 16);
        cardWeek.Size = new Size(584, 108);
        cardWeek.TabIndex = 0;

        lblWeek.Tag = "medium";
        lblWeek.AutoSize = false;
        lblWeek.Location = new Point(16, 10);
        lblWeek.Size = new Size(552, 24);
        lblWeek.Text = "";

        cardTop.Radius = 16;
        cardTop.Location = new Point(16, 140);
        cardTop.Size = new Size(584, 176);
        cardTop.TabIndex = 1;

        lblTop.Tag = "medium";
        lblTop.AutoSize = false;
        lblTop.Location = new Point(16, 10);
        lblTop.Size = new Size(552, 24);
        lblTop.Text = "";

        cardBest.Radius = 16;
        cardBest.Location = new Point(16, 332);
        cardBest.Size = new Size(584, 128);
        cardBest.TabIndex = 2;

        lblBest.Tag = "medium";
        lblBest.AutoSize = false;
        lblBest.Location = new Point(16, 10);
        lblBest.Size = new Size(552, 24);
        lblBest.Text = "";

        cardEvents.Radius = 16;
        cardEvents.Location = new Point(16, 476);
        cardEvents.Size = new Size(584, 108);
        cardEvents.TabIndex = 3;

        lblEvents.Tag = "medium";
        lblEvents.AutoSize = false;
        lblEvents.Location = new Point(16, 10);
        lblEvents.Size = new Size(552, 24);
        lblEvents.Text = "";

        tileApplies.Location = new Point(16, 46);
        tileApplies.Size = new Size(178, 52);
        tileApplies.TabIndex = 0;

        tileTests.Location = new Point(203, 46);
        tileTests.Size = new Size(178, 52);
        tileTests.TabIndex = 1;

        tileAvg.Location = new Point(390, 46);
        tileAvg.Size = new Size(178, 52);
        tileAvg.TabIndex = 2;

        tileFast.Location = new Point(16, 46);
        tileFast.Size = new Size(271, 70);
        tileFast.TabIndex = 3;

        tileSlow.Location = new Point(297, 46);
        tileSlow.Size = new Size(271, 70);
        tileSlow.TabIndex = 4;

        tileRollbacks.Location = new Point(16, 46);
        tileRollbacks.Size = new Size(178, 52);
        tileRollbacks.TabIndex = 5;

        tileExternal.Location = new Point(203, 46);
        tileExternal.Size = new Size(178, 52);
        tileExternal.TabIndex = 6;

        tileTimeouts.Location = new Point(390, 46);
        tileTimeouts.Size = new Size(178, 52);
        tileTimeouts.TabIndex = 7;

        barTop.Location = new Point(16, 44);
        barTop.Size = new Size(552, 120);
        barTop.TabIndex = 0;

        btnClear.Role = ThemeRole.Danger;
        btnClear.Glyph = Icons.Delete;
        btnClear.Text = "پاک‌کردن آمار";
        btnClear.Radius = 17;
        btnClear.Location = new Point(132, 600);
        btnClear.Size = new Size(180, 36);
        btnClear.TabIndex = 4;
        btnClear.Click += btnClear_Click;

        btnClose.Primary = true;
        btnClose.Role = ThemeRole.Actions;
        btnClose.Glyph = Icons.Check;
        btnClose.Text = "بستن";
        btnClose.Radius = 17;
        btnClose.Location = new Point(324, 600);
        btnClose.Size = new Size(160, 36);
        btnClose.TabIndex = 5;
        btnClose.Click += btnClose_Click;

        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(620, 726);
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = " ";

        cardWeek.Controls.Add(lblWeek);
        cardWeek.Controls.Add(tileApplies);
        cardWeek.Controls.Add(tileTests);
        cardWeek.Controls.Add(tileAvg);

        cardTop.Controls.Add(lblTop);
        cardTop.Controls.Add(barTop);

        cardBest.Controls.Add(lblBest);
        cardBest.Controls.Add(tileFast);
        cardBest.Controls.Add(tileSlow);

        cardEvents.Controls.Add(lblEvents);
        cardEvents.Controls.Add(tileRollbacks);
        cardEvents.Controls.Add(tileExternal);
        cardEvents.Controls.Add(tileTimeouts);

        body.Controls.Add(cardWeek);
        body.Controls.Add(cardTop);
        body.Controls.Add(cardBest);
        body.Controls.Add(cardEvents);
        body.Controls.Add(btnClear);
        body.Controls.Add(btnClose);
        Controls.Add(body);

        cardEvents.ResumeLayout(false);
        cardBest.ResumeLayout(false);
        cardTop.ResumeLayout(false);
        cardWeek.ResumeLayout(false);
        body.ResumeLayout(false);
        ResumeLayout(false);
    }

    private BodyPanel body;
    private BoxPanel cardWeek;
    private Label lblWeek;
    private BoxPanel cardTop;
    private Label lblTop;
    private BoxPanel cardBest;
    private Label lblBest;
    private BoxPanel cardEvents;
    private Label lblEvents;
    private StatTile tileApplies;
    private StatTile tileTests;
    private StatTile tileAvg;
    private StatTile tileFast;
    private StatTile tileSlow;
    private StatTile tileRollbacks;
    private StatTile tileExternal;
    private StatTile tileTimeouts;
    private BarList barTop;
    private IconButton btnClear;
    private IconButton btnClose;
}
