namespace KeepAwake;

internal sealed class AppSettings
{
    public bool PreventSystemSleep { get; set; } = true;

    public bool KeepDisplayOn { get; set; } = true;

    public bool CloseToTray { get; set; } = true;

    public bool LowBatteryProtectionEnabled { get; set; } = true;

    public int LowBatteryThresholdPercent { get; set; } = 20;

    public void Normalize()
    {
        LowBatteryThresholdPercent = Math.Clamp(LowBatteryThresholdPercent, 1, 100);
    }
}
