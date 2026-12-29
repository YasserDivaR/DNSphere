using System.Reflection;

namespace DNSphere;

public enum ThemeRole { Primary, Adapters, Dns, Actions, Bar, Danger, Secondary }

public class AppTheme
{
    public string Key { get; init; }
    public string Name { get; init; }
    public bool Dark { get; init; }
    public Color Swatch { get; init; }
    public Color Primary { get; init; }
    public Color PrimaryDark { get; init; }
    public Color PrimaryLight { get; init; }
    public Color A1 { get; init; }
    public Color A2 { get; init; }
    public Color A3 { get; init; }
    public Color BodyTop { get; init; }
    public Color BodyBottom { get; init; }
    public Color DarkTint { get; init; }

    private bool Tinted => Dark && DarkTint != Color.Empty && !DarkTint.IsEmpty;
    private Color T(float t) => Mix(DarkTint, Color.White, t);

    public Color BoxBase => Tinted ? T(0.05F) : Dark ? Color.FromArgb(22, 30, 46) : Color.White;
    public Color Surface => Tinted ? T(0.11F) : Dark ? Color.FromArgb(34, 46, 66) : Color.White;
    public Color SurfaceHover => Tinted ? T(0.16F) : Dark ? Color.FromArgb(42, 56, 80) : Color.FromArgb(244, 247, 253);
    public Color CardBorder => Tinted ? T(0.24F) : Dark ? Color.FromArgb(62, 76, 100) : Color.FromArgb(209, 216, 230);
    public Color Text => Dark ? Color.FromArgb(226, 232, 240) : Color.FromArgb(30, 41, 59);
    public Color TextSub => Dark ? Color.FromArgb(160, 174, 192) : Color.FromArgb(71, 85, 105);
    public Color TextMuted => Dark ? Color.FromArgb(130, 144, 164) : Color.FromArgb(100, 116, 139);
    public Color DisabledFill => Tinted ? T(0.08F) : Dark ? Color.FromArgb(40, 50, 68) : Color.FromArgb(232, 236, 244);
    public Color DisabledText => Dark ? Color.FromArgb(96, 108, 128) : Color.FromArgb(148, 160, 180);
    public Color BarColor => BodyBottom;
    public Color OkText => LabelColor(ThemeRole.Adapters);
    public Color ErrText => Dark ? Color.FromArgb(248, 113, 113) : Color.FromArgb(185, 28, 28);
    public Color OkFill => Mix(Surface, A1, Dark ? 0.14F : 0.08F);
    public Color OkBorder => Mix(Surface, A1, Dark ? 0.45F : 0.32F);
    public Color ErrFill => Dark ? Color.FromArgb(60, 26, 30) : Color.FromArgb(254, 240, 240);
    public Color ErrBorder => Dark ? Color.FromArgb(130, 50, 56) : Color.FromArgb(246, 190, 190);
    public Color NeutralFill => Mix(Surface, A1, Dark ? 0.06F : 0.03F);
    public Color NeutralBorder => Mix(Surface, A1, Dark ? 0.35F : 0.25F);
    public Color DotOn => Dark ? Mix(A1, Color.White, 0.35F) : A1;
    public Color DotWarn => Color.FromArgb(245, 158, 11);
    public Color DotOff => Color.FromArgb(148, 163, 184);
    public Color PingGood => Dark ? Color.FromArgb(74, 222, 128) : Color.FromArgb(22, 163, 74);
    public Color PingMid => Dark ? Color.FromArgb(251, 191, 36) : Color.FromArgb(217, 119, 6);
    public Color PingBad => Dark ? Color.FromArgb(248, 113, 113) : Color.FromArgb(220, 38, 38);

    public static Color Mix(Color a, Color b, float t) => Color.FromArgb(
        (int)(a.R + (b.R - a.R) * t),
        (int)(a.G + (b.G - a.G) * t),
        (int)(a.B + (b.B - a.B) * t));

    public Color Accent(ThemeRole role) => role switch
    {
        ThemeRole.Adapters => A1,
        ThemeRole.Dns => A2,
        ThemeRole.Actions => A1,
        ThemeRole.Secondary => A3,
        ThemeRole.Danger => Color.FromArgb(220, 38, 38),
        ThemeRole.Bar => Primary,
        _ => Primary
    };

    public Color LabelColor(ThemeRole role)
    {
        var a = Accent(role);
        return Dark ? Mix(a, Color.White, 0.40F) : Mix(a, Color.Black, 0.12F);
    }

    public Color Fill(ThemeRole role)
    {
        if (role == ThemeRole.Bar) return BarColor;
        return Mix(BoxBase, Accent(role), Dark ? 0.14F : 0.08F);
    }

    public Color Border(ThemeRole role) => Mix(BoxBase, Accent(role), Dark ? 0.45F : 0.30F);

