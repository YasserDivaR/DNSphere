using System.Net.Http;
using System.Text.Json;

namespace DNSphere;

public class UpdateResult
{
    public bool Success { get; init; }
    public bool IsNewer { get; init; }
    public string Tag { get; init; }
    public string Url { get; init; }
    public string Error { get; init; }
}

public static class UpdateService
{
    public const string Repo = "YasserDivaR/DNSphere";
    public const string CurrentVersion = "2026.11.0";

    public static string ReleasesPage => "https://github.com/" + Repo + "/releases/latest";

    public static async Task<UpdateResult> CheckAsync()
    {
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(12) };
            http.DefaultRequestHeaders.UserAgent.ParseAdd("DNSphere/" + CurrentVersion);
            http.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");

            string json = await http.GetStringAsync("https://api.github.com/repos/" + Repo + "/releases/latest");
            using var doc = JsonDocument.Parse(json);
            string tag = doc.RootElement.GetProperty("tag_name").GetString() ?? "";
            string url = doc.RootElement.TryGetProperty("html_url", out var u) ? u.GetString() : ReleasesPage;

            return new UpdateResult
            {
                Success = true,
                IsNewer = IsNewer(tag, CurrentVersion),
                Tag = tag,
                Url = url ?? ReleasesPage
            };
        }
        catch (Exception ex)
        {
            return new UpdateResult { Success = false, Error = ex.Message };
        }
    }

    public static bool IsNewer(string tag, string current)
    {
        if (!TryParse(tag, out var a) || !TryParse(current, out var b)) return false;
        return a > b;
    }

    private static bool TryParse(string s, out Version v)
    {
        v = null;
        s = (s ?? "").Trim().TrimStart('v', 'V');
        int dash = s.IndexOfAny(new[] { '-', '+' });
        if (dash >= 0) s = s.Substring(0, dash);
        var parts = s.Split('.');
        if (parts.Length < 2) return false;
        var nums = new List<int>();
        foreach (var p in parts.Take(4))
        {
            if (!int.TryParse(p, out int n)) return false;
            nums.Add(n);
        }
        while (nums.Count < 3) nums.Add(0);
        v = nums.Count == 3 ? new Version(nums[0], nums[1], nums[2]) : new Version(nums[0], nums[1], nums[2], nums[3]);
        return true;
    }
}
