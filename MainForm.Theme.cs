namespace KeepAwake;

internal sealed partial class MainForm
{
    private void ApplyTheme()
    {
        ThemeService.Apply(this, _followSystemThemeCheckBox.Checked);
    }
}
