using System.Media;
using System.Runtime.InteropServices;

namespace DNSphere;

public static class SoundHelper
{
    public static readonly string[] Keys = { "Chime", "Bell", "Drop", "Radar", "Rise", "Wood", "Crystal", "Pulse" };

    [DllImport("winmm.dll", EntryPoint = "PlaySoundW")]
    private static extern bool PlaySoundMem(IntPtr data, IntPtr hmod, uint flags);

    private const uint SndAsync = 0x0001;
    private const uint SndNoDefault = 0x0002;
    private const uint SndMemory = 0x0004;

    private static GCHandle _pin;
    private static bool _pinned;

    private static byte[] Load(string key)
    {
        var asm = typeof(SoundHelper).Assembly;
        string want = key + ".wav";
        foreach (var name in asm.GetManifestResourceNames())
        {
            if (!name.EndsWith(want, StringComparison.OrdinalIgnoreCase)) continue;
            using var s = asm.GetManifestResourceStream(name);
            if (s == null) continue;
            using var ms = new MemoryStream();
            s.CopyTo(ms);
            return ms.ToArray();
        }
        foreach (var dir in new[] { "Sounds", "Sound" })
        {
            string file = Path.Combine(AppContext.BaseDirectory, dir, want);
            if (File.Exists(file)) return File.ReadAllBytes(file);
        }
        return null;
    }

    public static void PlayApply()
    {
        if (AppSettings.AlertSound) PlayFile("ApplyDNS", false);
    }

    public static void PlayFlush()
    {
        if (AppSettings.AlertSound) PlayFile("FlushDNS", false);
    }

    public static void Play(string key)
    {
        if (Array.IndexOf(Keys, key) < 0) key = Keys[0];
        PlayFile(key, true);
    }

    private static void PlayFile(string key, bool fallback)
    {
        bool ok = false;
        try
        {
            var data = Load(key);
            if (data != null && data.Length > 64)
            {
                if (_pinned) _pin.Free();
                _pin = GCHandle.Alloc(data, GCHandleType.Pinned);
                _pinned = true;
                ok = PlaySoundMem(_pin.AddrOfPinnedObject(), IntPtr.Zero, SndMemory | SndAsync | SndNoDefault);
            }
        }
        catch { }
        if (ok || !fallback) return;
        try { SystemSounds.Exclamation.Play(); } catch { }
    }
}
