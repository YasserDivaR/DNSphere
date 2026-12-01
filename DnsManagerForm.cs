namespace DNSphere;

public partial class DnsManagerForm : ReaLTaiizor.Forms.MaterialForm
{
    private readonly List<DnsEntry> _custom;
    private List<DnsEntry> _online;
    private readonly List<DnsCard> _cards = new();
    private DnsCard _selected;
    private StatusRenderer statusRenderer;

    public bool Changed { get; private set; }

    public DnsManagerForm()
    {
        _custom = DnsListService.LoadCustom();
        _online = DnsListService.LoadLocal();

        InitializeComponent();

        statusRenderer = new StatusRenderer();
        statusStrip.Renderer = statusRenderer;
        lblStatusIcon.Font = Icons.GetFont(13F);

        ReaLTaiizor.Manager.MaterialSkinManager.Instance.AddFormToManage(this);
        ThemeManager.ApplyMaterial();
        UiFont.TryApplyToMaterialSkin(ReaLTaiizor.Manager.MaterialSkinManager.Instance);

        Text = " ";

        MinimumSize = new Size(Width - ClientSize.Width + 684, Height - ClientSize.Height + 686);
        Icon = Icons.AppIcon(Color.FromArgb(37, 99, 235));
        DoubleBuffered = true;
        SetStyle(ControlStyles.ResizeRedraw, true);

        new ModernScrollBar { Role = ThemeRole.Dns }.Attach(flow);

        var fixTitle = ThemeGuard.Pin(lblTitle, () => body.ColorAtY(lblTitle.Top + lblTitle.Height / 2), () => ThemeManager.Current.LabelColor(ThemeRole.Dns));
        var fixInfo = ThemeGuard.Pin(lblInfo, () => body.ColorAtY(lblInfo.Top + lblInfo.Height / 2), () => ThemeManager.Current.TextSub);
        _fixLabels = () => { fixTitle(); fixInfo(); };
        body.SizeChanged += (s, e) => _fixLabels();
        ThemeManager.Changed += OnThemeChanged;
        L.Changed += OnLanguageChanged;
        ApplyLanguage();

        KeyPreview = true;
        KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };

        UiFont.ApplyTo(this);
        UiFont.Guard(this);
        Shown += (s, e) =>
        {
            UiFont.TryApplyToMaterialSkin(ReaLTaiizor.Manager.MaterialSkinManager.Instance);
            UiFont.ApplyTo(this);
            _fixLabels();
            Invalidate(true);
        };

