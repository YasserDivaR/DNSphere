using System.Drawing.Text;
using System.Reflection;
using System.Runtime.InteropServices;

namespace DNSphere;

public static class UiFont
{
    public const string PreferredName = "Vazirmatn";

    [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
    private static extern int AddFontResourceEx(string lpszFilename, uint fl, IntPtr pdv);
    [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
    private static extern int AddFontResource(string lpszFilename);
    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam,
        uint flags, uint timeout, out IntPtr result);

    private const uint FR_PRIVATE = 0x10;
    private const uint WM_FONTCHANGE = 0x001D;
    private static readonly IntPtr HWND_BROADCAST = new IntPtr(0xFFFF);

    private static readonly PrivateFontCollection PrivateFonts = new();
    private static readonly List<FontFamily> Candidates = new();
    private static FontFamily _family;
    private static FontFamily _medium;
    private static bool _resolved;

    public static bool IsPreferredLoaded { get; private set; }

    private static FontFamily Family
    {
        get
        {
            if (!_resolved) Resolve();
            return _family;
        }
    }

    private static bool IsVazir(FontFamily f) => f.Name.Contains("vazir", StringComparison.OrdinalIgnoreCase);

    private static void Resolve()
    {
        _resolved = true;

        using (var installed = new InstalledFontCollection())
        {
            foreach (var f in installed.Families)
                if (IsVazir(f)) Candidates.Add(f);
        }

        if (Candidates.Count == 0)
        {
            var files = FindFontFiles();
            foreach (var file in files) TryInstall(file);
            foreach (var file in files) RegisterFile(file);

            foreach (var f in PrivateFonts.Families)
                if (IsVazir(f)) Candidates.Add(f);
        }

        if (Candidates.Count > 0)
        {
            _family = Candidates.FirstOrDefault(f => f.Name.Equals(PreferredName, StringComparison.OrdinalIgnoreCase)
                                                     && f.IsStyleAvailable(FontStyle.Regular))
                      ?? Candidates.FirstOrDefault(f => f.IsStyleAvailable(FontStyle.Regular))
                      ?? Candidates[0];
            _medium = Candidates.FirstOrDefault(f => f.Name.Contains("medium", StringComparison.OrdinalIgnoreCase)
                                                     && f.IsStyleAvailable(FontStyle.Regular));
            IsPreferredLoaded = true;
            return;
        }

        using var inst = new InstalledFontCollection();
        _family = inst.Families.FirstOrDefault(f => f.Name == "Segoe UI")
                  ?? (SystemFonts.MessageBoxFont ?? SystemFonts.DefaultFont).FontFamily;
    }

    private static bool IsFontFile(string f) =>
        f.EndsWith(".ttf", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".otf", StringComparison.OrdinalIgnoreCase);

    private static List<string> FindFontFiles()
    {
        var result = new List<string>();

        foreach (var dir in new[] { AppContext.BaseDirectory, Path.Combine(AppContext.BaseDirectory, "Fonts") })
        {
            try
            {
                if (!Directory.Exists(dir)) continue;
                result.AddRange(Directory.GetFiles(dir, "Vazirmatn*").Where(IsFontFile));
            }
            catch { }
        }

        if (result.Count == 0)
        {
            try
            {
                var asm = Assembly.GetExecutingAssembly();
                string tmp = Path.Combine(Path.GetTempPath(), "DNSphere_Fonts");
                foreach (var res in asm.GetManifestResourceNames().Where(IsFontFile))
                {
                    using var s = asm.GetManifestResourceStream(res);
                    if (s == null) continue;

                    Directory.CreateDirectory(tmp);
                    string path = Path.Combine(tmp, res);
                    if (!File.Exists(path) || new FileInfo(path).Length != s.Length)
                    {
                        using var fs = File.Create(path);
                        s.CopyTo(fs);
                    }
                    result.Add(path);
                }
            }
            catch { }
        }

        return result.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    private static void TryInstall(string file)
    {
        string name = Path.GetFileNameWithoutExtension(file);
        string type = file.EndsWith(".otf", StringComparison.OrdinalIgnoreCase) ? " (OpenType)" : " (TrueType)";
        string regName = name + type;
        const string key = @"Software\Microsoft\Windows NT\CurrentVersion\Fonts";

        try
        {
            string sysDir = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
            string dest = Path.Combine(sysDir, Path.GetFileName(file));
            if (!File.Exists(dest)) File.Copy(file, dest, false);

            using (var k = Microsoft.Win32.Registry.LocalMachine.CreateSubKey(key))
                k?.SetValue(regName, Path.GetFileName(file));

            AddFontResource(dest);
            Broadcast();
            return;
        }
        catch { }

        try
        {
            string userDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                @"Microsoft\Windows\Fonts");
            Directory.CreateDirectory(userDir);
            string dest = Path.Combine(userDir, Path.GetFileName(file));
            if (!File.Exists(dest)) File.Copy(file, dest, false);

            using (var k = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(key))
                k?.SetValue(regName, dest);

            AddFontResource(dest);
            Broadcast();
        }
        catch { }
    }

    private static void Broadcast()
    {
        try { SendMessageTimeout(HWND_BROADCAST, WM_FONTCHANGE, IntPtr.Zero, IntPtr.Zero, 2, 1000, out _); }
        catch { }
    }

    private static void RegisterFile(string path)
    {
        try
        {
            AddFontResourceEx(path, FR_PRIVATE, IntPtr.Zero);

            PrivateFonts.AddFontFile(path);
        }
        catch { }
    }

    public static void DrawTitle(Graphics g, Rectangle bar, string text)
    {
        using var f = GetMedium(11F);
        TextRenderer.DrawText(g, text, f, bar, Color.White,
            TextFormatFlags.Right | TextFormatFlags.RightToLeft | TextFormatFlags.VerticalCenter |
            TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
    }

    public const float BaseSize = 10F;

    public static Font GetMedium(float size = BaseSize)
    {
        _ = Family;
        try
        {
            if (_medium != null) return new Font(_medium, size, FontStyle.Regular);
            var fam = Family;
            return new Font(fam, size, fam.IsStyleAvailable(FontStyle.Bold) ? FontStyle.Bold : FontStyle.Regular);
        }
        catch
        {
            return Get();
        }
    }

    private static bool IsMedium(Control c) => c.Tag is string t && t == "medium";

    public static Font GetFor(Control c) => IsMedium(c) ? GetMedium() : Get();

    public static Font Get(float size = BaseSize, FontStyle style = FontStyle.Regular)
    {
        var fam = Family;
        try
        {
            return new Font(fam, BaseSize, FontStyle.Regular);
        }
        catch
        {
            return new Font(SystemFonts.MessageBoxFont ?? SystemFonts.DefaultFont, FontStyle.Regular);
        }
    }

    public static void ApplyTo(Control root)
    {
        root.Font = Get(root.Font.Size, root.Font.Style);
        ApplyToolStrip(root);
        ApplyChildren(root);
    }

    private static void ApplyToolStrip(Control c)
    {
        if (c is not ToolStrip ts) return;

        string iconFamily;
        using (var f = Icons.GetFont(10F)) iconFamily = f.FontFamily.Name;

        foreach (ToolStripItem item in ts.Items)
        {
            if (item.Font.FontFamily.Name == iconFamily) continue;
            item.Font = Get(item.Font.Size, item.Font.Style);
        }
    }

    public static void Lock(Control c)
    {
        void Fix()
        {
            if (!IsOurs(c.Font)) c.Font = Get();
        }
        Fix();
        c.FontChanged += (s, e) => Fix();
        c.HandleCreated += (s, e) => Fix();
        c.GotFocus += (s, e) => Fix();
    }

    public static void ApplyMenu(ToolStrip ts)
    {
        ts.Font = Get();
        ApplyMenuItems(ts.Items);
    }

    private static void ApplyMenuItems(ToolStripItemCollection items)
    {
        string iconFamily = IconFamilyName();
        foreach (ToolStripItem item in items)
        {
            if (item.Font.FontFamily.Name != iconFamily) item.Font = item.Tag is string t && t == "medium" ? GetMedium() : Get();
            if (item is ToolStripDropDownItem dd)
            {
                dd.DropDown.Font = Get();
                ApplyMenuItems(dd.DropDownItems);
            }
        }
    }

    public static void StyleTip(ToolTip tip)
    {
        tip.ShowAlways = true;
        tip.InitialDelay = 350;
        tip.ReshowDelay = 120;
        tip.AutoPopDelay = 9000;
        tip.OwnerDraw = true;
        tip.Popup += (s, e) =>
        {
            try
            {
                string text = e.AssociatedControl == null ? "" : tip.GetToolTip(e.AssociatedControl);
                using var f = Get();
                var sz = TextRenderer.MeasureText(text ?? "", f, new Size(360, 0),
                    TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
                e.ToolTipSize = new Size(Math.Max(40, sz.Width + 18), Math.Max(24, sz.Height + 12));
            }
            catch { }
        };
        tip.Draw += (s, e) =>
        {
            try
            {
                var th = ThemeManager.Current;
                var g = e.Graphics;
                using (var b = new SolidBrush(th.Surface)) g.FillRectangle(b, e.Bounds);
                using (var p = new Pen(th.A1)) g.DrawRectangle(p, 0, 0, e.Bounds.Width - 1, e.Bounds.Height - 1);
                using var f = Get();
                var fl = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter |
                         (L.Rtl ? TextFormatFlags.Right | TextFormatFlags.RightToLeft : TextFormatFlags.Left);
                TextRenderer.DrawText(g, e.ToolTipText, f, new Rectangle(9, 4, e.Bounds.Width - 18, e.Bounds.Height - 8), th.Text, fl);
            }
            catch
            {
                e.DrawBackground();
                e.DrawText();
            }
        };
    }

    public static void Guard(Control root)
    {
        GuardOne(root);
        foreach (Control c in root.Controls)
        {
            if (c is AdapterCard || c is DnsCard || c is IconButton || c is IconTextBox) continue;
            Guard(c);
        }
    }

    private static string IconFamilyName()
    {
        using var f = Icons.GetFont(10F);
        return f.FontFamily.Name;
    }

    private static void GuardOne(Control c)
    {
        if (c.Font.FontFamily.Name == IconFamilyName()) return;

        c.FontChanged += (s, e) => Enforce(c);

        if (c is ToolStrip ts)
            ts.FontChanged += (s, e) => ApplyToolStrip(ts);
    }

    private static bool IsOurs(Font f)
    {
        using var want = Get();
        using var med = GetMedium();
        return (f.FontFamily.Name == want.FontFamily.Name && f.Size == want.Size && f.Style == want.Style)
            || (f.FontFamily.Name == med.FontFamily.Name && f.Size == med.Size && f.Style == med.Style);
    }

    private static void Enforce(Control c)
    {
        if (!IsOurs(c.Font)) c.Font = GetFor(c);
    }

    private static void ApplyChildren(Control parent)
    {
        foreach (Control c in parent.Controls)
        {
            if (c is AdapterCard || c is DnsCard || c is IconButton || c is IconTextBox) continue;

            c.Font = GetFor(c);
            ApplyToolStrip(c);
            ApplyChildren(c);
        }
    }

    public static void TryApplyToMaterialSkin(object manager)
    {
        if (manager == null) return;
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        var type = manager.GetType();

        foreach (var f in type.GetFields(flags))
        {
            try
            {
                if (f.FieldType == typeof(Font) && f.GetValue(manager) is Font old)
                    f.SetValue(manager, Get(old.Size, old.Style));
            }
            catch { }
        }

        foreach (var p in type.GetProperties(flags))
        {
            try
            {
                if (p.PropertyType == typeof(Font) && p.CanRead && p.CanWrite &&
                    p.GetIndexParameters().Length == 0 && p.GetValue(manager) is Font old)
                    p.SetValue(manager, Get(old.Size, old.Style));
            }
            catch { }
        }
    }
}
