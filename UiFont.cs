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
        using var f = new Font(Get().FontFamily, 11F, FontStyle.Regular);
        TextRenderer.DrawText(g, text, f, bar, Color.White,
            TextFormatFlags.Right | TextFormatFlags.RightToLeft | TextFormatFlags.VerticalCenter |
            TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
    }

    public const float BaseSize = 10F;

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
        return f.FontFamily.Name == want.FontFamily.Name && f.Size == want.Size && f.Style == want.Style;
    }

    private static void Enforce(Control c)
    {
        if (!IsOurs(c.Font)) c.Font = Get();
    }

    private static void ApplyChildren(Control parent)
    {
        foreach (Control c in parent.Controls)
        {
            if (c is AdapterCard || c is DnsCard || c is IconButton || c is IconTextBox) continue;

            c.Font = Get(c.Font.Size, c.Font.Style);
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
