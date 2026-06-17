namespace KeepAwake;

internal sealed class AppSettings
{
    public bool PreventSystemSleep { get; set; } = true;

    public bool KeepDisplayOn { get; set; } = true;

    public bool CloseToTray { get; set; } = true;

    public bool StartMinimizedToTray { get; set; }

    public bool RestoreLastSessionOnStartup { get; set; }

    public bool StartTriggersOnStartup { get; set; } = true;

    public bool Use24HourTime { get; set; } = true;

    public bool FollowSystemTheme { get; set; } = true;

    public string LanguageCode { get; set; } = LanguageService.Chinese;

    public int DefaultDurationMinutes { get; set; } = 30;

    public bool LowBatteryProtectionEnabled { get; set; } = true;

    public int LowBatteryThresholdPercent { get; set; } = 20;

    public bool TriggersEnabled { get; set; }

    public List<TriggerRule> Triggers { get; set; } = [new()];

    public bool HotKeyEnabled { get; set; } = true;

    public bool LaunchAtLogin { get; set; }

    public bool NotificationsEnabled { get; set; } = true;

    public string? CustomTrayIconPath { get; set; }

    public string? CustomNotificationSoundPath { get; set; }

    public bool AllowScreenSaver { get; set; } = true;

    public bool StopWhenOnBattery { get; set; }

    public bool IdleLockEnabled { get; set; }

    public int IdleLockMinutes { get; set; } = 30;

    public bool MouseJiggleEnabled { get; set; }

    public int MouseJiggleSeconds { get; set; } = 60;

    public bool DriveAliveEnabled { get; set; }

    public string? DriveAliveRoot { get; set; }

    public int DriveAliveIntervalSeconds { get; set; } = 60;

    public bool DirectoryActivityEnabled { get; set; }

    public string? DirectoryActivityPath { get; set; }

    public int DirectoryActivityQuietSeconds { get; set; } = 60;

    public SavedSessionSettings? LastSession { get; set; }

    public void Normalize()
    {
        LowBatteryThresholdPercent = Math.Clamp(LowBatteryThresholdPercent, 1, 100);
        DefaultDurationMinutes = Math.Clamp(DefaultDurationMinutes, 1, 7 * 24 * 60);
        IdleLockMinutes = Math.Clamp(IdleLockMinutes, 1, 240);
        MouseJiggleSeconds = Math.Clamp(MouseJiggleSeconds, 15, 3600);
        DriveAliveIntervalSeconds = Math.Clamp(DriveAliveIntervalSeconds, 15, 3600);
        DirectoryActivityQuietSeconds = Math.Clamp(DirectoryActivityQuietSeconds, 5, 3600);
        LanguageCode = LanguageService.Normalize(LanguageCode);
        CustomTrayIconPath = NormalizePath(CustomTrayIconPath);
        CustomNotificationSoundPath = NormalizePath(CustomNotificationSoundPath);
        if (Triggers.Count == 0)
        {
            Triggers.Add(new TriggerRule());
        }

        foreach (var trigger in Triggers)
        {
            trigger.Normalize();
        }
    }

    private static string? NormalizePath(string? path)
    {
        return string.IsNullOrWhiteSpace(path) ? null : path.Trim();
    }
}