        UpdateButtons();
        Rebuild(null);
    }

    private Action _fixLabels;

    private void OnLanguageChanged()
    {
        ApplyLanguage();
        if (_statusBuilder != null) Msg(_statusBuilder, _statusError);
        Invalidate(true);
    }

    private void ApplyLanguage()
    {
        lblTitle.Text = L.T("mgrTitle");
        lblInfo.Text = L.T("mgrInfo");
        txtName.Hint = L.T("hintName");
        txtNote.Hint = L.T("hintNote");
        txtDns1.Hint = L.T("hintPrimary");
        txtDns2.Hint = L.T("hintSecondary");
        btnAdd.Text = L.T("add");
        btnSave.Text = L.T("saveEdit");
        btnDelete.Text = L.T("delete");
        btnImport.Text = L.T("import");
        btnExport.Text = L.T("export");
        btnClose.Text = L.T("close");
        txtSearch.Hint = L.T("search");
        txtSearch.ApplyDirection();

        var rtl = L.Rtl ? RightToLeft.Yes : RightToLeft.No;
        var align = L.Rtl ? ContentAlignment.MiddleLeft : ContentAlignment.MiddleRight;
        lblTitle.RightToLeft = rtl;
        lblTitle.TextAlign = align;
        lblInfo.RightToLeft = rtl;
        lblInfo.TextAlign = align;
        statusStrip.RightToLeft = rtl;
        lblStatus.RightToLeft = rtl;
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
    }

    private void txtSearch_TextChanged(object sender, EventArgs e) => ApplyFilter();

    private void ApplyFilter()
    {
        string q = (txtSearch.Text ?? "").Trim();
        flow.SuspendLayout();
        foreach (var c in _cards)
        {
            bool match = q.Length == 0 ||
                Has(c.Entry.Name, q) || Has(c.Entry.Primary, q) || Has(c.Entry.Secondary, q) || Has(c.Entry.Description, q);
            if (c.Visible != match) c.Visible = match;
        }
        flow.ResumeLayout(true);
        flow.AutoScrollPosition = new Point(0, 0);
    }

    private static bool Has(string s, string q) =>
        !string.IsNullOrEmpty(s) && s.Contains(q, StringComparison.OrdinalIgnoreCase);
    private bool _statusError;
    private string _statusRaw;

    private void OnThemeChanged()
    {
        _fixLabels();
        var th = ThemeManager.Current;
        var color = _statusError ? th.ErrText : th.OkText;
        lblStatus.ForeColor = color;
        lblStatusIcon.ForeColor = color;
        statusStrip.Invalidate();
        Invalidate(true);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        ThemeManager.Changed -= OnThemeChanged;
        L.Changed -= OnLanguageChanged;
        base.OnFormClosed(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        UiFont.DrawTitle(e.Graphics, new Rectangle(16, 24, ClientSize.Width - 32, 40), L.T("mgrTitleBar"));
        using var pen = new Pen(ThemeManager.Current.Primary, 2F) { Alignment = System.Drawing.Drawing2D.PenAlignment.Inset };
        var r = ClientRectangle;
        e.Graphics.DrawRectangle(pen, r.X, r.Y, r.Width - 1, r.Height - 1);
    }

    private void btnAdd_Click(object sender, EventArgs e) => AddEntry();
    private void btnSave_Click(object sender, EventArgs e) => SaveEdit();
    private void btnDelete_Click(object sender, EventArgs e) => DeleteEntry();
    private void btnImport_Click(object sender, EventArgs e) => ImportJson();
    private void btnExport_Click(object sender, EventArgs e) => ExportJson();
    private void btnClose_Click(object sender, EventArgs e) => Close();

    private void Rebuild(DnsEntry select)
    {
        flow.SuspendLayout();
        foreach (var c in flow.Controls.Cast<Control>().ToList()) { flow.Controls.Remove(c); c.Dispose(); }
        _cards.Clear();
        _selected = null;

        var names = new HashSet<string>(_custom.Select(c => c.Name), StringComparer.OrdinalIgnoreCase);
        var all = new List<DnsEntry>(_custom);
        all.AddRange(_online.Where(o => !names.Contains(o.Name)));

        foreach (var entry in all)
        {
            var card = new DnsCard(entry);
            card.Click += (s, e) => Select((DnsCard)s);
            flow.Controls.Add(card);
            _cards.Add(card);
        }
        ResizeCards();
        flow.ResumeLayout(true);

        if (!string.IsNullOrWhiteSpace(txtSearch.Text)) ApplyFilter();

        var target = select == null ? null : _cards.FirstOrDefault(c => c.Entry.Name.Equals(select.Name, StringComparison.OrdinalIgnoreCase));
        if (target != null) Select(target); else UpdateButtons();
    }

    private void ResizeCards()
    {
        foreach (var c in _cards)
            if (c.Width != 290) c.Width = 290;
    }

    private void Select(DnsCard card)
    {
        if (_selected != null) _selected.Selected = false;
        _selected = card;
        card.Selected = true;

        txtName.Text = card.Entry.Name;
        txtNote.Text = card.Entry.Description ?? "";
        txtDns1.Text = card.Entry.Primary;
        txtDns2.Text = card.Entry.Secondary ?? "";
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        bool custom = _selected != null && _selected.Entry.IsCustom;
        btnSave.Enabled = custom;
        btnDelete.Enabled = custom;
        btnExport.Enabled = _custom.Count > 0;
    }

    private bool TryReadFields(out DnsEntry entry, string ignoreName)
    {
        entry = null;
        string name = txtName.Text.Trim();
        string d1 = txtDns1.Text.Trim();
        string d2 = txtDns2.Text.Trim();

        if (name.Length == 0) { Msg(() => L.T("nameRequired"), true); return false; }
        if (!DnsListService.IsIPv4(d1)) { Msg(() => L.T("dns1Invalid"), true); return false; }
        if (d2.Length > 0 && !DnsListService.IsIPv4(d2)) { Msg(() => L.T("dns2Invalid"), true); return false; }
        if (_custom.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase) &&
                             !c.Name.Equals(ignoreName, StringComparison.OrdinalIgnoreCase)))
        { Msg(() => L.T("nameExists"), true); return false; }

        entry = new DnsEntry
        {
            Name = name,
            Primary = d1,
            Secondary = d2.Length > 0 ? d2 : null,
            Description = string.IsNullOrWhiteSpace(txtNote.Text) ? null : txtNote.Text.Trim(),
            IsCustom = true
        };
        return true;
    }

    private void AddEntry()
    {
        if (!TryReadFields(out var entry, null)) return;
        _custom.Insert(0, entry);
        Commit(entry, () => L.T("added"));
    }

    private void SaveEdit()
    {
        if (_selected == null || !_selected.Entry.IsCustom) return;
        string old = _selected.Entry.Name;
        if (!TryReadFields(out var entry, old)) return;

        int i = _custom.FindIndex(c => c.Name.Equals(old, StringComparison.OrdinalIgnoreCase));
        if (i < 0) return;
        _custom[i] = entry;
        Commit(entry, () => L.T("saved"));
    }

    private void DeleteEntry()
    {
        if (_selected == null || !_selected.Entry.IsCustom) return;
        string name = _selected.Entry.Name;
        if (MessageBox.Show(this, L.F("deleteAsk", name), L.T("deleteTitle"),
                MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

        _custom.RemoveAll(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        txtName.Text = txtNote.Text = txtDns1.Text = txtDns2.Text = "";
        Commit(null, () => L.T("deleted"));
    }

    private void ImportJson()
    {
        using var dlg = new OpenFileDialog { Filter = "JSON (*.json)|*.json", Title = "Import DNS list" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            var items = DnsListService.ParseCustomJson(File.ReadAllText(dlg.FileName));
            if (items.Count == 0) { Msg(() => L.T("noValidInFile"), true); return; }

            int added = 0, updated = 0;
            foreach (var it in items)
            {
                int i = _custom.FindIndex(c => c.Name.Equals(it.Name, StringComparison.OrdinalIgnoreCase));
                if (i >= 0) { _custom[i] = it; updated++; }
                else { _custom.Add(it); added++; }
            }
            Commit(null, () => L.F("importDone", added, updated));
        }
        catch (Exception ex)
        {
            Msg(() => L.T("jsonInvalid") + ex.Message, true);
        }
    }

    private void ExportJson()
    {
        using var dlg = new SaveFileDialog { Filter = "JSON (*.json)|*.json", FileName = "DNS_Custom.json", Title = "Export DNS list" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            File.WriteAllText(dlg.FileName, DnsListService.ToCustomJson(_custom), new System.Text.UTF8Encoding(false));
            Msg(() => L.F("exported", _custom.Count), false);
        }
        catch (Exception ex) { Msg(() => L.T("fileSaveError") + ex.Message, true); }
    }

    private void Commit(DnsEntry select, Func<string> message)
    {
        try
        {
            DnsListService.SaveCustom(_custom);
            Changed = true;
            Rebuild(select);
            Msg(message, false);
        }
        catch (Exception ex)
        {
            Msg(() => L.T("customSaveError") + ex.Message, true);
        }
    }

    private Func<string> _statusBuilder;

    private void Msg(Func<string> build, bool error)
    {
        Msg(build(), error);
        _statusBuilder = build;
    }

    private void Msg(string text, bool error)
    {
        _statusBuilder = null;
        bool empty = string.IsNullOrWhiteSpace(text);
        _statusRaw = text;
        _statusError = error;
        var color = error ? ThemeManager.Current.ErrText : ThemeManager.Current.OkText;

        lblStatus.Text = L.Rtl ? MainForm.FixBidi(text) : text;
        lblStatus.ForeColor = color;
        lblStatusIcon.ForeColor = color;
        lblStatusIcon.Text = empty ? "" : (error ? Icons.Warning : Icons.Check);

        statusRenderer.Kind = empty ? StatusKind.Neutral : (error ? StatusKind.Error : StatusKind.Ok);
        statusStrip.Invalidate();
    }
}
