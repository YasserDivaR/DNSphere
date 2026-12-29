using System.Text.Json;

namespace DNSphere;

public class DnsProfile
{
    public string Name { get; set; }
    public string Dns1 { get; set; }
    public string Dns2 { get; set; }

    public DnsEntry ToEntry() => new DnsEntry { Name = Name, Primary = Dns1, Secondary = string.IsNullOrWhiteSpace(Dns2) ? null : Dns2 };
}

public static class ProfileStore
{
    private static readonly string FilePath = Path.Combine(AppSettings.Folder, "profiles.json");
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };

    public static List<DnsProfile> Load()
    {
        try
        {
            if (File.Exists(FilePath))
                return JsonSerializer.Deserialize<List<DnsProfile>>(File.ReadAllText(FilePath), Options) ?? new List<DnsProfile>();
        }
        catch { }
        return new List<DnsProfile>();
    }

    private static void Write(List<DnsProfile> list)
    {
        try
        {
            Directory.CreateDirectory(AppSettings.Folder);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(list, Options));
        }
        catch { }
    }

    public static void Save(string name, string d1, string d2)
    {
        var list = Load();
        list.RemoveAll(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
        list.Add(new DnsProfile { Name = name, Dns1 = d1, Dns2 = d2 });
        Write(list);
    }

    public static void Delete(string name)
    {
        var list = Load();
        list.RemoveAll(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
        Write(list);
    }
}