    public Color CardHover(ThemeRole role) => Mix(Surface, Accent(role), Dark ? 0.12F : 0.07F);
    public Color CardSelected(ThemeRole role) => Mix(Surface, Accent(role), Dark ? 0.26F : 0.20F);
    public Color CardEdge(ThemeRole role) => Mix(Surface, Accent(role), Dark ? 0.50F : 0.32F);
    public Color CardTextMain(ThemeRole role) => Dark ? Mix(Accent(role), Color.White, 0.72F) : Mix(Accent(role), Color.Black, 0.55F);
    public Color CardTextSub(ThemeRole role) => Dark ? Mix(Accent(role), Color.White, 0.52F) : Mix(Accent(role), Color.Black, 0.32F);

    public Color BodyAt(float t) => Mix(BodyTop, BodyBottom, Math.Max(0F, Math.Min(1F, t)));
}

public static class ThemeManager
{
    public static readonly IReadOnlyList<AppTheme> All = new List<AppTheme>
    {
        new AppTheme
        {
            Key = "blue", Name = "آبی", Dark = false, Swatch = Color.FromArgb(37, 99, 235),
            Primary = Color.FromArgb(63, 81, 181), PrimaryDark = Color.FromArgb(48, 63, 159), PrimaryLight = Color.FromArgb(121, 134, 203),
            A1 = Color.FromArgb(37, 99, 235), A2 = Color.FromArgb(2, 132, 199), A3 = Color.FromArgb(79, 70, 229),
            BodyTop = Color.FromArgb(244, 247, 254), BodyBottom = Color.FromArgb(224, 233, 250)
        },
        new AppTheme
        {
            Key = "indigo", Name = "نیلی", Dark = false, Swatch = Color.FromArgb(79, 70, 229),
            Primary = Color.FromArgb(67, 56, 202), PrimaryDark = Color.FromArgb(49, 46, 129), PrimaryLight = Color.FromArgb(165, 180, 252),
            A1 = Color.FromArgb(79, 70, 229), A2 = Color.FromArgb(99, 102, 241), A3 = Color.FromArgb(124, 58, 237),
            BodyTop = Color.FromArgb(245, 245, 255), BodyBottom = Color.FromArgb(229, 229, 252)
        },
        new AppTheme
        {
            Key = "green", Name = "سبز", Dark = false, Swatch = Color.FromArgb(22, 163, 74),
            Primary = Color.FromArgb(21, 128, 61), PrimaryDark = Color.FromArgb(20, 83, 45), PrimaryLight = Color.FromArgb(74, 222, 128),
            A1 = Color.FromArgb(22, 163, 74), A2 = Color.FromArgb(5, 150, 105), A3 = Color.FromArgb(101, 163, 13),
            BodyTop = Color.FromArgb(244, 252, 247), BodyBottom = Color.FromArgb(220, 240, 228)
        },
        new AppTheme
        {
            Key = "lime", Name = "لیمویی", Dark = false, Swatch = Color.FromArgb(132, 204, 22),
            Primary = Color.FromArgb(77, 124, 15), PrimaryDark = Color.FromArgb(54, 83, 20), PrimaryLight = Color.FromArgb(190, 242, 100),
            A1 = Color.FromArgb(101, 163, 13), A2 = Color.FromArgb(77, 124, 15), A3 = Color.FromArgb(132, 204, 22),
            BodyTop = Color.FromArgb(247, 254, 231), BodyBottom = Color.FromArgb(236, 252, 203)
        },
        new AppTheme
        {
            Key = "teal", Name = "فیروزه‌ای", Dark = false, Swatch = Color.FromArgb(13, 148, 136),
            Primary = Color.FromArgb(15, 118, 110), PrimaryDark = Color.FromArgb(19, 78, 74), PrimaryLight = Color.FromArgb(94, 234, 212),
            A1 = Color.FromArgb(13, 148, 136), A2 = Color.FromArgb(8, 145, 178), A3 = Color.FromArgb(20, 184, 166),
            BodyTop = Color.FromArgb(241, 253, 250), BodyBottom = Color.FromArgb(214, 243, 238)
        },
        new AppTheme
        {
            Key = "black", Name = "مشکی", Dark = true, Swatch = Color.FromArgb(24, 31, 46),
            Primary = Color.FromArgb(55, 65, 90), PrimaryDark = Color.FromArgb(17, 24, 39), PrimaryLight = Color.FromArgb(99, 102, 241),
            A1 = Color.FromArgb(59, 130, 246), A2 = Color.FromArgb(99, 102, 241), A3 = Color.FromArgb(139, 92, 246),
            BodyTop = Color.FromArgb(17, 24, 39), BodyBottom = Color.FromArgb(10, 14, 24)
        },
        new AppTheme
        {
            Key = "darkblue", Name = "آبی تیره", Dark = true, Swatch = Color.FromArgb(30, 58, 138),
            Primary = Color.FromArgb(30, 58, 138), PrimaryDark = Color.FromArgb(15, 23, 60), PrimaryLight = Color.FromArgb(96, 165, 250),
            A1 = Color.FromArgb(96, 165, 250), A2 = Color.FromArgb(59, 130, 246), A3 = Color.FromArgb(129, 140, 248),
            BodyTop = Color.FromArgb(13, 20, 44), BodyBottom = Color.FromArgb(8, 13, 30), DarkTint = Color.FromArgb(15, 23, 52)
        },
        new AppTheme
        {
            Key = "navy", Name = "سرمه‌ای", Dark = true, Swatch = Color.FromArgb(22, 38, 77),
            Primary = Color.FromArgb(30, 48, 102), PrimaryDark = Color.FromArgb(10, 18, 44), PrimaryLight = Color.FromArgb(125, 211, 252),
            A1 = Color.FromArgb(56, 189, 248), A2 = Color.FromArgb(34, 211, 238), A3 = Color.FromArgb(129, 140, 248),
            BodyTop = Color.FromArgb(9, 16, 36), BodyBottom = Color.FromArgb(4, 8, 22), DarkTint = Color.FromArgb(11, 20, 42)
        },
        new AppTheme
        {
            Key = "darkgreen", Name = "سبز تیره", Dark = true, Swatch = Color.FromArgb(21, 94, 56),
            Primary = Color.FromArgb(21, 94, 56), PrimaryDark = Color.FromArgb(5, 46, 22), PrimaryLight = Color.FromArgb(74, 222, 128),
            A1 = Color.FromArgb(74, 222, 128), A2 = Color.FromArgb(34, 197, 94), A3 = Color.FromArgb(52, 211, 153),
            BodyTop = Color.FromArgb(10, 26, 18), BodyBottom = Color.FromArgb(6, 16, 11), DarkTint = Color.FromArgb(10, 28, 20)
        },
        new AppTheme
        {
            Key = "darkpink", Name = "صورتی تیره", Dark = true, Swatch = Color.FromArgb(157, 23, 77),
            Primary = Color.FromArgb(157, 23, 77), PrimaryDark = Color.FromArgb(80, 7, 36), PrimaryLight = Color.FromArgb(244, 114, 182),
            A1 = Color.FromArgb(244, 114, 182), A2 = Color.FromArgb(236, 72, 153), A3 = Color.FromArgb(251, 146, 200),
            BodyTop = Color.FromArgb(34, 12, 24), BodyBottom = Color.FromArgb(22, 7, 15), DarkTint = Color.FromArgb(36, 14, 26)
        },
        new AppTheme
        {
            Key = "crimson", Name = "زرشکی", Dark = true, Swatch = Color.FromArgb(153, 27, 27),
            Primary = Color.FromArgb(153, 27, 27), PrimaryDark = Color.FromArgb(69, 10, 10), PrimaryLight = Color.FromArgb(252, 165, 165),
            A1 = Color.FromArgb(248, 113, 113), A2 = Color.FromArgb(239, 68, 68), A3 = Color.FromArgb(251, 146, 100),
            BodyTop = Color.FromArgb(32, 11, 11), BodyBottom = Color.FromArgb(20, 6, 6), DarkTint = Color.FromArgb(36, 13, 13)
        },
        new AppTheme
        {
            Key = "darkyellow", Name = "زرد تیره", Dark = true, Swatch = Color.FromArgb(133, 77, 14),
            Primary = Color.FromArgb(133, 77, 14), PrimaryDark = Color.FromArgb(66, 32, 6), PrimaryLight = Color.FromArgb(250, 204, 21),
            A1 = Color.FromArgb(250, 204, 21), A2 = Color.FromArgb(234, 179, 8), A3 = Color.FromArgb(253, 224, 71),
            BodyTop = Color.FromArgb(30, 22, 6), BodyBottom = Color.FromArgb(20, 14, 3), DarkTint = Color.FromArgb(34, 26, 8)
        },
        new AppTheme
        {
            Key = "purple", Name = "ارغوانی", Dark = false, Swatch = Color.FromArgb(147, 51, 234),
            Primary = Color.FromArgb(109, 40, 217), PrimaryDark = Color.FromArgb(76, 29, 149), PrimaryLight = Color.FromArgb(167, 139, 250),
            A1 = Color.FromArgb(147, 51, 234), A2 = Color.FromArgb(126, 34, 206), A3 = Color.FromArgb(168, 85, 247),
            BodyTop = Color.FromArgb(250, 245, 255), BodyBottom = Color.FromArgb(235, 226, 252)
        },
        new AppTheme
        {
            Key = "orange", Name = "نارنجی", Dark = false, Swatch = Color.FromArgb(234, 88, 12),
            Primary = Color.FromArgb(194, 65, 12), PrimaryDark = Color.FromArgb(124, 45, 18), PrimaryLight = Color.FromArgb(251, 146, 60),
            A1 = Color.FromArgb(234, 88, 12), A2 = Color.FromArgb(217, 119, 6), A3 = Color.FromArgb(146, 64, 14),
            BodyTop = Color.FromArgb(255, 248, 240), BodyBottom = Color.FromArgb(253, 232, 212)
        },
        new AppTheme
        {
            Key = "yellow", Name = "زرد", Dark = false, Swatch = Color.FromArgb(250, 204, 21),
            Primary = Color.FromArgb(161, 98, 7), PrimaryDark = Color.FromArgb(113, 63, 18), PrimaryLight = Color.FromArgb(250, 204, 21),
            A1 = Color.FromArgb(202, 138, 4), A2 = Color.FromArgb(161, 98, 7), A3 = Color.FromArgb(234, 179, 8),
            BodyTop = Color.FromArgb(255, 253, 235), BodyBottom = Color.FromArgb(254, 243, 199)
        },
        new AppTheme
        {
            Key = "pink", Name = "صورتی", Dark = false, Swatch = Color.FromArgb(236, 72, 153),
            Primary = Color.FromArgb(190, 24, 93), PrimaryDark = Color.FromArgb(131, 24, 67), PrimaryLight = Color.FromArgb(249, 168, 212),
            A1 = Color.FromArgb(236, 72, 153), A2 = Color.FromArgb(219, 39, 119), A3 = Color.FromArgb(244, 114, 182),
            BodyTop = Color.FromArgb(255, 245, 250), BodyBottom = Color.FromArgb(252, 231, 243)
        },
        new AppTheme
        {
            Key = "white", Name = "سفید", Dark = false, Swatch = Color.White,
            Primary = Color.FromArgb(51, 65, 85), PrimaryDark = Color.FromArgb(30, 41, 59), PrimaryLight = Color.FromArgb(148, 163, 184),
            A1 = Color.FromArgb(51, 65, 85), A2 = Color.FromArgb(100, 116, 139), A3 = Color.FromArgb(71, 85, 105),
            BodyTop = Color.FromArgb(255, 255, 255), BodyBottom = Color.FromArgb(241, 245, 249)
        }
    };

