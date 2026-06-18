using Microsoft.Win32;

namespace KeepAwake;

internal interface IThemedControl
{
    void ApplyTheme(ThemePalette palette, Color containerColor);
}

internal static class ThemeService
{
    private const string PersonalizeKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
    private const string AppsUseLightThemeValue = "AppsUseLightTheme";

    public static ThemePalette Current { get; private set; } = ThemePalette.Light;

    public static void Apply(Control root, bool followSystemTheme)
    {
        var dark = ShouldUseDarkTheme(followSystemTheme, ReadAppsUseLightTheme());
        Current = dark ? ThemePalette.Dark : ThemePalette.Light;

        if (root is Form form)
        {
            form.BackColor = Current.Background;
            form.ForeColor = Current.TextPrimary;
        }

        ApplyToTree(root, Current, Current.Background);
        root.Invalidate(true);
    }

    public static void ApplyCurrent(Control root)
    {
        if (root is Form form)
        {
            form.BackColor = Current.Background;
            form.ForeColor = Current.TextPrimary;
        }

        ApplyToTree(root, Current, Current.Background);
        root.Invalidate(true);
    }

    internal static bool ShouldUseDarkTheme(bool followSystemTheme, object? appsUseLightTheme)
    {
        // The app's default look is the bright "day island"; following the system
        // switches to the dark "night island" only when Windows itself is dark.
        return followSystemTheme && appsUseLightTheme is int value && value == 0;
    }

    private static object? ReadAppsUseLightTheme()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(PersonalizeKeyPath);
            return key?.GetValue(AppsUseLightThemeValue);
        }
        catch
        {
            return null;
        }
    }

    private static void ApplyToTree(Control control, ThemePalette p, Color containerColor)
    {
        if (control.Tag is "accent")
        {
            control.BackColor = p.Accent;
            return;
        }

        switch (control)
        {
            case IThemedControl themed:
                themed.ApplyTheme(p, containerColor);
                break;
            case TextBoxBase:
                control.BackColor = p.SurfaceAlt;
                control.ForeColor = p.TextPrimary;
                break;
            case ComboBox combo:
                combo.FlatStyle = FlatStyle.Flat;
                combo.BackColor = p.SurfaceAlt;
                combo.ForeColor = p.TextPrimary;
                break;
            case NumericUpDown numeric:
                numeric.BorderStyle = BorderStyle.FixedSingle;
                numeric.BackColor = p.SurfaceAlt;
                numeric.ForeColor = p.TextPrimary;
                break;
            case ListBox list:
                list.BorderStyle = BorderStyle.FixedSingle;
                list.BackColor = p.SurfaceAlt;
                list.ForeColor = p.TextPrimary;
                break;
            case DateTimePicker dtp:
                dtp.CalendarMonthBackground = p.Surface;
                dtp.CalendarForeColor = p.TextPrimary;
                dtp.CalendarTitleBackColor = p.SurfaceAlt;
                dtp.CalendarTitleForeColor = p.TextPrimary;
                break;
            case Label label:
                label.BackColor = containerColor;
                label.ForeColor = label.Tag switch
                {
                    "primary" => p.TextPrimary,
                    "hint" => p.TextTertiary,
                    _ => p.TextSecondary,
                };
                break;
            case GroupBox:
                control.BackColor = containerColor;
                control.ForeColor = p.TextSecondary;
                break;
            case Button:
                control.BackColor = p.Surface;
                control.ForeColor = p.TextPrimary;
                break;
            default:
                control.BackColor = containerColor;
                control.ForeColor = p.TextPrimary;
                break;
        }

        var childColor = control is Card card ? card.FillColor : containerColor;
        foreach (Control child in control.Controls)
        {
            ApplyToTree(child, p, childColor);
        }
    }
}

internal sealed record ThemePalette(
    bool IsDark,
    Color Background,
    Color Surface,
    Color SurfaceAlt,
    Color Border,
    Color BorderStrong,
    Color TextPrimary,
    Color TextSecondary,
    Color TextTertiary,
    Color Accent,
    Color AccentText,
    Color AccentSoft,
    Color AccentBorder,
    Color StatusActive,
    Color StatusIdle,
    Color StatusWarn,
    Color Shadow3D,
    Color FocusYellow,
    Color SwitchOn)
{
    // Day island — warm, cozy Animal-Crossing daylight.
    public static readonly ThemePalette Light = new(
        IsDark: false,
        Background: Color.FromArgb(248, 248, 240),
        Surface: Color.FromArgb(247, 243, 223),
        SurfaceAlt: Color.FromArgb(255, 255, 255),
        Border: Color.FromArgb(231, 222, 203),
        BorderStrong: Color.FromArgb(196, 184, 158),
        TextPrimary: Color.FromArgb(121, 79, 39),
        TextSecondary: Color.FromArgb(114, 93, 66),
        TextTertiary: Color.FromArgb(159, 146, 125),
        Accent: Color.FromArgb(25, 200, 185),
        AccentText: Color.FromArgb(255, 255, 255),
        AccentSoft: Color.FromArgb(216, 243, 239),
        AccentBorder: Color.FromArgb(17, 168, 155),
        StatusActive: Color.FromArgb(111, 186, 44),
        StatusIdle: Color.FromArgb(196, 184, 158),
        StatusWarn: Color.FromArgb(245, 195, 28),
        Shadow3D: Color.FromArgb(189, 174, 160),
        FocusYellow: Color.FromArgb(255, 204, 0),
        SwitchOn: Color.FromArgb(134, 214, 122));

    // Night island — deep dusk blues with the same minty glow.
    public static readonly ThemePalette Dark = new(
        IsDark: true,
        Background: Color.FromArgb(30, 37, 48),
        Surface: Color.FromArgb(40, 48, 63),
        SurfaceAlt: Color.FromArgb(50, 59, 77),
        Border: Color.FromArgb(58, 68, 86),
        BorderStrong: Color.FromArgb(77, 88, 109),
        TextPrimary: Color.FromArgb(243, 236, 217),
        TextSecondary: Color.FromArgb(217, 207, 186),
        TextTertiary: Color.FromArgb(154, 160, 173),
        Accent: Color.FromArgb(42, 214, 197),
        AccentText: Color.FromArgb(12, 34, 38),
        AccentSoft: Color.FromArgb(29, 59, 62),
        AccentBorder: Color.FromArgb(26, 158, 147),
        StatusActive: Color.FromArgb(126, 217, 87),
        StatusIdle: Color.FromArgb(107, 118, 137),
        StatusWarn: Color.FromArgb(245, 195, 28),
        Shadow3D: Color.FromArgb(18, 22, 31),
        FocusYellow: Color.FromArgb(255, 214, 51),
        SwitchOn: Color.FromArgb(134, 214, 122));
}
