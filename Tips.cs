namespace DNSphere;

public static class Tips
{
    private static ToolTip _tip;

    private static ToolTip Tip
    {
        get
        {
            if (_tip == null)
            {
                _tip = new ToolTip();
                UiFont.StyleTip(_tip);
            }
            return _tip;
        }
    }

    public static void Set(Control c, string key)
    {
        if (c == null) return;
        try { Tip.SetToolTip(c, L.T(key)); } catch { }
    }
}
