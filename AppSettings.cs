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
        public bool CheckUpdates { get; set; } = true;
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
