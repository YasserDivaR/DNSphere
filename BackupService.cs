using System.IO.Compression;

namespace DNSphere;

public static class BackupService
{
    private static readonly string[] AppDataFiles = { "settings.json", "profiles.json", "history.json", "stats.json" };
    private const string CustomName = "DNS_Custom.json";

    public static void Export(string zipPath)
    {
        StatsStore.Flush();
        PingHistory.Save();
        if (File.Exists(zipPath)) File.Delete(zipPath);
        using var zip = ZipFile.Open(zipPath, ZipArchiveMode.Create);
        foreach (var name in AppDataFiles)
        {
            string path = Path.Combine(AppSettings.Folder, name);
            if (File.Exists(path)) zip.CreateEntryFromFile(path, name);
        }
        if (File.Exists(DnsListService.CustomFilePath))
            zip.CreateEntryFromFile(DnsListService.CustomFilePath, CustomName);
    }

    public static bool Import(string zipPath)
    {
        StatsStore.Reload();
        using var zip = ZipFile.OpenRead(zipPath);
        if (zip.GetEntry("settings.json") == null) return false;

        Directory.CreateDirectory(AppSettings.Folder);
        foreach (var name in AppDataFiles)
        {
            var entry = zip.GetEntry(name);
            if (entry == null) continue;
            entry.ExtractToFile(Path.Combine(AppSettings.Folder, name), true);
        }

        var custom = zip.GetEntry(CustomName);
        if (custom != null)
        {
            try { custom.ExtractToFile(DnsListService.CustomFilePath, true); }
            catch { }
        }
        return true;
    }
}
