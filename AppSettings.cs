using System.Text.Json;

namespace DNSphere;

public static class AppSettings
{
    private sealed class Data
    {
        public string Theme { get; set; } = "blue";
        public string Lang { get; set; } = "fa";
        public bool CloseToTray { get; set; }
        public bool StartWithWindows { get; set; }
        public bool CheckUpdates { get; set; }
        public bool CompactCards { get; set; }
        public int AutoTestMinutes { get; set; }
        public bool AutoRollback { get; set; } = true;
        public Dictionary<string, int[]> Sizes { get; set; } = new();
        public string TestDomain { get; set; } = "";
        public bool MiniMode { get; set; }
        public bool WatchDnsChanges { get; set; }
        public int[] MiniPos { get; set; }
        public bool AlertSound { get; set; } = true;
        public string AlertSoundName { get; set; } = "Chime";
        public bool AutoApplyOnStart { get; set; }
        public bool AutoApplyBest { get; set; }
        public bool TrayNotify { get; set; } = true;
        public int TestCount { get; set; } = 2;
        public int TestTimeout { get; set; } = 1500;
        public int TestParallel { get; set; } = 8;
        public int AutoMinGain { get; set; } = 10;
        public bool SmartDns { get; set; }
        public Dictionary<string, string[]> SmartMap { get; set; } = new();
        public string[] LastDns { get; set; }
        public string LastAdapterId { get; set; } = "";
    }

    public static readonly string Folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DNSphere");

    private static readonly string FilePath = Path.Combine(Folder, "settings.json");
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    private static Data _d = new();

    public static string Theme { get => _d.Theme; set { _d.Theme = value; Save(); } }
    public static string Lang { get => _d.Lang; set { _d.Lang = value; Save(); } }
    public static bool CloseToTray { get => _d.CloseToTray; set { _d.CloseToTray = value; Save(); } }
    public static bool StartWithWindows { get => _d.StartWithWindows; set { _d.StartWithWindows = value; Save(); } }
    public static bool CheckUpdates { get => _d.CheckUpdates; set { _d.CheckUpdates = value; Save(); } }

    public static bool CompactCards { get => _d.CompactCards; set { _d.CompactCards = value; Save(); } }

    public static int AutoTestMinutes { get => _d.AutoTestMinutes; set { _d.AutoTestMinutes = value; Save(); } }
    public static bool AutoRollback { get => _d.AutoRollback; set { _d.AutoRollback = value; Save(); } }

    public static string TestDomain { get => _d.TestDomain ?? ""; set { _d.TestDomain = value ?? ""; Save(); } }
    public static bool MiniMode { get => _d.MiniMode; set { _d.MiniMode = value; Save(); } }
    public static bool AlertSound { get => _d.AlertSound; set { _d.AlertSound = value; Save(); } }
    public static string AlertSoundName { get => Array.IndexOf(SoundHelper.Keys, _d.AlertSoundName) < 0 ? "Chime" : _d.AlertSoundName; set { _d.AlertSoundName = value; Save(); } }
    public static int TestCount { get => Array.IndexOf(new[] { 1, 2, 3, 5 }, _d.TestCount) < 0 ? 2 : _d.TestCount; set { _d.TestCount = value; Save(); } }
    public static int TestTimeout { get => Array.IndexOf(new[] { 1000, 1500, 2500, 4000 }, _d.TestTimeout) < 0 ? 1500 : _d.TestTimeout; set { _d.TestTimeout = value; Save(); } }
    public static int TestParallel { get => Array.IndexOf(new[] { 4, 8, 16, 32 }, _d.TestParallel) < 0 ? 8 : _d.TestParallel; set { _d.TestParallel = value; Save(); } }
    public static bool TrayNotify { get => _d.TrayNotify; set { _d.TrayNotify = value; Save(); } }
    public static int AutoMinGain { get => Array.IndexOf(new[] { 5, 10, 20, 50 }, _d.AutoMinGain) < 0 ? 10 : _d.AutoMinGain; set { _d.AutoMinGain = value; Save(); } }
    public static bool SmartDns { get => _d.SmartDns; set { _d.SmartDns = value; Save(); } }
    public static int SmartCount => _d.SmartMap?.Count ?? 0;

    public static string[] SmartGet(string key) =>
        _d.SmartMap != null && _d.SmartMap.TryGetValue(key, out var v) && v is { Length: > 0 } ? v : null;

    public static void SmartSet(string key, string[] servers)
    {
        _d.SmartMap ??= new Dictionary<string, string[]>();
        if (servers == null || servers.Length == 0) _d.SmartMap.Remove(key);
        else _d.SmartMap[key] = servers;
        Save();
    }

    public static void SmartClear()
    {
        _d.SmartMap = new Dictionary<string, string[]>();
        Save();
    }

    public static bool AutoApplyBest { get => _d.AutoApplyBest; set { _d.AutoApplyBest = value; Save(); } }
    public static bool AutoApplyOnStart { get => _d.AutoApplyOnStart; set { _d.AutoApplyOnStart = value; Save(); } }
    public static string[] LastDns { get => _d.LastDns is { Length: > 0 } ? _d.LastDns : null; set { _d.LastDns = value; Save(); } }
    public static string LastAdapterId { get => _d.LastAdapterId ?? ""; set { _d.LastAdapterId = value ?? ""; Save(); } }
    public static bool WatchDnsChanges { get => _d.WatchDnsChanges; set { _d.WatchDnsChanges = value; Save(); } }
    public static int[] MiniPos { get => _d.MiniPos is { Length: 2 } ? _d.MiniPos : null; set { _d.MiniPos = value; Save(); } }

    public static int[] GetSize(string key) =>
        _d.Sizes != null && _d.Sizes.TryGetValue(key, out var v) && v is { Length: 2 } ? v : null;

    public static void SetSize(string key, int w, int h)
    {
        _d.Sizes ??= new Dictionary<string, int[]>();
        if (_d.Sizes.TryGetValue(key, out var old) && old is { Length: 2 } && old[0] == w && old[1] == h) return;
        _d.Sizes[key] = new[] { w, h };
        Save();
    }

    public static void Load()
    {
        try
        {
            if (File.Exists(FilePath))
                _d = JsonSerializer.Deserialize<Data>(File.ReadAllText(FilePath), Options) ?? new Data();
        }
        catch { _d = new Data(); }
    }

    private static void Save()
    {
        try
        {
            Directory.CreateDirectory(Folder);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(_d, Options));
        }
        catch { }
    }
}

public static class FormMemory
{
    public static void Restore(Form f, string key)
    {
        var v = AppSettings.GetSize(key);
        if (v != null)
        {
            var wa = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1920, 1080);
            int w = Math.Min(Math.Max(v[0], f.MinimumSize.Width), Math.Max(wa.Width, f.MinimumSize.Width));
            int h = Math.Min(Math.Max(v[1], f.MinimumSize.Height), Math.Max(wa.Height, f.MinimumSize.Height));
            f.Size = new Size(w, h);
        }

        f.ResizeEnd += (s, e) => Remember(f, key);
        f.FormClosed += (s, e) => Remember(f, key);
    }

    private static void Remember(Form f, string key)
    {
        Size sz = f.WindowState == FormWindowState.Normal ? f.Size : f.RestoreBounds.Size;
        if (sz.Width <= 0 || sz.Height <= 0) return;
        AppSettings.SetSize(key, sz.Width, sz.Height);
    }
}
