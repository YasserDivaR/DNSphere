using System.Globalization;
using System.Text.Json;

namespace DNSphere;

public static class StatsStore
{
    public class DayRec
    {
        public int Applies { get; set; }
        public int Tests { get; set; }
        public int PingCount { get; set; }
        public int Fails { get; set; }
        public long PingSum { get; set; }
        public int Rollbacks { get; set; }
        public int External { get; set; }
    }

    public class DnsRec
    {
        public string Name { get; set; } = "";
        public int Applies { get; set; }
        public int PingCount { get; set; }
        public int Fails { get; set; }
        public long PingSum { get; set; }
    }

    public class Data
    {
        public Dictionary<string, DayRec> Days { get; set; } = new();
        public Dictionary<string, DnsRec> Dns { get; set; } = new();
    }

    public class Row
    {
        public string Name = "";
        public string Ip = "";
        public int Count;
        public long Avg;
    }

    public class Snapshot
    {
        public int WeekApplies;
        public int WeekTests;
        public long WeekAvg = -1;
        public List<Row> Top = new();
        public Row Fastest;
        public Row Slowest;
        public int Rollbacks;
        public int External;
        public int TimeoutPercent = -1;
    }

    private const int KeepDays = 90;
    private const int MinSamples = 3;
    private static readonly string FilePath = Path.Combine(AppSettings.Folder, "stats.json");
    private static readonly object Gate = new();
    private static Data _d;
    private static System.Threading.Timer _timer;

    private static Data D
    {
        get
        {
            if (_d != null) return _d;
            try
            {
                if (File.Exists(FilePath)) _d = JsonSerializer.Deserialize<Data>(File.ReadAllText(FilePath));
            }
            catch { }
            _d ??= new Data();
            _d.Days ??= new();
            _d.Dns ??= new();
            return _d;
        }
    }

    private static string Today => DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static DayRec Day()
    {
        var days = D.Days;
        if (!days.TryGetValue(Today, out var r)) days[Today] = r = new DayRec();
        return r;
    }

    private static DnsRec Dns(string ip, string name)
    {
        if (!D.Dns.TryGetValue(ip, out var r)) D.Dns[ip] = r = new DnsRec();
        if (!string.IsNullOrWhiteSpace(name)) r.Name = name;
        return r;
    }

    private static void Touch()
    {
        try
        {
            _timer?.Dispose();
            _timer = new System.Threading.Timer(_ => Flush(), null, 4000, System.Threading.Timeout.Infinite);
        }
        catch { }
    }

    public static void RecordApply(string ip, string name)
    {
        if (string.IsNullOrWhiteSpace(ip)) return;
        lock (Gate)
        {
            Day().Applies++;
            Dns(ip, name).Applies++;
            Touch();
        }
    }

    public static void RecordPing(string ip, string name, long ms)
    {
        if (string.IsNullOrWhiteSpace(ip)) return;
        lock (Gate)
        {
            var day = Day();
            var rec = Dns(ip, name);
            day.Tests++;
            if (ms >= 0)
            {
                day.PingCount++;
                day.PingSum += ms;
                rec.PingCount++;
                rec.PingSum += ms;
            }
            else
            {
                day.Fails++;
                rec.Fails++;
            }
            Touch();
        }
    }

    public static void RecordRollback()
    {
        lock (Gate)
        {
            Day().Rollbacks++;
            Touch();
        }
    }

    public static void RecordExternal()
    {
        lock (Gate)
        {
            Day().External++;
            Touch();
        }
    }

    public static void Reload()
    {
        lock (Gate)
        {
            _timer?.Dispose();
            _timer = null;
            _d = null;
        }
    }

    public static void Clear()
    {
        lock (Gate)
        {
            _timer?.Dispose();
            _timer = null;
            _d = new Data();
            SaveLocked();
        }
    }

    public static void Flush()
    {
        lock (Gate)
        {
            if (_d == null) return;
            SaveLocked();
        }
    }

    private static void SaveLocked()
    {
        try
        {
            var cut = DateTime.Now.AddDays(-KeepDays).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            foreach (var k in D.Days.Keys.Where(k => string.CompareOrdinal(k, cut) < 0).ToList()) D.Days.Remove(k);
            Directory.CreateDirectory(AppSettings.Folder);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(D));
        }
        catch { }
    }

    public static Snapshot Get()
    {
        var s = new Snapshot();
        lock (Gate)
        {
            string from = DateTime.Now.AddDays(-6).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            long sum = 0;
            int cnt = 0, fails = 0, ok = 0;
            foreach (var kv in D.Days)
            {
                var d = kv.Value;
                s.Rollbacks += d.Rollbacks;
                s.External += d.External;
                fails += d.Fails;
                ok += d.PingCount;
                if (string.CompareOrdinal(kv.Key, from) < 0) continue;
                s.WeekApplies += d.Applies;
                s.WeekTests += d.Tests;
                sum += d.PingSum;
                cnt += d.PingCount;
            }
            if (cnt > 0) s.WeekAvg = sum / cnt;
            if (fails + ok > 0) s.TimeoutPercent = (int)Math.Round(100.0 * fails / (fails + ok));

            s.Top = D.Dns.Where(kv => kv.Value.Applies > 0)
                .OrderByDescending(kv => kv.Value.Applies)
                .Take(3)
                .Select(kv => new Row { Ip = kv.Key, Name = NameOf(kv.Key, kv.Value), Count = kv.Value.Applies })
                .ToList();

            var ranked = D.Dns.Where(kv => kv.Value.PingCount >= MinSamples)
                .Select(kv => new Row
                {
                    Ip = kv.Key,
                    Name = NameOf(kv.Key, kv.Value),
                    Count = kv.Value.PingCount,
                    Avg = kv.Value.PingSum / kv.Value.PingCount
                })
                .OrderBy(r => r.Avg)
                .ToList();
            if (ranked.Count > 0)
            {
                s.Fastest = ranked[0];
                s.Slowest = ranked[^1];
            }
        }
        return s;
    }

    private static string NameOf(string ip, DnsRec r) => string.IsNullOrWhiteSpace(r.Name) ? ip : r.Name;
}
