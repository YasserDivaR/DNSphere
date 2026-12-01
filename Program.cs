namespace DNSphere;

internal static class Program
{
    private const string MutexName = "DNSphere_SingleInstance_5E2B8C1A";
    private const string ShowEventName = "DNSphere_Show_5E2B8C1A";

    [STAThread]
    static void Main(string[] args)
    {
        using var mutex = new Mutex(true, MutexName, out bool isFirstInstance);
        if (!isFirstInstance)
        {
            SignalExisting();
            return;
        }

        AppSettings.Load();
        L.Load();
        ThemeManager.Load();
        ApplicationConfiguration.Initialize();

        bool startHidden = args.Any(a => a.Equals("--tray", StringComparison.OrdinalIgnoreCase));
        var form = new MainForm(startHidden);

        using var showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, ShowEventName);
        var watcher = new Thread(() =>
        {
            while (true)
            {
                try
                {
                    showEvent.WaitOne();
                    if (form.IsHandleCreated) form.BeginInvoke(new Action(form.ShowFromTray));
                }
                catch { return; }
            }
        })
        { IsBackground = true };
        watcher.Start();

        Application.Run(form);
        GC.KeepAlive(mutex);
    }

    private static void SignalExisting()
    {
        try
        {
            using var ev = EventWaitHandle.OpenExisting(ShowEventName);
            ev.Set();
        }
        catch { }
    }
}