    public static AppTheme Current { get; private set; } = All[0];

    public static event Action Changed;

    public static void Load()
    {
        var t = All.FirstOrDefault(x => x.Key == AppSettings.Theme);
        if (t != null) Current = t;
        ApplyMaterial();
    }

    public static void Set(AppTheme theme)
    {
        if (theme == null || theme == Current) return;
        Current = theme;
        AppSettings.Theme = theme.Key;
        ApplyMaterial();
        Changed?.Invoke();
    }

    public static void ApplyMaterial()
    {
        try
        {
            var inst = ReaLTaiizor.Manager.MaterialSkinManager.Instance;
            var mgrType = inst.GetType();
            var prop = mgrType.GetProperty("ColorScheme", BindingFlags.Public | BindingFlags.Instance);
            if (prop == null) return;
            var schemeType = prop.PropertyType;

            var t = Current;
            var palette = new[] { t.Primary, t.PrimaryDark, t.PrimaryLight, t.A1 };
            object scheme = null;

            foreach (var ctor in schemeType.GetConstructors().OrderByDescending(c => c.GetParameters().Count(p => p.ParameterType == typeof(Color))))
            {
                var ps = ctor.GetParameters();
                if (ps.Count(p => p.ParameterType == typeof(Color)) < 4) continue;
                var args = new object[ps.Length];
                int ci = 0;
                bool ok = true;
                for (int i = 0; i < ps.Length; i++)
                {
                    var pt = ps[i].ParameterType;
                    if (pt == typeof(Color)) args[i] = ci < palette.Length ? palette[ci++] : Color.White;
                    else if (pt.IsEnum)
                    {
                        var names = Enum.GetNames(pt);
                        var pick = names.FirstOrDefault(n => n.Equals("WHITE", StringComparison.OrdinalIgnoreCase)) ?? names[0];
                        args[i] = Enum.Parse(pt, pick);
                    }
                    else if (pt == typeof(int)) args[i] = 0;
                    else { ok = false; break; }
                }
                if (!ok) continue;
                try { scheme = ctor.Invoke(args); break; } catch { }
            }

            if (scheme != null) prop.SetValue(inst, scheme);
        }
        catch { }

        foreach (Form f in Application.OpenForms)
        {
            f.Invalidate(true);
            f.Update();
        }
    }
}
