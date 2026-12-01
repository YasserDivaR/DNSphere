using System.Text.Json;

namespace DNSphere;

public class DnsBackupEntry
{
    public List<string> Servers { get; set; } = new();
}

public static class DnsBackup
{
    private static readonly string FilePath = Path.Combine(AppSettings.Folder, "backup.json");
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    private static Dictionary<string, DnsBackupEntry> Read()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var d = JsonSerializer.Deserialize<Dictionary<string, DnsBackupEntry>>(File.ReadAllText(FilePath), Options);
                if (d != null) return d;
            }
        }
        catch { }
        return new Dictionary<string, DnsBackupEntry>();
    }

    private static void Write(Dictionary<string, DnsBackupEntry> d)
    {
        try
        {
            Directory.CreateDirectory(AppSettings.Folder);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(d, Options));
        }
        catch { }
    }

    public static List<string> CurrentServers(AdapterInfo a) =>
        a.IsStaticDns ? new List<string>(a.DnsServers ?? new List<string>()) : new List<string>();

    public static void Save(AdapterInfo a, string[] newServers)
    {
        var current = CurrentServers(a);
        var target = newServers == null ? new List<string>() : newServers.ToList();
        if (current.SequenceEqual(target)) return;

        var d = Read();
        d[a.Id] = new DnsBackupEntry { Servers = current };
        Write(d);
    }

    public static DnsBackupEntry Get(string adapterId)
    {
        var d = Read();
        return d.TryGetValue(adapterId, out var e) ? e : null;
    }
}
