using System.Diagnostics;

namespace DNSphere;

public static class StartupManager
{
    private const string TaskName = "DNSphere";

    private static int Run(string args)
    {
        try
        {
            var psi = new ProcessStartInfo("schtasks", args)
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            using var p = Process.Start(psi);
            if (p == null) return -1;
            p.StandardOutput.ReadToEnd();
            p.StandardError.ReadToEnd();
            p.WaitForExit(10000);
            return p.ExitCode;
        }
        catch { return -1; }
    }

    public static bool IsEnabled() => Run($"/Query /TN \"{TaskName}\"") == 0;

    public static bool Enable()
    {
        string exe = Application.ExecutablePath;
        return Run($"/Create /TN \"{TaskName}\" /TR \"\\\"{exe}\\\" --tray\" /SC ONLOGON /RL HIGHEST /F") == 0;
    }

    public static bool Disable() => Run($"/Delete /TN \"{TaskName}\" /F") == 0 || !IsEnabled();
}
