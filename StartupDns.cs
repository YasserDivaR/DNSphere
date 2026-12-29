using Microsoft.Win32;

namespace DNSphere;

public static class StartupDns
{
    public static bool IsAutomatic(string adapterId)
    {
        try
        {
            using var k = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\Tcpip\Parameters\Interfaces\" + adapterId);
            if (k == null) return false;
            string ns = (k.GetValue("NameServer") as string) ?? "";
            return ns.Trim().Length == 0;
        }
        catch { return false; }
    }
}
