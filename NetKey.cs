using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text.RegularExpressions;

namespace DNSphere;

public static class NetKey
{
    public static string Get(AdapterInfo a)
    {
        try
        {
            var ni = NetworkInterface.GetAllNetworkInterfaces().FirstOrDefault(n => n.Id == a.Id);
            if (ni == null) return null;
            if (ni.NetworkInterfaceType == NetworkInterfaceType.Wireless80211)
            {
                string ssid = Ssid(a.Id);
                if (!string.IsNullOrEmpty(ssid)) return "wifi:" + ssid;
            }
            var gw = ni.GetIPProperties().GatewayAddresses
                .FirstOrDefault(g => g.Address.AddressFamily == AddressFamily.InterNetwork && !g.Address.Equals(IPAddress.Any))?.Address;
            return gw == null ? null : "lan:" + gw;
        }
        catch { return null; }
    }

    public static string Pretty(string key)
    {
        if (string.IsNullOrEmpty(key)) return "";
        int i = key.IndexOf(':');
        return i < 0 ? key : key.Substring(i + 1);
    }

    private static string Ssid(string adapterId)
    {
        try
        {
            var psi = new ProcessStartInfo("netsh", "wlan show interfaces")
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true
            };
            using var p = Process.Start(psi);
            if (p == null) return null;
            string text = p.StandardOutput.ReadToEnd();
            p.WaitForExit(3000);

            string guid = adapterId.Trim('{', '}');
            var blocks = Regex.Split(text, @"\r?\n\s*\r?\n");
            string block = blocks.FirstOrDefault(b => b.IndexOf(guid, StringComparison.OrdinalIgnoreCase) >= 0);
            if (block == null)
            {
                var all = Regex.Matches(text, @"^\s*SSID\s*:\s*(.+?)\s*$", RegexOptions.Multiline);
                return all.Count == 1 ? all[0].Groups[1].Value : null;
            }
            var m = Regex.Match(block, @"^\s*SSID\s*:\s*(.+?)\s*$", RegexOptions.Multiline);
            return m.Success ? m.Groups[1].Value : null;
        }
        catch { return null; }
    }
}
