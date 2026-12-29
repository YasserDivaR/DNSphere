using System.Text.Json;

namespace DNSphere;

public static class PingHistory
{
    private const int MaxSamples = 30;
    private static readonly string FilePath = Path.Combine(AppSettings.Folder, "history.json");
    private static Dictionary<string, List<long>> _d;
    private static readonly object Gate = new();

    private static Dictionary<string, List<long>> Data
    {
        get
        {
            if (_d != null) return _d;
            try
            {
                if (File.Exists(FilePath))
                    _d = JsonSerializer.Deserialize<Dictionary<string, List<long>>>(File.ReadAllText(FilePath));
            }
            catch { }
            return _d ??= new Dictionary<string, List<long>>();
        }
    }

    public static void Reload()
    {
        lock (Gate) _d = null;
    }

    public static void Add(string ip, long ms)
    {
        if (string.IsNullOrWhiteSpace(ip)) return;
        lock (Gate)
        {
            if (!Data.TryGetValue(ip, out var list)) Data[ip] = list = new List<long>();
            list.Add(ms);
            while (list.Count > MaxSamples) list.RemoveAt(0);
        }
    }

    public static List<long> Get(string ip)
    {
        lock (Gate)
            return Data.TryGetValue(ip ?? "", out var l) ? new List<long>(l) : new List<long>();
    }

    public static long Last(string ip)
    {
        var l = Get(ip);
        return l.Count > 0 ? l[^1] : -1;
    }

    public static void Save()
    {
        try
        {
            lock (Gate)
            {
                Directory.CreateDirectory(AppSettings.Folder);
                File.WriteAllText(FilePath, JsonSerializer.Serialize(Data));
            }
        }
        catch { }
    }
}
