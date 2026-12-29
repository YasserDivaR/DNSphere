namespace DNSphere;

partial class SettingsForm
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
        cardDomain = new BoxPanel();
        lblDomTitle = new Label();
        lblDomHint = new Label();
        btnDomAuto = new IconButton();
        btnDomGoogle = new IconButton();
        btnDomCloudflare = new IconButton();
        btnDomWiki = new IconButton();
        btnDomChat = new IconButton();
        btnDomMs = new IconButton();
        btnDomPs = new IconButton();
        btnDomXbox = new IconButton();
        btnDomGithub = new IconButton();
        btnDomYoutube = new IconButton();
        txtDomain = new IconTextBox();
        btnDomApply = new IconButton();
        btnDomTest = new IconButton();
        pnlDomResult = new BoxPanel();
        lblDomResult = new Label();
        lblDomPing = new Label();
        cardBackup = new BoxPanel();
        lblBackupTitle = new Label();
        lblBackupHint = new Label();
        btnExport = new IconButton();
        btnImport = new IconButton();
        cardFeatures = new BoxPanel();
        lblFeatTitle = new Label();
        tglMini = new ToggleSwitch();
        lblMini = new Label();
        lblMiniDesc = new Label();
        tglWatch = new ToggleSwitch();
        lblWatch = new Label();
        lblWatchDesc = new Label();
        tglAuto = new ToggleSwitch();
        lblAuto = new Label();
        lblAutoDesc = new Label();
        cardSound = new BoxPanel();
        tglSound = new ToggleSwitch();
        lblSound = new Label();
        btnSnd0 = new IconButton();
        btnSnd1 = new IconButton();
        btnSnd2 = new IconButton();
        btnSnd3 = new IconButton();
        btnSnd4 = new IconButton();
        btnSnd5 = new IconButton();
        btnSnd6 = new IconButton();
        btnSnd7 = new IconButton();
        cardTheme = new BoxPanel();
        lblThemeTitle = new Label();
        themePicker = new ThemePicker();
        cardGeneral = new BoxPanel();
        lblGenTitle = new Label();
        tglStartup = new ToggleSwitch();
        lblStartup = new Label();
        tglUpdate = new ToggleSwitch();
        lblUpdate = new Label();
        tglRollback = new ToggleSwitch();
        lblRollback = new Label();
        lblAutoTest = new Label();
        btnAt0 = new IconButton();
        btnAt1 = new IconButton();
        btnAt2 = new IconButton();
        btnAt3 = new IconButton();
        btnAt4 = new IconButton();
        btnAt5 = new IconButton();
        tglApplyBest = new ToggleSwitch();
        lblApplyBest = new Label();
        cardSmart = new BoxPanel();
        lblSmartTitle = new Label();
        tglSmart = new ToggleSwitch();
        lblSmart = new Label();
        lblSmartDesc = new Label();
        btnSmartClear = new IconButton();
        cardAdv = new BoxPanel();
        lblAdvTitle = new Label();
        lblTestCount = new Label();
        btnTc0 = new IconButton();
        btnTc1 = new IconButton();
        btnTc2 = new IconButton();
        btnTc3 = new IconButton();
        lblTestTimeout = new Label();
        btnTt0 = new IconButton();
        btnTt1 = new IconButton();
        btnTt2 = new IconButton();
        btnTt3 = new IconButton();
        lblTestParallel = new Label();
        btnTp0 = new IconButton();
        btnTp1 = new IconButton();
        btnTp2 = new IconButton();
        btnTp3 = new IconButton();
        cardAlerts = new BoxPanel();
        lblAlertsTitle = new Label();
        tglNotify = new ToggleSwitch();
        lblNotify = new Label();
        lblGain = new Label();
        btnGain0 = new IconButton();
        btnGain1 = new IconButton();
        btnGain2 = new IconButton();
        btnGain3 = new IconButton();
        btnClose = new IconButton();
        body.SuspendLayout();
        cardDomain.SuspendLayout();
        pnlDomResult.SuspendLayout();
        cardBackup.SuspendLayout();
        cardFeatures.SuspendLayout();
        cardSound.SuspendLayout();
        cardTheme.SuspendLayout();
        cardGeneral.SuspendLayout();
        cardSmart.SuspendLayout();
        cardAdv.SuspendLayout();
        cardAlerts.SuspendLayout();
        SuspendLayout();
        // 
        // body
        // 
        body.Controls.Add(cardDomain);
        body.Controls.Add(cardBackup);
        body.Controls.Add(cardFeatures);
        body.Controls.Add(cardSound);
        body.Controls.Add(cardTheme);
        body.Controls.Add(cardGeneral);
        body.Controls.Add(cardSmart);
        body.Controls.Add(cardAdv);
        body.Controls.Add(cardAlerts);
        body.Controls.Add(btnClose);
        body.Location = new Point(2, 64);
        body.Name = "body";
        body.Size = new Size(1816, 638);
        body.TabIndex = 0;
        // 
        // cardDomain
        // 
        cardDomain.BorderColor = Color.FromArgb(189, 208, 249);
        cardDomain.Controls.Add(lblDomTitle);
        cardDomain.Controls.Add(lblDomHint);
        cardDomain.Controls.Add(btnDomAuto);
        cardDomain.Controls.Add(btnDomGoogle);
        cardDomain.Controls.Add(btnDomCloudflare);
        cardDomain.Controls.Add(btnDomWiki);
        cardDomain.Controls.Add(btnDomChat);
        cardDomain.Controls.Add(btnDomMs);
        cardDomain.Controls.Add(btnDomPs);
        cardDomain.Controls.Add(btnDomXbox);
        cardDomain.Controls.Add(btnDomGithub);
        cardDomain.Controls.Add(btnDomYoutube);
        cardDomain.Controls.Add(txtDomain);
        cardDomain.Controls.Add(btnDomApply);
        cardDomain.Controls.Add(btnDomTest);
        cardDomain.Controls.Add(pnlDomResult);
        cardDomain.FillColor = Color.FromArgb(237, 242, 253);
        cardDomain.Location = new Point(16, 16);
        cardDomain.Name = "cardDomain";
        cardDomain.Radius = 16;
        cardDomain.Role = ThemeRole.Adapters;
        cardDomain.Size = new Size(584, 256);
        cardDomain.StripeColor = Color.Empty;
        cardDomain.TabIndex = 0;
        // 
        // lblDomTitle
        // 
        lblDomTitle.Location = new Point(16, 10);
        lblDomTitle.Name = "lblDomTitle";
        lblDomTitle.Size = new Size(552, 24);
        lblDomTitle.TabIndex = 0;
        lblDomTitle.Tag = "medium";
        lblDomTitle.Text = "دامنه‌ی تست پینگ";
        // 
        // lblDomHint
        // 
        lblDomHint.Location = new Point(16, 36);
        lblDomHint.Name = "lblDomHint";
        lblDomHint.Size = new Size(552, 24);
        lblDomHint.TabIndex = 1;
        // 
        // btnDomAuto
        // 
        btnDomAuto.Busy = false;
        btnDomAuto.Glyph = "";
        btnDomAuto.Location = new Point(16, 72);
        btnDomAuto.Name = "btnDomAuto";
        btnDomAuto.Primary = false;
        btnDomAuto.Radius = 15;
        btnDomAuto.Role = ThemeRole.Actions;
        btnDomAuto.Size = new Size(104, 34);
        btnDomAuto.TabIndex = 0;
        btnDomAuto.Text = "خودکار";
        btnDomAuto.Click += btnDomAuto_Click;
        // 
        // btnDomGoogle
        // 
        btnDomGoogle.Busy = false;
        btnDomGoogle.Glyph = "";
        btnDomGoogle.Location = new Point(128, 72);
        btnDomGoogle.Name = "btnDomGoogle";
        btnDomGoogle.Primary = false;
        btnDomGoogle.Radius = 15;
        btnDomGoogle.Role = ThemeRole.Dns;
        btnDomGoogle.Size = new Size(104, 34);
        btnDomGoogle.TabIndex = 1;
        btnDomGoogle.Tag = "google.com";
        btnDomGoogle.Text = "Google";
        btnDomGoogle.Click += btnDomPreset_Click;
        // 
        // btnDomCloudflare
        // 
        btnDomCloudflare.Busy = false;
        btnDomCloudflare.Glyph = "";
        btnDomCloudflare.Location = new Point(240, 72);
        btnDomCloudflare.Name = "btnDomCloudflare";
        btnDomCloudflare.Primary = false;
        btnDomCloudflare.Radius = 15;
        btnDomCloudflare.Role = ThemeRole.Dns;
        btnDomCloudflare.Size = new Size(104, 34);
        btnDomCloudflare.TabIndex = 2;
        btnDomCloudflare.Tag = "cloudflare.com";
        btnDomCloudflare.Text = "Cloudflare";
        btnDomCloudflare.Click += btnDomPreset_Click;
        // 
        // btnDomWiki
        // 
        btnDomWiki.Busy = false;
        btnDomWiki.Glyph = "";
        btnDomWiki.Location = new Point(352, 72);
        btnDomWiki.Name = "btnDomWiki";
        btnDomWiki.Primary = false;
        btnDomWiki.Radius = 15;
        btnDomWiki.Role = ThemeRole.Dns;
        btnDomWiki.Size = new Size(104, 34);
        btnDomWiki.TabIndex = 3;
        btnDomWiki.Tag = "wikipedia.org";
        btnDomWiki.Text = "Wikipedia";
        btnDomWiki.Click += btnDomPreset_Click;
        // 
        // btnDomChat
        // 
        btnDomChat.Busy = false;
        btnDomChat.Glyph = "";
        btnDomChat.Location = new Point(464, 72);
        btnDomChat.Name = "btnDomChat";
        btnDomChat.Primary = false;
        btnDomChat.Radius = 15;
        btnDomChat.Role = ThemeRole.Dns;
        btnDomChat.Size = new Size(104, 34);
        btnDomChat.TabIndex = 4;
        btnDomChat.Tag = "chatgpt.com";
        btnDomChat.Text = "ChatGPT";
        btnDomChat.Click += btnDomPreset_Click;
        // 
        // btnDomMs
        // 
        btnDomMs.Busy = false;
        btnDomMs.Glyph = "";
        btnDomMs.Location = new Point(16, 112);
        btnDomMs.Name = "btnDomMs";
        btnDomMs.Primary = false;
        btnDomMs.Radius = 15;
        btnDomMs.Role = ThemeRole.Dns;
        btnDomMs.Size = new Size(104, 34);
        btnDomMs.TabIndex = 5;
        btnDomMs.Tag = "microsoft.com";
        btnDomMs.Text = "Microsoft";
        btnDomMs.Click += btnDomPreset_Click;
        // 
        // btnDomPs
        // 
        btnDomPs.Busy = false;
        btnDomPs.Glyph = "";
        btnDomPs.Location = new Point(128, 112);
        btnDomPs.Name = "btnDomPs";
        btnDomPs.Primary = false;
        btnDomPs.Radius = 15;
        btnDomPs.Role = ThemeRole.Dns;
        btnDomPs.Size = new Size(104, 34);
        btnDomPs.TabIndex = 6;
        btnDomPs.Tag = "playstation.com";
        btnDomPs.Text = "PlayStation";
        btnDomPs.Click += btnDomPreset_Click;
        // 
        // btnDomXbox
        // 
        btnDomXbox.Busy = false;
        btnDomXbox.Glyph = "";
        btnDomXbox.Location = new Point(240, 112);
        btnDomXbox.Name = "btnDomXbox";
        btnDomXbox.Primary = false;
        btnDomXbox.Radius = 15;
        btnDomXbox.Role = ThemeRole.Dns;
        btnDomXbox.Size = new Size(104, 34);
        btnDomXbox.TabIndex = 7;
        btnDomXbox.Tag = "xbox.com";
        btnDomXbox.Text = "Xbox";
        btnDomXbox.Click += btnDomPreset_Click;
        // 
        // btnDomGithub
        // 
        btnDomGithub.Busy = false;
        btnDomGithub.Glyph = "";
        btnDomGithub.Location = new Point(352, 112);
        btnDomGithub.Name = "btnDomGithub";
        btnDomGithub.Primary = false;
        btnDomGithub.Radius = 15;
        btnDomGithub.Role = ThemeRole.Dns;
        btnDomGithub.Size = new Size(104, 34);
        btnDomGithub.TabIndex = 8;
        btnDomGithub.Tag = "github.com";
        btnDomGithub.Text = "GitHub";
        btnDomGithub.Click += btnDomPreset_Click;
        // 
        // btnDomYoutube
        // 
        btnDomYoutube.Busy = false;
        btnDomYoutube.Glyph = "";
        btnDomYoutube.Location = new Point(464, 112);
        btnDomYoutube.Name = "btnDomYoutube";
        btnDomYoutube.Primary = false;
        btnDomYoutube.Radius = 15;
        btnDomYoutube.Role = ThemeRole.Dns;
        btnDomYoutube.Size = new Size(104, 34);
        btnDomYoutube.TabIndex = 9;
        btnDomYoutube.Tag = "youtube.com";
        btnDomYoutube.Text = "YouTube";
        btnDomYoutube.Click += btnDomPreset_Click;
        // 
        // txtDomain
        // 
        txtDomain.Glyph = "";
        txtDomain.Hint = "";
        txtDomain.Location = new Point(16, 158);
        txtDomain.Name = "txtDomain";
        txtDomain.Size = new Size(350, 48);
        txtDomain.TabIndex = 4;
        // 
        // btnDomApply
        // 
        btnDomApply.Busy = false;
        btnDomApply.Glyph = "";
        btnDomApply.Location = new Point(374, 164);
        btnDomApply.Name = "btnDomApply";
        btnDomApply.Primary = true;
        btnDomApply.Radius = 15;
        btnDomApply.Role = ThemeRole.Dns;
        btnDomApply.Size = new Size(104, 36);
        btnDomApply.TabIndex = 5;
        btnDomApply.Text = "استفاده";
        btnDomApply.Click += btnDomApply_Click;
        // 
        // btnDomTest
        // 
        btnDomTest.Busy = false;
        btnDomTest.Glyph = "";
        btnDomTest.Location = new Point(486, 164);
        btnDomTest.Name = "btnDomTest";
        btnDomTest.Primary = false;
        btnDomTest.Radius = 15;
        btnDomTest.Role = ThemeRole.Dns;
        btnDomTest.Size = new Size(82, 36);
        btnDomTest.TabIndex = 6;
        btnDomTest.Text = "تست";
        btnDomTest.Click += btnDomTest_Click;
        // 
        // pnlDomResult
        // 
        pnlDomResult.BorderColor = Color.FromArgb(179, 218, 238);
        pnlDomResult.Controls.Add(lblDomResult);
        pnlDomResult.Controls.Add(lblDomPing);
        pnlDomResult.FillColor = Color.FromArgb(234, 245, 250);
        pnlDomResult.Location = new Point(16, 211);
        pnlDomResult.Name = "pnlDomResult";
        pnlDomResult.Radius = 10;
        pnlDomResult.Role = ThemeRole.Dns;
        pnlDomResult.Size = new Size(552, 34);
        pnlDomResult.StripeColor = Color.Empty;
        pnlDomResult.TabIndex = 9;
        // 
        // lblDomResult
        // 
        lblDomResult.Location = new Point(12, 5);
        lblDomResult.Name = "lblDomResult";
        lblDomResult.Size = new Size(420, 24);
        lblDomResult.TabIndex = 0;
        // 
        // lblDomPing
        // 
        lblDomPing.Location = new Point(430, 3);
        lblDomPing.Name = "lblDomPing";
        lblDomPing.Size = new Size(110, 28);
        lblDomPing.TabIndex = 1;
        lblDomPing.Tag = "medium";
        lblDomPing.TextAlign = ContentAlignment.MiddleRight;
        // 
        // cardBackup
        // 
        cardBackup.BorderColor = Color.FromArgb(189, 208, 249);
        cardBackup.Controls.Add(lblBackupTitle);
        cardBackup.Controls.Add(lblBackupHint);
        cardBackup.Controls.Add(btnExport);
        cardBackup.Controls.Add(btnImport);
        cardBackup.FillColor = Color.FromArgb(237, 242, 253);
        cardBackup.Location = new Point(616, 456);
        cardBackup.Name = "cardBackup";
        cardBackup.Radius = 16;
        cardBackup.Role = ThemeRole.Adapters;
        cardBackup.Size = new Size(584, 114);
        cardBackup.StripeColor = Color.Empty;
        cardBackup.TabIndex = 1;
        // 
        // lblBackupTitle
        // 
        lblBackupTitle.Location = new Point(16, 10);
        lblBackupTitle.Name = "lblBackupTitle";
        lblBackupTitle.Size = new Size(552, 24);
        lblBackupTitle.TabIndex = 0;
        lblBackupTitle.Tag = "medium";
        lblBackupTitle.Text = "پشتیبان‌گیری از تنظیمات";
        // 
        // lblBackupHint
        // 
        lblBackupHint.Location = new Point(16, 36);
        lblBackupHint.Name = "lblBackupHint";
        lblBackupHint.Size = new Size(552, 24);
        lblBackupHint.TabIndex = 1;
        // 
        // btnExport
        // 
        btnExport.Busy = false;
        btnExport.Glyph = "";
        btnExport.Location = new Point(16, 66);
        btnExport.Name = "btnExport";
        btnExport.Primary = false;
        btnExport.Radius = 15;
        btnExport.Role = ThemeRole.Secondary;
        btnExport.Size = new Size(268, 36);
        btnExport.TabIndex = 0;
        btnExport.Text = "خروجی گرفتن";
        btnExport.Click += btnExport_Click;
        // 
        // btnImport
        // 
        btnImport.Busy = false;
        btnImport.Glyph = "";
        btnImport.Location = new Point(300, 66);
        btnImport.Name = "btnImport";
        btnImport.Primary = false;
        btnImport.Radius = 15;
        btnImport.Role = ThemeRole.Secondary;
        btnImport.Size = new Size(268, 36);
        btnImport.TabIndex = 1;
        btnImport.Text = "ورودی (بازیابی)";
        btnImport.Click += btnImport_Click;
        // 
        // cardFeatures
        // 
        cardFeatures.BorderColor = Color.FromArgb(189, 208, 249);
        cardFeatures.Controls.Add(lblFeatTitle);
        cardFeatures.Controls.Add(tglMini);
        cardFeatures.Controls.Add(lblMini);
        cardFeatures.Controls.Add(lblMiniDesc);
        cardFeatures.Controls.Add(tglWatch);
        cardFeatures.Controls.Add(lblWatch);
        cardFeatures.Controls.Add(lblWatchDesc);
        cardFeatures.Controls.Add(tglAuto);
        cardFeatures.Controls.Add(lblAuto);
        cardFeatures.Controls.Add(lblAutoDesc);
        cardFeatures.FillColor = Color.FromArgb(237, 242, 253);
        cardFeatures.Location = new Point(16, 288);
        cardFeatures.Name = "cardFeatures";
        cardFeatures.Radius = 16;
        cardFeatures.Role = ThemeRole.Adapters;
        cardFeatures.Size = new Size(584, 282);
        cardFeatures.StripeColor = Color.Empty;
        cardFeatures.TabIndex = 2;
        // 
        // lblFeatTitle
        // 
        lblFeatTitle.Location = new Point(16, 10);
        lblFeatTitle.Name = "lblFeatTitle";
        lblFeatTitle.Size = new Size(552, 24);
        lblFeatTitle.TabIndex = 0;
        lblFeatTitle.Tag = "medium";
        lblFeatTitle.Text = "قابلیت‌ها";
        // 
        // tglMini
        // 
        tglMini.Checked = false;
        tglMini.Location = new Point(16, 46);
        tglMini.Name = "tglMini";
        tglMini.Size = new Size(48, 26);
        tglMini.TabIndex = 0;
        tglMini.CheckedChanged += tglMini_CheckedChanged;
        // 
        // lblMini
        // 
        lblMini.Location = new Point(76, 40);
        lblMini.Name = "lblMini";
        lblMini.Size = new Size(492, 22);
        lblMini.TabIndex = 1;
        lblMini.Tag = "medium";
        // 
        // lblMiniDesc
        // 
        lblMiniDesc.Location = new Point(76, 62);
        lblMiniDesc.Name = "lblMiniDesc";
        lblMiniDesc.Size = new Size(492, 36);
        lblMiniDesc.TabIndex = 2;
        // 
        // tglWatch
        // 
        tglWatch.Checked = false;
        tglWatch.Location = new Point(16, 126);
        tglWatch.Name = "tglWatch";
        tglWatch.Size = new Size(48, 26);
        tglWatch.TabIndex = 1;
        tglWatch.CheckedChanged += tglWatch_CheckedChanged;
        // 
        // lblWatch
        // 
        lblWatch.Location = new Point(76, 120);
        lblWatch.Name = "lblWatch";
        lblWatch.Size = new Size(492, 22);
        lblWatch.TabIndex = 3;
        lblWatch.Tag = "medium";
        // 
        // lblWatchDesc
        // 
        lblWatchDesc.Location = new Point(76, 142);
        lblWatchDesc.Name = "lblWatchDesc";
        lblWatchDesc.Size = new Size(492, 36);
        lblWatchDesc.TabIndex = 4;
        // 
        // tglAuto
        // 
        tglAuto.Checked = false;
        tglAuto.Location = new Point(16, 206);
        tglAuto.Name = "tglAuto";
        tglAuto.Size = new Size(48, 26);
        tglAuto.TabIndex = 2;
        tglAuto.CheckedChanged += tglAuto_CheckedChanged;
        // 
        // lblAuto
        // 
        lblAuto.Location = new Point(76, 200);
        lblAuto.Name = "lblAuto";
        lblAuto.Size = new Size(492, 22);
        lblAuto.TabIndex = 5;
        lblAuto.Tag = "medium";
        // 
        // lblAutoDesc
        // 
        lblAutoDesc.Location = new Point(76, 222);
        lblAutoDesc.Name = "lblAutoDesc";
        lblAutoDesc.Size = new Size(492, 44);
        lblAutoDesc.TabIndex = 6;
        // 
        // cardSound
        // 
        cardSound.BorderColor = Color.FromArgb(189, 208, 249);
        cardSound.Controls.Add(tglSound);
        cardSound.Controls.Add(lblSound);
        cardSound.Controls.Add(btnSnd0);
        cardSound.Controls.Add(btnSnd1);
        cardSound.Controls.Add(btnSnd2);
        cardSound.Controls.Add(btnSnd3);
        cardSound.Controls.Add(btnSnd4);
        cardSound.Controls.Add(btnSnd5);
        cardSound.Controls.Add(btnSnd6);
        cardSound.Controls.Add(btnSnd7);
        cardSound.FillColor = Color.FromArgb(237, 242, 253);
        cardSound.Location = new Point(616, 316);
        cardSound.Name = "cardSound";
        cardSound.Radius = 16;
        cardSound.Role = ThemeRole.Adapters;
        cardSound.Size = new Size(584, 124);
        cardSound.StripeColor = Color.Empty;
        cardSound.TabIndex = 3;
        // 
        // tglSound
        // 
        tglSound.Checked = false;
        tglSound.Location = new Point(520, 20);
        tglSound.Name = "tglSound";
        tglSound.Size = new Size(48, 26);
        tglSound.TabIndex = 0;
        tglSound.CheckedChanged += tglSound_CheckedChanged;
        // 
        // lblSound
        // 
        lblSound.Location = new Point(16, 18);
        lblSound.Name = "lblSound";
        lblSound.Size = new Size(492, 30);
        lblSound.TabIndex = 1;
        lblSound.Tag = "medium";
        // 
        // btnSnd0
        // 
        btnSnd0.Busy = false;
        btnSnd0.Glyph = "";
        btnSnd0.Location = new Point(16, 70);
        btnSnd0.Name = "btnSnd0";
        btnSnd0.Primary = false;
        btnSnd0.Radius = 15;
        btnSnd0.Role = ThemeRole.Dns;
        btnSnd0.Size = new Size(62, 34);
        btnSnd0.TabIndex = 1;
        btnSnd0.Tag = "Chime";
        btnSnd0.Click += btnSnd_Click;
        // 
        // btnSnd1
        // 
        btnSnd1.Busy = false;
        btnSnd1.Glyph = "";
        btnSnd1.Location = new Point(86, 70);
        btnSnd1.Name = "btnSnd1";
        btnSnd1.Primary = false;
        btnSnd1.Radius = 15;
        btnSnd1.Role = ThemeRole.Dns;
        btnSnd1.Size = new Size(62, 34);
        btnSnd1.TabIndex = 2;
        btnSnd1.Tag = "Bell";
        btnSnd1.Click += btnSnd_Click;
        // 
        // btnSnd2
        // 
        btnSnd2.Busy = false;
        btnSnd2.Glyph = "";
        btnSnd2.Location = new Point(156, 70);
        btnSnd2.Name = "btnSnd2";
        btnSnd2.Primary = false;
        btnSnd2.Radius = 15;
        btnSnd2.Role = ThemeRole.Dns;
        btnSnd2.Size = new Size(62, 34);
        btnSnd2.TabIndex = 3;
        btnSnd2.Tag = "Drop";
        btnSnd2.Click += btnSnd_Click;
        // 
        // btnSnd3
        // 
        btnSnd3.Busy = false;
        btnSnd3.Glyph = "";
        btnSnd3.Location = new Point(226, 70);
        btnSnd3.Name = "btnSnd3";
        btnSnd3.Primary = false;
        btnSnd3.Radius = 15;
        btnSnd3.Role = ThemeRole.Dns;
        btnSnd3.Size = new Size(62, 34);
        btnSnd3.TabIndex = 4;
        btnSnd3.Tag = "Radar";
        btnSnd3.Click += btnSnd_Click;
        // 
        // btnSnd4
        // 
        btnSnd4.Busy = false;
        btnSnd4.Glyph = "";
        btnSnd4.Location = new Point(296, 70);
        btnSnd4.Name = "btnSnd4";
        btnSnd4.Primary = false;
        btnSnd4.Radius = 15;
        btnSnd4.Role = ThemeRole.Dns;
        btnSnd4.Size = new Size(62, 34);
        btnSnd4.TabIndex = 5;
        btnSnd4.Tag = "Rise";
        btnSnd4.Click += btnSnd_Click;
        // 
        // btnSnd5
        // 
        btnSnd5.Busy = false;
        btnSnd5.Glyph = "";
        btnSnd5.Location = new Point(366, 70);
        btnSnd5.Name = "btnSnd5";
        btnSnd5.Primary = false;
        btnSnd5.Radius = 15;
        btnSnd5.Role = ThemeRole.Dns;
        btnSnd5.Size = new Size(62, 34);
        btnSnd5.TabIndex = 6;
        btnSnd5.Tag = "Wood";
        btnSnd5.Click += btnSnd_Click;
        // 
        // btnSnd6
        // 
        btnSnd6.Busy = false;
        btnSnd6.Glyph = "";
        btnSnd6.Location = new Point(436, 70);
        btnSnd6.Name = "btnSnd6";
        btnSnd6.Primary = false;
        btnSnd6.Radius = 15;
        btnSnd6.Role = ThemeRole.Dns;
        btnSnd6.Size = new Size(62, 34);
        btnSnd6.TabIndex = 7;
        btnSnd6.Tag = "Crystal";
        btnSnd6.Click += btnSnd_Click;
        // 
        // btnSnd7
        // 
        btnSnd7.Busy = false;
        btnSnd7.Glyph = "";
        btnSnd7.Location = new Point(506, 70);
        btnSnd7.Name = "btnSnd7";
        btnSnd7.Primary = false;
        btnSnd7.Radius = 15;
        btnSnd7.Role = ThemeRole.Dns;
        btnSnd7.Size = new Size(62, 34);
        btnSnd7.TabIndex = 8;
        btnSnd7.Tag = "Pulse";
        btnSnd7.Click += btnSnd_Click;
        // 
        // cardTheme
        // 
        cardTheme.BorderColor = Color.FromArgb(189, 208, 249);
        cardTheme.Controls.Add(lblThemeTitle);
        cardTheme.Controls.Add(themePicker);
        cardTheme.FillColor = Color.FromArgb(237, 242, 253);
        cardTheme.Location = new Point(1240, 582);
        cardTheme.Name = "cardTheme";
        cardTheme.Radius = 14;
        cardTheme.Role = ThemeRole.Adapters;
        cardTheme.Size = new Size(560, 44);
        cardTheme.StripeColor = Color.Empty;
        cardTheme.TabIndex = 9;
        // 
        // lblThemeTitle
        // 
        lblThemeTitle.Location = new Point(440, 10);
        lblThemeTitle.Name = "lblThemeTitle";
        lblThemeTitle.Size = new Size(110, 24);
        lblThemeTitle.TabIndex = 0;
        lblThemeTitle.Tag = "medium";
        // 
        // themePicker
        // 
        themePicker.Location = new Point(16, 4);
        themePicker.Name = "themePicker";
        themePicker.Size = new Size(414, 36);
        themePicker.TabIndex = 0;
        themePicker.TabStop = false;
        // 
        // cardGeneral
        // 
        cardGeneral.BorderColor = Color.FromArgb(189, 208, 249);
        cardGeneral.Controls.Add(lblGenTitle);
        cardGeneral.Controls.Add(tglStartup);
        cardGeneral.Controls.Add(lblStartup);
        cardGeneral.Controls.Add(tglUpdate);
        cardGeneral.Controls.Add(lblUpdate);
        cardGeneral.Controls.Add(tglRollback);
        cardGeneral.Controls.Add(lblRollback);
        cardGeneral.Controls.Add(lblAutoTest);
        cardGeneral.Controls.Add(btnAt0);
        cardGeneral.Controls.Add(btnAt1);
        cardGeneral.Controls.Add(btnAt2);
        cardGeneral.Controls.Add(btnAt3);
        cardGeneral.Controls.Add(btnAt4);
        cardGeneral.Controls.Add(btnAt5);
        cardGeneral.Controls.Add(tglApplyBest);
        cardGeneral.Controls.Add(lblApplyBest);
        cardGeneral.FillColor = Color.FromArgb(237, 242, 253);
        cardGeneral.Location = new Point(616, 16);
        cardGeneral.Name = "cardGeneral";
        cardGeneral.Radius = 16;
        cardGeneral.Role = ThemeRole.Adapters;
        cardGeneral.Size = new Size(584, 284);
        cardGeneral.StripeColor = Color.Empty;
        cardGeneral.TabIndex = 5;
        // 
        // lblGenTitle
        // 
        lblGenTitle.Location = new Point(16, 10);
        lblGenTitle.Name = "lblGenTitle";
        lblGenTitle.Size = new Size(552, 24);
        lblGenTitle.TabIndex = 0;
        lblGenTitle.Tag = "medium";
        // 
        // tglStartup
        // 
        tglStartup.Checked = false;
        tglStartup.Location = new Point(16, 46);
        tglStartup.Name = "tglStartup";
        tglStartup.Size = new Size(48, 26);
        tglStartup.TabIndex = 0;
        tglStartup.CheckedChanged += tglStartup_CheckedChanged;
        // 
        // lblStartup
        // 
        lblStartup.Location = new Point(76, 48);
        lblStartup.Name = "lblStartup";
        lblStartup.Size = new Size(492, 22);
        lblStartup.TabIndex = 1;
        lblStartup.Tag = "medium";
        // 
        // tglUpdate
        // 
        tglUpdate.Checked = false;
        tglUpdate.Location = new Point(16, 86);
        tglUpdate.Name = "tglUpdate";
        tglUpdate.Size = new Size(48, 26);
        tglUpdate.TabIndex = 1;
        tglUpdate.CheckedChanged += tglUpdate_CheckedChanged;
        // 
        // lblUpdate
        // 
        lblUpdate.Location = new Point(76, 88);
        lblUpdate.Name = "lblUpdate";
        lblUpdate.Size = new Size(492, 22);
        lblUpdate.TabIndex = 2;
        lblUpdate.Tag = "medium";
        // 
        // tglRollback
        // 
        tglRollback.Checked = false;
        tglRollback.Location = new Point(16, 126);
        tglRollback.Name = "tglRollback";
        tglRollback.Size = new Size(48, 26);
        tglRollback.TabIndex = 2;
        tglRollback.CheckedChanged += tglRollback_CheckedChanged;
        // 
        // lblRollback
        // 
        lblRollback.Location = new Point(76, 128);
        lblRollback.Name = "lblRollback";
        lblRollback.Size = new Size(492, 22);
        lblRollback.TabIndex = 3;
        lblRollback.Tag = "medium";
        // 
        // lblAutoTest
        // 
        lblAutoTest.Location = new Point(16, 168);
        lblAutoTest.Name = "lblAutoTest";
        lblAutoTest.Size = new Size(552, 22);
        lblAutoTest.TabIndex = 4;
        lblAutoTest.Tag = "medium";
        // 
        // btnAt0
        // 
        btnAt0.Busy = false;
        btnAt0.Glyph = "";
        btnAt0.Location = new Point(16, 196);
        btnAt0.Name = "btnAt0";
        btnAt0.Primary = false;
        btnAt0.Radius = 15;
        btnAt0.Role = ThemeRole.Dns;
        btnAt0.Size = new Size(84, 34);
        btnAt0.TabIndex = 3;
        btnAt0.Tag = "0";
        btnAt0.Click += btnAt_Click;
        // 
        // btnAt1
        // 
        btnAt1.Busy = false;
        btnAt1.Glyph = "";
        btnAt1.Location = new Point(109, 196);
        btnAt1.Name = "btnAt1";
        btnAt1.Primary = false;
        btnAt1.Radius = 15;
        btnAt1.Role = ThemeRole.Dns;
        btnAt1.Size = new Size(84, 34);
        btnAt1.TabIndex = 4;
        btnAt1.Tag = "5";
        btnAt1.Click += btnAt_Click;
        // 
        // btnAt2
        // 
        btnAt2.Busy = false;
        btnAt2.Glyph = "";
        btnAt2.Location = new Point(202, 196);
        btnAt2.Name = "btnAt2";
        btnAt2.Primary = false;
        btnAt2.Radius = 15;
        btnAt2.Role = ThemeRole.Dns;
        btnAt2.Size = new Size(84, 34);
        btnAt2.TabIndex = 5;
        btnAt2.Tag = "15";
        btnAt2.Click += btnAt_Click;
        // 
        // btnAt3
        // 
        btnAt3.Busy = false;
        btnAt3.Glyph = "";
        btnAt3.Location = new Point(295, 196);
        btnAt3.Name = "btnAt3";
        btnAt3.Primary = false;
        btnAt3.Radius = 15;
        btnAt3.Role = ThemeRole.Dns;
        btnAt3.Size = new Size(84, 34);
        btnAt3.TabIndex = 6;
        btnAt3.Tag = "30";
        btnAt3.Click += btnAt_Click;
        // 
        // btnAt4
        // 
        btnAt4.Busy = false;
        btnAt4.Glyph = "";
        btnAt4.Location = new Point(388, 196);
        btnAt4.Name = "btnAt4";
        btnAt4.Primary = false;
        btnAt4.Radius = 15;
        btnAt4.Role = ThemeRole.Dns;
        btnAt4.Size = new Size(84, 34);
        btnAt4.TabIndex = 7;
        btnAt4.Tag = "60";
        btnAt4.Click += btnAt_Click;
        // 
        // btnAt5
        // 
        btnAt5.Busy = false;
        btnAt5.Glyph = "";
        btnAt5.Location = new Point(481, 196);
        btnAt5.Name = "btnAt5";
        btnAt5.Primary = false;
        btnAt5.Radius = 15;
        btnAt5.Role = ThemeRole.Dns;
        btnAt5.Size = new Size(84, 34);
        btnAt5.TabIndex = 8;
        btnAt5.Tag = "180";
        btnAt5.Click += btnAt_Click;
        // 
        // tglApplyBest
        // 
        tglApplyBest.Checked = false;
        tglApplyBest.Location = new Point(16, 244);
        tglApplyBest.Name = "tglApplyBest";
        tglApplyBest.Size = new Size(48, 26);
        tglApplyBest.TabIndex = 9;
        tglApplyBest.CheckedChanged += tglApplyBest_CheckedChanged;
        // 
        // lblApplyBest
        // 
        lblApplyBest.Location = new Point(76, 246);
        lblApplyBest.Name = "lblApplyBest";
        lblApplyBest.Size = new Size(492, 22);
        lblApplyBest.TabIndex = 10;
        lblApplyBest.Tag = "medium";
        // 
        // cardSmart
        // 
        cardSmart.BorderColor = Color.FromArgb(189, 208, 249);
        cardSmart.Controls.Add(lblSmartTitle);
        cardSmart.Controls.Add(tglSmart);
        cardSmart.Controls.Add(lblSmart);
        cardSmart.Controls.Add(lblSmartDesc);
        cardSmart.Controls.Add(btnSmartClear);
        cardSmart.FillColor = Color.FromArgb(237, 242, 253);
        cardSmart.Location = new Point(1216, 16);
        cardSmart.Name = "cardSmart";
        cardSmart.Radius = 16;
        cardSmart.Role = ThemeRole.Adapters;
        cardSmart.Size = new Size(584, 182);
        cardSmart.StripeColor = Color.Empty;
        cardSmart.TabIndex = 6;
        // 
        // lblSmartTitle
        // 
        lblSmartTitle.Location = new Point(16, 10);
        lblSmartTitle.Name = "lblSmartTitle";
        lblSmartTitle.Size = new Size(552, 24);
        lblSmartTitle.TabIndex = 0;
        lblSmartTitle.Tag = "medium";
        // 
        // tglSmart
        // 
        tglSmart.Checked = false;
        tglSmart.Location = new Point(16, 46);
        tglSmart.Name = "tglSmart";
        tglSmart.Size = new Size(48, 26);
        tglSmart.TabIndex = 0;
        tglSmart.CheckedChanged += tglSmart_CheckedChanged;
        // 
        // lblSmart
        // 
        lblSmart.Location = new Point(76, 48);
        lblSmart.Name = "lblSmart";
        lblSmart.Size = new Size(492, 22);
        lblSmart.TabIndex = 1;
        lblSmart.Tag = "medium";
        // 
        // lblSmartDesc
        // 
        lblSmartDesc.Location = new Point(76, 76);
        lblSmartDesc.Name = "lblSmartDesc";
        lblSmartDesc.Size = new Size(492, 48);
        lblSmartDesc.TabIndex = 2;
        // 
        // btnSmartClear
        // 
        btnSmartClear.Busy = false;
        btnSmartClear.Glyph = "";
        btnSmartClear.Location = new Point(16, 132);
        btnSmartClear.Name = "btnSmartClear";
        btnSmartClear.Primary = false;
        btnSmartClear.Radius = 15;
        btnSmartClear.Role = ThemeRole.Secondary;
        btnSmartClear.Size = new Size(300, 34);
        btnSmartClear.TabIndex = 1;
        btnSmartClear.Click += btnSmartClear_Click;
        // 
        // cardAdv
        // 
        cardAdv.BorderColor = Color.FromArgb(189, 208, 249);
        cardAdv.Controls.Add(lblAdvTitle);
        cardAdv.Controls.Add(lblTestCount);
        cardAdv.Controls.Add(btnTc0);
        cardAdv.Controls.Add(btnTc1);
        cardAdv.Controls.Add(btnTc2);
        cardAdv.Controls.Add(btnTc3);
        cardAdv.Controls.Add(lblTestTimeout);
        cardAdv.Controls.Add(btnTt0);
        cardAdv.Controls.Add(btnTt1);
        cardAdv.Controls.Add(btnTt2);
        cardAdv.Controls.Add(btnTt3);
        cardAdv.Controls.Add(lblTestParallel);
        cardAdv.Controls.Add(btnTp0);
        cardAdv.Controls.Add(btnTp1);
        cardAdv.Controls.Add(btnTp2);
        cardAdv.Controls.Add(btnTp3);
        cardAdv.FillColor = Color.FromArgb(237, 242, 253);
        cardAdv.Location = new Point(1216, 214);
        cardAdv.Name = "cardAdv";
        cardAdv.Radius = 16;
        cardAdv.Role = ThemeRole.Adapters;
        cardAdv.Size = new Size(584, 180);
        cardAdv.StripeColor = Color.Empty;
        cardAdv.TabIndex = 8;
        // 
        // lblAdvTitle
        // 
        lblAdvTitle.Location = new Point(16, 10);
        lblAdvTitle.Name = "lblAdvTitle";
        lblAdvTitle.Size = new Size(552, 24);
        lblAdvTitle.TabIndex = 0;
        lblAdvTitle.Tag = "medium";
        // 
        // lblTestCount
        // 
        lblTestCount.Location = new Point(16, 50);
        lblTestCount.Name = "lblTestCount";
        lblTestCount.Size = new Size(264, 22);
        lblTestCount.TabIndex = 1;
        lblTestCount.Tag = "medium";
        // 
        // btnTc0
        // 
        btnTc0.Busy = false;
        btnTc0.Glyph = "";
        btnTc0.Location = new Point(284, 44);
        btnTc0.Name = "btnTc0";
        btnTc0.Primary = false;
        btnTc0.Radius = 15;
        btnTc0.Role = ThemeRole.Dns;
        btnTc0.Size = new Size(64, 34);
        btnTc0.TabIndex = 0;
        btnTc0.Tag = "1";
        btnTc0.Text = "1";
        btnTc0.Click += btnTc_Click;
        // 
        // btnTc1
        // 
        btnTc1.Busy = false;
        btnTc1.Glyph = "";
        btnTc1.Location = new Point(354, 44);
        btnTc1.Name = "btnTc1";
        btnTc1.Primary = false;
        btnTc1.Radius = 15;
        btnTc1.Role = ThemeRole.Dns;
        btnTc1.Size = new Size(64, 34);
        btnTc1.TabIndex = 1;
        btnTc1.Tag = "2";
        btnTc1.Text = "2";
        btnTc1.Click += btnTc_Click;
        // 
        // btnTc2
        // 
        btnTc2.Busy = false;
        btnTc2.Glyph = "";
        btnTc2.Location = new Point(424, 44);
        btnTc2.Name = "btnTc2";
        btnTc2.Primary = false;
        btnTc2.Radius = 15;
        btnTc2.Role = ThemeRole.Dns;
        btnTc2.Size = new Size(64, 34);
        btnTc2.TabIndex = 2;
        btnTc2.Tag = "3";
        btnTc2.Text = "3";
        btnTc2.Click += btnTc_Click;
        // 
        // btnTc3
        // 
        btnTc3.Busy = false;
        btnTc3.Glyph = "";
        btnTc3.Location = new Point(494, 44);
        btnTc3.Name = "btnTc3";
        btnTc3.Primary = false;
        btnTc3.Radius = 15;
        btnTc3.Role = ThemeRole.Dns;
        btnTc3.Size = new Size(64, 34);
        btnTc3.TabIndex = 3;
        btnTc3.Tag = "5";
        btnTc3.Text = "5";
        btnTc3.Click += btnTc_Click;
        // 
        // lblTestTimeout
        // 
        lblTestTimeout.Location = new Point(16, 94);
        lblTestTimeout.Name = "lblTestTimeout";
        lblTestTimeout.Size = new Size(264, 22);
        lblTestTimeout.TabIndex = 4;
        lblTestTimeout.Tag = "medium";
        // 
        // btnTt0
        // 
        btnTt0.Busy = false;
        btnTt0.Glyph = "";
        btnTt0.Location = new Point(284, 88);
        btnTt0.Name = "btnTt0";
        btnTt0.Primary = false;
        btnTt0.Radius = 15;
        btnTt0.Role = ThemeRole.Dns;
        btnTt0.Size = new Size(64, 34);
        btnTt0.TabIndex = 0;
        btnTt0.Tag = "1000";
        btnTt0.Text = "1";
        btnTt0.Click += btnTt_Click;
        // 
        // btnTt1
        // 
        btnTt1.Busy = false;
        btnTt1.Glyph = "";
        btnTt1.Location = new Point(354, 88);
        btnTt1.Name = "btnTt1";
        btnTt1.Primary = false;
        btnTt1.Radius = 15;
        btnTt1.Role = ThemeRole.Dns;
        btnTt1.Size = new Size(64, 34);
        btnTt1.TabIndex = 1;
        btnTt1.Tag = "1500";
        btnTt1.Text = "1.5";
        btnTt1.Click += btnTt_Click;
        // 
        // btnTt2
        // 
        btnTt2.Busy = false;
        btnTt2.Glyph = "";
        btnTt2.Location = new Point(424, 88);
        btnTt2.Name = "btnTt2";
        btnTt2.Primary = false;
        btnTt2.Radius = 15;
        btnTt2.Role = ThemeRole.Dns;
        btnTt2.Size = new Size(64, 34);
        btnTt2.TabIndex = 2;
        btnTt2.Tag = "2500";
        btnTt2.Text = "2.5";
        btnTt2.Click += btnTt_Click;
        // 
        // btnTt3
        // 
        btnTt3.Busy = false;
        btnTt3.Glyph = "";
        btnTt3.Location = new Point(494, 88);
        btnTt3.Name = "btnTt3";
        btnTt3.Primary = false;
        btnTt3.Radius = 15;
        btnTt3.Role = ThemeRole.Dns;
        btnTt3.Size = new Size(64, 34);
        btnTt3.TabIndex = 3;
        btnTt3.Tag = "4000";
        btnTt3.Text = "4";
        btnTt3.Click += btnTt_Click;
        // 
        // lblTestParallel
        // 
        lblTestParallel.Location = new Point(16, 138);
        lblTestParallel.Name = "lblTestParallel";
        lblTestParallel.Size = new Size(264, 22);
        lblTestParallel.TabIndex = 5;
        lblTestParallel.Tag = "medium";
        // 
        // btnTp0
        // 
        btnTp0.Busy = false;
        btnTp0.Glyph = "";
        btnTp0.Location = new Point(284, 132);
        btnTp0.Name = "btnTp0";
        btnTp0.Primary = false;
        btnTp0.Radius = 15;
        btnTp0.Role = ThemeRole.Dns;
        btnTp0.Size = new Size(64, 34);
        btnTp0.TabIndex = 0;
        btnTp0.Tag = "4";
        btnTp0.Text = "4";
        btnTp0.Click += btnTp_Click;
        // 
        // btnTp1
        // 
        btnTp1.Busy = false;
        btnTp1.Glyph = "";
        btnTp1.Location = new Point(354, 132);
        btnTp1.Name = "btnTp1";
        btnTp1.Primary = false;
        btnTp1.Radius = 15;
        btnTp1.Role = ThemeRole.Dns;
        btnTp1.Size = new Size(64, 34);
        btnTp1.TabIndex = 1;
        btnTp1.Tag = "8";
        btnTp1.Text = "8";
        btnTp1.Click += btnTp_Click;
        // 
        // btnTp2
        // 
        btnTp2.Busy = false;
        btnTp2.Glyph = "";
        btnTp2.Location = new Point(424, 132);
        btnTp2.Name = "btnTp2";
        btnTp2.Primary = false;
        btnTp2.Radius = 15;
        btnTp2.Role = ThemeRole.Dns;
        btnTp2.Size = new Size(64, 34);
        btnTp2.TabIndex = 2;
        btnTp2.Tag = "16";
        btnTp2.Text = "16";
        btnTp2.Click += btnTp_Click;
        // 
        // btnTp3
        // 
        btnTp3.Busy = false;
        btnTp3.Glyph = "";
        btnTp3.Location = new Point(494, 132);
        btnTp3.Name = "btnTp3";
        btnTp3.Primary = false;
        btnTp3.Radius = 15;
        btnTp3.Role = ThemeRole.Dns;
        btnTp3.Size = new Size(64, 34);
        btnTp3.TabIndex = 3;
        btnTp3.Tag = "32";
        btnTp3.Text = "32";
        btnTp3.Click += btnTp_Click;
        // 
        // cardAlerts
        // 
        cardAlerts.BorderColor = Color.FromArgb(189, 208, 249);
        cardAlerts.Controls.Add(lblAlertsTitle);
        cardAlerts.Controls.Add(tglNotify);
        cardAlerts.Controls.Add(lblNotify);
        cardAlerts.Controls.Add(lblGain);
        cardAlerts.Controls.Add(btnGain0);
        cardAlerts.Controls.Add(btnGain1);
        cardAlerts.Controls.Add(btnGain2);
        cardAlerts.Controls.Add(btnGain3);
        cardAlerts.FillColor = Color.FromArgb(237, 242, 253);
        cardAlerts.Location = new Point(1216, 410);
        cardAlerts.Name = "cardAlerts";
        cardAlerts.Radius = 16;
        cardAlerts.Role = ThemeRole.Adapters;
        cardAlerts.Size = new Size(584, 160);
        cardAlerts.StripeColor = Color.Empty;
        cardAlerts.TabIndex = 7;
        // 
        // lblAlertsTitle
        // 
        lblAlertsTitle.Location = new Point(16, 10);
        lblAlertsTitle.Name = "lblAlertsTitle";
        lblAlertsTitle.Size = new Size(552, 24);
        lblAlertsTitle.TabIndex = 0;
        lblAlertsTitle.Tag = "medium";
        // 
        // tglNotify
        // 
        tglNotify.Checked = false;
        tglNotify.Location = new Point(16, 44);
        tglNotify.Name = "tglNotify";
        tglNotify.Size = new Size(48, 26);
        tglNotify.TabIndex = 0;
        tglNotify.CheckedChanged += tglNotify_CheckedChanged;
        // 
        // lblNotify
        // 
        lblNotify.Location = new Point(76, 46);
        lblNotify.Name = "lblNotify";
        lblNotify.Size = new Size(492, 22);
        lblNotify.TabIndex = 1;
        lblNotify.Tag = "medium";
        // 
        // lblGain
        // 
        lblGain.Location = new Point(16, 84);
        lblGain.Name = "lblGain";
        lblGain.Size = new Size(552, 22);
        lblGain.TabIndex = 2;
        lblGain.Tag = "medium";
        // 
        // btnGain0
        // 
        btnGain0.Busy = false;
        btnGain0.Glyph = "";
        btnGain0.Location = new Point(16, 112);
        btnGain0.Name = "btnGain0";
        btnGain0.Primary = false;
        btnGain0.Radius = 15;
        btnGain0.Role = ThemeRole.Dns;
        btnGain0.Size = new Size(128, 34);
        btnGain0.TabIndex = 1;
        btnGain0.Tag = "5";
        btnGain0.Click += btnGain_Click;
        // 
        // btnGain1
        // 
        btnGain1.Busy = false;
        btnGain1.Glyph = "";
        btnGain1.Location = new Point(152, 112);
        btnGain1.Name = "btnGain1";
        btnGain1.Primary = false;
        btnGain1.Radius = 15;
        btnGain1.Role = ThemeRole.Dns;
        btnGain1.Size = new Size(128, 34);
        btnGain1.TabIndex = 2;
        btnGain1.Tag = "10";
        btnGain1.Click += btnGain_Click;
        // 
        // btnGain2
        // 
        btnGain2.Busy = false;
        btnGain2.Glyph = "";
        btnGain2.Location = new Point(288, 112);
        btnGain2.Name = "btnGain2";
        btnGain2.Primary = false;
        btnGain2.Radius = 15;
        btnGain2.Role = ThemeRole.Dns;
        btnGain2.Size = new Size(128, 34);
        btnGain2.TabIndex = 3;
        btnGain2.Tag = "20";
        btnGain2.Click += btnGain_Click;
        // 
        // btnGain3
        // 
        btnGain3.Busy = false;
        btnGain3.Glyph = "";
        btnGain3.Location = new Point(424, 112);
        btnGain3.Name = "btnGain3";
        btnGain3.Primary = false;
        btnGain3.Radius = 15;
        btnGain3.Role = ThemeRole.Dns;
        btnGain3.Size = new Size(128, 34);
        btnGain3.TabIndex = 4;
        btnGain3.Tag = "50";
        btnGain3.Click += btnGain_Click;
        // 
        // btnClose
        // 
        btnClose.Busy = false;
        btnClose.Glyph = "";
        btnClose.Location = new Point(828, 586);
        btnClose.Name = "btnClose";
        btnClose.Primary = true;
        btnClose.Radius = 17;
        btnClose.Role = ThemeRole.Actions;
        btnClose.Size = new Size(160, 36);
        btnClose.TabIndex = 3;
        btnClose.Text = "بستن";
        btnClose.Click += btnClose_Click;
        // 
        // SettingsForm
        // 
        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(1820, 704);
        Controls.Add(body);
        Name = "SettingsForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = " ";
        body.ResumeLayout(false);
        cardDomain.ResumeLayout(false);
        pnlDomResult.ResumeLayout(false);
        cardBackup.ResumeLayout(false);
        cardFeatures.ResumeLayout(false);
        cardSound.ResumeLayout(false);
        cardTheme.ResumeLayout(false);
        cardGeneral.ResumeLayout(false);
        cardSmart.ResumeLayout(false);
        cardAdv.ResumeLayout(false);
        cardAlerts.ResumeLayout(false);
        ResumeLayout(false);
    }

    private BoxPanel cardAdv;
    private Label lblAdvTitle;
    private Label lblTestCount;
    private Label lblTestTimeout;
    private Label lblTestParallel;
    private IconButton btnTc0;
    private IconButton btnTc1;
    private IconButton btnTc2;
    private IconButton btnTc3;
    private IconButton btnTt0;
    private IconButton btnTt1;
    private IconButton btnTt2;
    private IconButton btnTt3;
    private IconButton btnTp0;
    private IconButton btnTp1;
    private IconButton btnTp2;
    private IconButton btnTp3;
    private BoxPanel cardSmart;
    private Label lblSmartTitle;
    private ToggleSwitch tglSmart;
    private Label lblSmart;
    private Label lblSmartDesc;
    private IconButton btnSmartClear;
    private BoxPanel cardAlerts;
    private Label lblAlertsTitle;
    private ToggleSwitch tglNotify;
    private Label lblNotify;
    private Label lblGain;
    private IconButton btnGain0;
    private IconButton btnGain1;
    private IconButton btnGain2;
    private IconButton btnGain3;
    private BoxPanel cardGeneral;
    private Label lblGenTitle;
    private ToggleSwitch tglStartup;
    private Label lblStartup;
    private ToggleSwitch tglUpdate;
    private Label lblUpdate;
    private ToggleSwitch tglRollback;
    private Label lblRollback;
    private Label lblAutoTest;
    private IconButton btnAt0;
    private IconButton btnAt1;
    private IconButton btnAt2;
    private IconButton btnAt3;
    private IconButton btnAt4;
    private IconButton btnAt5;
    private ToggleSwitch tglApplyBest;
    private Label lblApplyBest;
    private Label lblAuto;
    private Label lblAutoDesc;
    private ToggleSwitch tglAuto;
    private Label lblThemeTitle;
    private BoxPanel cardTheme;
    private ThemePicker themePicker;
    private BoxPanel cardSound;
    private ToggleSwitch tglSound;
    private Label lblSound;
    private IconButton btnSnd0;
    private IconButton btnSnd1;
    private IconButton btnSnd2;
    private IconButton btnSnd3;
    private IconButton btnSnd4;
    private IconButton btnSnd5;
    private IconButton btnSnd6;
    private IconButton btnSnd7;
    private BodyPanel body;
    private BoxPanel cardDomain;
    private Label lblDomTitle;
    private Label lblDomHint;
    private IconButton btnDomAuto;
    private IconButton btnDomGoogle;
    private IconButton btnDomCloudflare;
    private IconButton btnDomWiki;
    private IconButton btnDomChat;
    private IconButton btnDomMs;
    private IconButton btnDomPs;
    private IconButton btnDomXbox;
    private IconButton btnDomGithub;
    private IconButton btnDomYoutube;
    private IconTextBox txtDomain;
    private IconButton btnDomApply;
    private IconButton btnDomTest;
    private BoxPanel pnlDomResult;
    private Label lblDomResult;
    private Label lblDomPing;
    private BoxPanel cardBackup;
    private Label lblBackupTitle;
    private Label lblBackupHint;
    private IconButton btnExport;
    private IconButton btnImport;
    private BoxPanel cardFeatures;
    private Label lblFeatTitle;
    private Label lblMini;
    private Label lblMiniDesc;
    private ToggleSwitch tglMini;
    private Label lblWatch;
    private Label lblWatchDesc;
    private ToggleSwitch tglWatch;
    private IconButton btnClose;
}
