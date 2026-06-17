using Microsoft.Win32;

namespace KeepAwake;

internal static class ThemeService
{
    private const string PersonalizeKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
    private const string AppsUseLightThemeValue = "AppsUseLightTheme";

    public static void Apply(Control root, bool followSystemTheme)
    {
        var dark = ShouldUseDarkTheme(followSystemTheme, ReadAppsUseLightTheme());
        var palette = dark ? ThemePalette.Dark : ThemePalette.Light;
        Apply(root, palette);
    }

    internal static bool ShouldUseDarkTheme(bool followSystemTheme, object? appsUseLightTheme)
    {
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

    private static void Apply(Control control, ThemePalette palette)
    {
        control.BackColor = palette.BackColor;
        control.ForeColor = palette.ForeColor;

        if (control is TextBoxBase or ComboBox or NumericUpDown or ListBox or DateTimePicker)
        {
            control.BackColor = palette.InputBackColor;
            control.ForeColor = palette.ForeColor;
        }
        else if (control is Button button)
        {
            button.UseVisualStyleBackColor = !palette.IsDark;
            button.BackColor = palette.ButtonBackColor;
            button.ForeColor = palette.ForeColor;
        }

        foreach (Control child in control.Controls)
        {
            Apply(child, palette);
        }
    }
}

internal sealed record ThemePalette(
    bool IsDark,
    Color BackColor,
    Color InputBackColor,
    Color ButtonBackColor,
    Color ForeColor)
{
    public static readonly ThemePalette Light = new(
        false,
        SystemColors.Control,
        SystemColors.Window,
        SystemColors.Control,
        SystemColors.ControlText);

    public static readonly ThemePalette Dark = new(
        true,
        Color.FromArgb(32, 32, 36),
        Color.FromArgb(45, 45, 50),
        Color.FromArgb(55, 55, 60),
        Color.FromArgb(245, 245, 245));
}
