using KeepAwake;

using static TestAssert;

internal static class SettingsTests
{
    public static void CorruptSettingsFallBackToDefaults()
    {
        var path = Path.Combine(
            Path.GetTempPath(),
            "KeepAwake.Tests",
            Guid.NewGuid().ToString("N"),
            "settings.json");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, "{ bad json");

        var settings = new AppSettingsStore(path).Load();

        True(settings.PreventSystemSleep, "prevent sleep default should be true");
        True(settings.KeepDisplayOn, "display default should be true");
        True(settings.CloseToTray, "close to tray default should be true");
        True(settings.LowBatteryProtectionEnabled, "low battery default should be true");
        True(settings.LowBatteryThresholdPercent == 20, "low battery threshold default should be 20");
        True(settings.HotKeyEnabled, "hotkey default should be true");
        True(settings.NotificationsEnabled, "notifications default should be true");
        True(settings.DriveAliveIntervalSeconds == 60, "drive alive interval default should be 60");
        True(settings.DirectoryActivityQuietSeconds == 60, "directory quiet default should be 60");
        True(settings.AllowScreenSaver, "screen saver default should be allowed");
        True(!settings.StopWhenOnBattery, "stop on battery default should be false");
        True(!settings.IdleLockEnabled, "idle lock default should be false");
        True(settings.IdleLockMinutes == 30, "idle lock minutes default should be 30");
        True(!settings.MouseJiggleEnabled, "mouse jiggle default should be false");
        True(settings.MouseJiggleSeconds == 60, "mouse jiggle seconds default should be 60");
        True(!settings.StartMinimizedToTray, "start to tray default should be false");
        True(!settings.RestoreLastSessionOnStartup, "restore session default should be false");
        True(settings.StartTriggersOnStartup, "start triggers on startup default should be true");
        True(settings.Use24HourTime, "24-hour time default should be true");
        True(settings.FollowSystemTheme, "follow system theme default should be true");
        True(settings.LanguageCode == LanguageService.Chinese, "language default should be Chinese");
        True(settings.DefaultDurationMinutes == 30, "default duration should be 30 minutes");
        True(settings.CustomTrayIconPath is null, "custom tray icon default should be null");
        True(settings.CustomNotificationSoundPath is null, "custom notification sound default should be null");
    }

    public static void ThemeServiceFollowsDarkRegistryValue()
    {
        True(ThemeService.ShouldUseDarkTheme(true, 0), "registry value 0 should mean night theme when following system");
        True(!ThemeService.ShouldUseDarkTheme(true, 1), "registry value 1 should mean day theme when following system");
        True(!ThemeService.ShouldUseDarkTheme(false, 0), "disabled follow setting should keep the day theme");
    }

    public static void LanguageServiceNormalizesCodes()
    {
        True(LanguageService.Normalize("en-US") == LanguageService.English, "en-US should be accepted");
        True(LanguageService.Normalize("missing") == LanguageService.Chinese, "unknown language should fall back to Chinese");
    }

    public static void AppDataPathHonorsOverride()
    {
        var previous = Environment.GetEnvironmentVariable(AppDataPath.OverrideEnvironmentVariable);
        var root = Path.Combine(Path.GetTempPath(), "KeepAwake.Tests", Guid.NewGuid().ToString("N"));
        try
        {
            Environment.SetEnvironmentVariable(AppDataPath.OverrideEnvironmentVariable, root);
            True(AppDataPath.GetAppDirectory() == Path.Combine(root, "KeepAwake"), "app data override should be used");
        }
        finally
        {
            Environment.SetEnvironmentVariable(AppDataPath.OverrideEnvironmentVariable, previous);
        }
    }

    public static void ToastScriptEscapesXmlText()
    {
        var script = WindowsToastService.BuildScript("A&B", "C<D");

        True(script.Contains("ToastNotificationManager", StringComparison.Ordinal), "toast script should use Windows toast APIs");
        True(script.Contains("A&amp;B", StringComparison.Ordinal), "toast title should be XML escaped");
        True(script.Contains("C&lt;D", StringComparison.Ordinal), "toast message should be XML escaped");
    }

    public static void DirectoryActivityDetectsRecentFile()
    {
        var directory = Path.Combine(Path.GetTempPath(), "KeepAwake.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        File.WriteAllText(Path.Combine(directory, "download.tmp"), "active");

        var monitor = new DirectoryActivityMonitor();

        True(monitor.IsActive(true, directory, 60, DateTimeOffset.Now), "recent file should be active");
    }

    public static void BehaviorSettingsNormalizeRanges()
    {
        var settings = new AppSettings
        {
            LowBatteryThresholdPercent = 200,
            DefaultDurationMinutes = 0,
            IdleLockMinutes = 0,
            MouseJiggleSeconds = 2,
            DriveAliveIntervalSeconds = 2,
            DirectoryActivityQuietSeconds = 2
        };

        settings.Normalize();

        True(settings.LowBatteryThresholdPercent == 100, "low battery threshold should clamp high");
        True(settings.DefaultDurationMinutes == 1, "default duration should clamp low");
        True(settings.IdleLockMinutes == 1, "idle lock minutes should clamp low");
        True(settings.MouseJiggleSeconds == 15, "mouse jiggle seconds should clamp low");
        True(settings.DriveAliveIntervalSeconds == 15, "drive alive seconds should clamp low");
        True(settings.DirectoryActivityQuietSeconds == 5, "directory activity seconds should clamp low");
    }

    public static void SettingsExportImportRoundTrips()
    {
        var directory = Path.Combine(Path.GetTempPath(), "KeepAwake.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        var store = new AppSettingsStore(Path.Combine(directory, "settings.json"));
        var exported = Path.Combine(directory, "export.json");
        var settings = new AppSettings
        {
            KeepDisplayOn = false,
            IdleLockEnabled = true,
            CustomTrayIconPath = " C:\\Icons\\keep-awake.ico ",
            CustomNotificationSoundPath = " C:\\Sounds\\notify.wav "
        };

        store.ExportTo(exported, settings);
        var imported = store.ImportFrom(exported);

        True(!imported.KeepDisplayOn, "import should preserve display setting");
        True(imported.IdleLockEnabled, "import should preserve behavior setting");
        True(imported.CustomTrayIconPath == "C:\\Icons\\keep-awake.ico", "import should normalize custom icon path");
        True(imported.CustomNotificationSoundPath == "C:\\Sounds\\notify.wav", "import should normalize custom sound path");
    }

    public static void SettingsStorePreservesTriggerEnumCompatibility()
    {
        var directory = Path.Combine(Path.GetTempPath(), "KeepAwake.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "settings.json");
        var store = new AppSettingsStore(path);
        var settings = new AppSettings
        {
            Triggers =
            [
                new TriggerRule
                {
                    Conditions =
                    [
                        new TriggerCondition { Kind = TriggerConditionKind.ServiceRunning, TextValue = "EventLog" }
                    ]
                }
            ]
        };

        store.Save(settings);
        var savedJson = File.ReadAllText(path);
        True(savedJson.Contains("\"ServiceRunning\"", StringComparison.Ordinal), "new settings should write enum names");

        File.WriteAllText(path, "{\"Triggers\":[{\"Conditions\":[{\"Kind\":2}]}]}");
        var loaded = store.Load();

        True(loaded.Triggers[0].Conditions[0].Kind == TriggerConditionKind.AcConnected, "old numeric enum values should retain their original meaning");
    }

    public static void SettingsStorePreservesTriggersEnabled()
    {
        var directory = Path.Combine(Path.GetTempPath(), "KeepAwake.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        var store = new AppSettingsStore(Path.Combine(directory, "settings.json"));

        store.Save(new AppSettings { TriggersEnabled = true });
        var loaded = store.Load();

        True(loaded.TriggersEnabled, "global trigger enabled setting should be preserved");
    }
}
