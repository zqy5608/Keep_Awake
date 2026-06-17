namespace KeepAwake;

internal sealed class AppSettings
{
    public bool PreventSystemSleep { get; set; } = true;

    public bool KeepDisplayOn { get; set; } = true;

    public bool CloseToTray { get; set; } = true;

    public bool LowBatteryProtectionEnabled { get; set; } = true;

    public int LowBatteryThresholdPercent { get; set; } = 20;

    public bool TriggersEnabled { get; set; }

    public List<TriggerRule> Triggers { get; set; } = [new()];

    public bool HotKeyEnabled { get; set; } = true;

    public bool LaunchAtLogin { get; set; }

    public bool NotificationsEnabled { get; set; } = true;

    public void Normalize()
    {
        LowBatteryThresholdPercent = Math.Clamp(LowBatteryThresholdPercent, 1, 100);
        if (Triggers.Count == 0)
        {
            Triggers.Add(new TriggerRule());
        }

        foreach (var trigger in Triggers)
        {
            trigger.Normalize();
        }
    }
}
