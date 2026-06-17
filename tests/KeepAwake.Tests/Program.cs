using KeepAwake;

var tests = new (string Name, Action Test)[]
{
    ("low battery stops before wake lock", LowBatteryStopsBeforeWakeLock),
    ("ac power ignores low battery threshold", AcPowerIgnoresLowBatteryThreshold),
    ("controller toggles current display wake", ControllerTogglesCurrentDisplayWake),
    ("corrupt settings fall back to defaults", CorruptSettingsFallBackToDefaults),
    ("trigger process condition matches", TriggerProcessConditionMatches),
    ("trigger all mode requires every condition", TriggerAllModeRequiresEveryCondition),
    ("trigger any mode accepts one matching condition", TriggerAnyModeAcceptsOneMatchingCondition),
    ("trigger selector returns first matching rule", TriggerSelectorReturnsFirstMatchingRule),
    ("trigger network and storage conditions match", TriggerNetworkAndStorageConditionsMatch),
    ("trigger external display condition matches", TriggerExternalDisplayConditionMatches),
    ("trigger system activity conditions match", TriggerSystemActivityConditionsMatch),
    ("trigger device conditions match", TriggerDeviceConditionsMatch),
    ("trigger device usage conditions match", TriggerDeviceUsageConditionsMatch),
    ("theme service follows dark registry value", ThemeServiceFollowsDarkRegistryValue),
    ("language service normalizes codes", LanguageServiceNormalizesCodes),
    ("controller supports English status language", ControllerSupportsEnglishStatusLanguage),
    ("app data path honors override", AppDataPathHonorsOverride),
    ("toast script escapes XML text", ToastScriptEscapesXmlText),
    ("directory activity detects recent file", DirectoryActivityDetectsRecentFile),
    ("behavior settings normalize ranges", BehaviorSettingsNormalizeRanges),
    ("settings export import round trips", SettingsExportImportRoundTrips),
    ("local control parses duration command", LocalControlParsesDurationCommand),
    ("local control parses quoted process command", LocalControlParsesQuotedProcessCommand),
    ("saved duration session restores remaining time", SavedDurationSessionRestoresRemainingTime),
    ("trigger session is not saved for startup restore", TriggerSessionIsNotSavedForStartupRestore),
    ("controller supports 12 hour status time", ControllerSupports12HourStatusTime)
};

var failed = 0;
foreach (var (name, test) in tests)
{
    try
    {
        test();
        Console.WriteLine($"PASS {name}");
    }
    catch (Exception ex)
    {
        failed++;
        Console.Error.WriteLine($"FAIL {name}: {ex.Message}");
    }
}

if (failed > 0)
{
    Environment.ExitCode = 1;
}

static void LowBatteryStopsBeforeWakeLock()
{
    var awake = new FakeAwakeStateService();
    var power = new FakePowerStatusProvider(new PowerStatusSnapshot(true, false, 19));
    using var controller = new AwakeController(awake, power);

    controller.Start(NewSession());

    Assert(controller.CurrentSession is null, "session should stop");
    Assert(!controller.IsKeepingAwake, "wake lock should be inactive");
    Assert(awake.ApplyCount == 0, "wake lock should not apply before low-battery stop");
}

static void AcPowerIgnoresLowBatteryThreshold()
{
    var awake = new FakeAwakeStateService();
    var power = new FakePowerStatusProvider(new PowerStatusSnapshot(true, true, 5));
    using var controller = new AwakeController(awake, power);

    controller.Start(NewSession());

    Assert(controller.CurrentSession is not null, "session should stay active on AC power");
    Assert(controller.IsKeepingAwake, "wake lock should be active");
    Assert(awake.ApplyCount > 0, "wake lock should apply");
}

static void ControllerTogglesCurrentDisplayWake()
{
    var awake = new FakeAwakeStateService();
    using var controller = new AwakeController(awake, new FakePowerStatusProvider(new PowerStatusSnapshot(false, true, null)));

    controller.Start(NewSession());
    controller.SetCurrentDisplayWake(false);

    Assert(controller.CurrentSession?.KeepDisplayOn == false, "current session should store display wake choice");
    Assert(awake.LastKeepDisplayOn == false, "wake service should receive updated display wake choice");
}

static void CorruptSettingsFallBackToDefaults()
{
    var path = Path.Combine(
        Path.GetTempPath(),
        "KeepAwake.Tests",
        Guid.NewGuid().ToString("N"),
        "settings.json");
    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
    File.WriteAllText(path, "{ bad json");

    var settings = new AppSettingsStore(path).Load();

    Assert(settings.PreventSystemSleep, "prevent sleep default should be true");
    Assert(settings.KeepDisplayOn, "display default should be true");
    Assert(settings.CloseToTray, "close to tray default should be true");
    Assert(settings.LowBatteryProtectionEnabled, "low battery default should be true");
    Assert(settings.LowBatteryThresholdPercent == 20, "low battery threshold default should be 20");
    Assert(settings.HotKeyEnabled, "hotkey default should be true");
    Assert(settings.NotificationsEnabled, "notifications default should be true");
    Assert(settings.DriveAliveIntervalSeconds == 60, "drive alive interval default should be 60");
    Assert(settings.DirectoryActivityQuietSeconds == 60, "directory quiet default should be 60");
    Assert(settings.AllowScreenSaver, "screen saver default should be allowed");
    Assert(!settings.StopWhenOnBattery, "stop on battery default should be false");
    Assert(!settings.IdleLockEnabled, "idle lock default should be false");
    Assert(settings.IdleLockMinutes == 30, "idle lock minutes default should be 30");
    Assert(!settings.MouseJiggleEnabled, "mouse jiggle default should be false");
    Assert(settings.MouseJiggleSeconds == 60, "mouse jiggle seconds default should be 60");
    Assert(!settings.StartMinimizedToTray, "start to tray default should be false");
    Assert(!settings.RestoreLastSessionOnStartup, "restore session default should be false");
    Assert(settings.StartTriggersOnStartup, "start triggers on startup default should be true");
    Assert(settings.Use24HourTime, "24-hour time default should be true");
    Assert(settings.FollowSystemTheme, "follow system theme default should be true");
    Assert(settings.LanguageCode == LanguageService.Chinese, "language default should be Chinese");
    Assert(settings.DefaultDurationMinutes == 30, "default duration should be 30 minutes");
    Assert(settings.CustomTrayIconPath is null, "custom tray icon default should be null");
    Assert(settings.CustomNotificationSoundPath is null, "custom notification sound default should be null");
}

static void TriggerProcessConditionMatches()
{
    var evaluator = NewTriggerEvaluator(processes: ["ffmpeg"]);
    var rule = new TriggerRule
    {
        Conditions =
        [
            new TriggerCondition { Kind = TriggerConditionKind.ProcessRunning, TextValue = "ffmpeg.exe" }
        ]
    };

    Assert(evaluator.IsMatch(rule), "process trigger should match normalized exe name");
}

static void TriggerAllModeRequiresEveryCondition()
{
    var evaluator = NewTriggerEvaluator(processes: ["ffmpeg"], power: new PowerStatusSnapshot(true, false, 75));
    var rule = new TriggerRule
    {
        MatchMode = TriggerMatchMode.All,
        Conditions =
        [
            new TriggerCondition { Kind = TriggerConditionKind.ProcessRunning, TextValue = "ffmpeg" },
            new TriggerCondition { Kind = TriggerConditionKind.AcConnected }
        ]
    };

    Assert(!evaluator.IsMatch(rule), "all mode should fail when any condition is false");
}

static void TriggerAnyModeAcceptsOneMatchingCondition()
{
    var evaluator = NewTriggerEvaluator(processes: ["ffmpeg"], power: new PowerStatusSnapshot(false, true, null));
    var rule = new TriggerRule
    {
        MatchMode = TriggerMatchMode.Any,
        Conditions =
        [
            new TriggerCondition { Kind = TriggerConditionKind.ProcessRunning, TextValue = "missing" },
            new TriggerCondition { Kind = TriggerConditionKind.AcConnected }
        ]
    };

    Assert(evaluator.IsMatch(rule), "any mode should pass when one condition is true");
}

static void TriggerSelectorReturnsFirstMatchingRule()
{
    var evaluator = NewTriggerEvaluator(processes: ["ffmpeg"]);
    var first = new TriggerRule
    {
        Name = "first",
        Conditions = [new TriggerCondition { Kind = TriggerConditionKind.ProcessRunning, TextValue = "missing" }]
    };
    var second = new TriggerRule
    {
        Name = "second",
        Conditions = [new TriggerCondition { Kind = TriggerConditionKind.ProcessRunning, TextValue = "ffmpeg" }]
    };

    var selected = TriggerSelector.FirstMatching([first, second], evaluator);

    Assert(ReferenceEquals(second, selected), "selector should return the first matching rule");
}

static void TriggerNetworkAndStorageConditionsMatch()
{
    var evaluator = NewTriggerEvaluator(
        localIps: ["192.168.1.50"],
        dnsServers: ["1.1.1.1"],
        onlineInterfaces: ["Wi-Fi"],
        mountedDrives: ["D:"]);
    var rule = new TriggerRule
    {
        MatchMode = TriggerMatchMode.All,
        Conditions =
        [
            new TriggerCondition { Kind = TriggerConditionKind.LocalIpAddressPresent, TextValue = "192.168.1.50" },
            new TriggerCondition { Kind = TriggerConditionKind.DnsServerPresent, TextValue = "1.1.1.1" },
            new TriggerCondition { Kind = TriggerConditionKind.NetworkInterfaceOnline, TextValue = "Wi-Fi" },
            new TriggerCondition { Kind = TriggerConditionKind.DriveMounted, TextValue = "D" }
        ]
    };

    Assert(evaluator.IsMatch(rule), "network and storage conditions should match configured fakes");
}

static void TriggerExternalDisplayConditionMatches()
{
    var evaluator = NewTriggerEvaluator(externalDisplayConnected: true);
    var rule = new TriggerRule
    {
        Conditions =
        [
            new TriggerCondition { Kind = TriggerConditionKind.ExternalDisplayConnected }
        ]
    };

    Assert(evaluator.IsMatch(rule), "external display condition should match when display provider reports one");
}

static void TriggerSystemActivityConditionsMatch()
{
    var evaluator = NewTriggerEvaluator(activity: new SystemActivitySnapshot(
        CpuPercent: 75,
        GpuPercent: 65,
        DiskBytesPerSecond: 20 * 1024 * 1024,
        NetworkBytesPerSecond: 8 * 1024 * 1024));
    var rule = new TriggerRule
    {
        MatchMode = TriggerMatchMode.All,
        Conditions =
        [
            new TriggerCondition { Kind = TriggerConditionKind.CpuUsageAboveThreshold, ThresholdPercent = 50 },
            new TriggerCondition { Kind = TriggerConditionKind.GpuUsageAboveThreshold, ThresholdPercent = 50 },
            new TriggerCondition { Kind = TriggerConditionKind.DiskThroughputAboveThreshold, ThresholdPercent = 10 },
            new TriggerCondition { Kind = TriggerConditionKind.NetworkThroughputAboveThreshold, ThresholdPercent = 5 }
        ]
    };

    Assert(evaluator.IsMatch(rule), "system activity conditions should match configured sample");
}

static void TriggerDeviceConditionsMatch()
{
    var evaluator = NewTriggerEvaluator(
        usbDevices: ["USB\\VID_1234"],
        bluetoothDevices: ["Bluetooth Keyboard"],
        audioDevices: ["Speakers"]);
    var rule = new TriggerRule
    {
        MatchMode = TriggerMatchMode.All,
        Conditions =
        [
            new TriggerCondition { Kind = TriggerConditionKind.UsbDeviceConnected, TextValue = "VID_1234" },
            new TriggerCondition { Kind = TriggerConditionKind.BluetoothDeviceConnected, TextValue = "keyboard" },
            new TriggerCondition { Kind = TriggerConditionKind.AudioDeviceAvailable, TextValue = "speaker" }
        ]
    };

    Assert(evaluator.IsMatch(rule), "device conditions should match configured fakes");
}

static void TriggerDeviceUsageConditionsMatch()
{
    var evaluator = NewTriggerEvaluator(cameraInUse: true, microphoneInUse: true, audioOutputInUse: true);
    var rule = new TriggerRule
    {
        MatchMode = TriggerMatchMode.All,
        Conditions =
        [
            new TriggerCondition { Kind = TriggerConditionKind.CameraInUse },
            new TriggerCondition { Kind = TriggerConditionKind.MicrophoneInUse },
            new TriggerCondition { Kind = TriggerConditionKind.AudioOutputInUse }
        ]
    };

    Assert(evaluator.IsMatch(rule), "device usage conditions should match configured fakes");
}

static void ThemeServiceFollowsDarkRegistryValue()
{
    Assert(ThemeService.ShouldUseDarkTheme(true, 0), "registry value 0 should mean dark theme when following system");
    Assert(!ThemeService.ShouldUseDarkTheme(true, 1), "registry value 1 should mean light theme");
    Assert(!ThemeService.ShouldUseDarkTheme(false, 0), "disabled follow setting should keep light theme");
}

static void LanguageServiceNormalizesCodes()
{
    Assert(LanguageService.Normalize("en-US") == LanguageService.English, "en-US should be accepted");
    Assert(LanguageService.Normalize("missing") == LanguageService.Chinese, "unknown language should fall back to Chinese");
}

static void ControllerSupportsEnglishStatusLanguage()
{
    var previousLanguage = LanguageService.CurrentCode;
    LanguageService.CurrentCode = LanguageService.English;
    var awake = new FakeAwakeStateService();
    var power = new FakePowerStatusProvider(new PowerStatusSnapshot(false, true, null));
    try
    {
        using var controller = new AwakeController(awake, power);
        controller.Start(new AwakeSession(
            AwakeSessionKind.Indefinite,
            DateTimeOffset.Now,
            null,
            null,
            true,
            true));

        Assert(controller.StatusTitle == "Keeping awake", "English status title should be used");
        Assert(controller.StatusDetails.Contains("mode:", StringComparison.OrdinalIgnoreCase), "English status details should be used");
    }
    finally
    {
        LanguageService.CurrentCode = previousLanguage;
    }
}

static void AppDataPathHonorsOverride()
{
    var previous = Environment.GetEnvironmentVariable(AppDataPath.OverrideEnvironmentVariable);
    var root = Path.Combine(Path.GetTempPath(), "KeepAwake.Tests", Guid.NewGuid().ToString("N"));
    try
    {
        Environment.SetEnvironmentVariable(AppDataPath.OverrideEnvironmentVariable, root);
        Assert(AppDataPath.GetAppDirectory() == Path.Combine(root, "KeepAwake"), "app data override should be used");
    }
    finally
    {
        Environment.SetEnvironmentVariable(AppDataPath.OverrideEnvironmentVariable, previous);
    }
}

static void ToastScriptEscapesXmlText()
{
    var script = WindowsToastService.BuildScript("A&B", "C<D");

    Assert(script.Contains("ToastNotificationManager", StringComparison.Ordinal), "toast script should use Windows toast APIs");
    Assert(script.Contains("A&amp;B", StringComparison.Ordinal), "toast title should be XML escaped");
    Assert(script.Contains("C&lt;D", StringComparison.Ordinal), "toast message should be XML escaped");
}

static TriggerEvaluator NewTriggerEvaluator(
    string[]? processes = null,
    string? foregroundProcess = null,
    PowerStatusSnapshot? power = null,
    string[]? localIps = null,
    string[]? dnsServers = null,
    string[]? onlineInterfaces = null,
    bool externalDisplayConnected = false,
    string[]? mountedDrives = null,
    SystemActivitySnapshot? activity = null,
    string[]? usbDevices = null,
    string[]? bluetoothDevices = null,
    string[]? audioDevices = null,
    bool cameraInUse = false,
    bool microphoneInUse = false,
    bool audioOutputInUse = false)
{
    return new TriggerEvaluator(
        new FakeProcessStatusProvider(processes ?? []),
        new FakeForegroundProcessProvider(foregroundProcess),
        new FakePowerStatusProvider(power ?? new PowerStatusSnapshot(false, true, null)),
        new FakeNetworkStatusProvider(localIps ?? [], dnsServers ?? [], onlineInterfaces ?? []),
        new FakeDisplayStatusProvider(externalDisplayConnected),
        new FakeStorageStatusProvider(mountedDrives ?? []),
        new FakeSystemActivityProvider(activity ?? new SystemActivitySnapshot(0, 0, 0, 0)),
        new FakeDeviceStatusProvider(usbDevices ?? [], bluetoothDevices ?? [], audioDevices ?? []),
        new FakeDeviceUsageProvider(cameraInUse, microphoneInUse, audioOutputInUse));
}

static void DirectoryActivityDetectsRecentFile()
{
    var directory = Path.Combine(Path.GetTempPath(), "KeepAwake.Tests", Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(directory);
    File.WriteAllText(Path.Combine(directory, "download.tmp"), "active");

    var monitor = new DirectoryActivityMonitor();

    Assert(monitor.IsActive(true, directory, 60, DateTimeOffset.Now), "recent file should be active");
}

static void BehaviorSettingsNormalizeRanges()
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

    Assert(settings.LowBatteryThresholdPercent == 100, "low battery threshold should clamp high");
    Assert(settings.DefaultDurationMinutes == 1, "default duration should clamp low");
    Assert(settings.IdleLockMinutes == 1, "idle lock minutes should clamp low");
    Assert(settings.MouseJiggleSeconds == 15, "mouse jiggle seconds should clamp low");
    Assert(settings.DriveAliveIntervalSeconds == 15, "drive alive seconds should clamp low");
    Assert(settings.DirectoryActivityQuietSeconds == 5, "directory activity seconds should clamp low");
}

static void SettingsExportImportRoundTrips()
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

    Assert(!imported.KeepDisplayOn, "import should preserve display setting");
    Assert(imported.IdleLockEnabled, "import should preserve behavior setting");
    Assert(imported.CustomTrayIconPath == "C:\\Icons\\keep-awake.ico", "import should normalize custom icon path");
    Assert(imported.CustomNotificationSoundPath == "C:\\Sounds\\notify.wav", "import should normalize custom sound path");
}

static void LocalControlParsesDurationCommand()
{
    var ok = LocalControlCommandParser.TryParse(
        "start --duration 2h",
        out var command,
        out var error);

    Assert(ok, $"duration command should parse: {error}");
    Assert(command is not null, "duration command should not be null");
    Assert(command?.Action == LocalControlAction.StartDuration, "duration action should be selected");
    Assert(command!.DurationMinutes == 120, "2h should parse to 120 minutes");
}

static void LocalControlParsesQuotedProcessCommand()
{
    var ok = LocalControlCommandParser.TryParse(
        "start --while-process \"ffmpeg worker\"",
        out var command,
        out var error);

    Assert(ok, $"process command should parse: {error}");
    Assert(command is not null, "process command should not be null");
    Assert(command?.Action == LocalControlAction.StartProcess, "process action should be selected");
    Assert(command!.ProcessName == "ffmpeg worker", "quoted process name should be preserved");
}

static void SavedDurationSessionRestoresRemainingTime()
{
    var now = DateTimeOffset.Now;
    var session = new AwakeSession(
        AwakeSessionKind.Duration,
        now.AddMinutes(-5),
        now.AddSeconds(90),
        null,
        true,
        false);

    var saved = SavedSessionSettings.FromActiveManualSession(session, now);
    var restored = saved?.ToSession(now.AddMinutes(10));

    Assert(saved is not null, "active manual duration session should be saved");
    Assert(restored is not null, "saved duration session should restore");
    Assert(restored!.EndsAt is not null, "restored duration should have an end time");
    var restoredEndsAt = restored.EndsAt!.Value;
    Assert((int)Math.Round((restoredEndsAt - now.AddMinutes(10)).TotalSeconds) == 90, "remaining time should be restored");
    Assert(!restored.KeepDisplayOn, "session behavior should be preserved");
}

static void TriggerSessionIsNotSavedForStartupRestore()
{
    var session = new AwakeSession(
        AwakeSessionKind.Indefinite,
        DateTimeOffset.Now,
        null,
        null,
        true,
        true,
        Origin: AwakeSessionOrigin.Trigger,
        TriggerName: "AC power");

    var saved = SavedSessionSettings.FromActiveManualSession(session, DateTimeOffset.Now);

    Assert(saved is null, "trigger sessions should not be saved as manual startup sessions");
}

static void ControllerSupports12HourStatusTime()
{
    var previousLanguage = LanguageService.CurrentCode;
    LanguageService.CurrentCode = LanguageService.Chinese;
    var awake = new FakeAwakeStateService();
    var power = new FakePowerStatusProvider(new PowerStatusSnapshot(false, true, null));
    try
    {
        using var controller = new AwakeController(awake, power) { Use24HourTime = false };
        var startedAt = new DateTimeOffset(DateTime.Today.AddHours(13).AddMinutes(5));

        controller.Start(new AwakeSession(
            AwakeSessionKind.Indefinite,
            startedAt,
            null,
            null,
            true,
            true));

        Assert(controller.StatusDetails.Contains("1:05", StringComparison.Ordinal), "12-hour status should show 1:05");
        Assert(!controller.StatusDetails.Contains("13:05", StringComparison.Ordinal), "12-hour status should not show 13:05");
    }
    finally
    {
        LanguageService.CurrentCode = previousLanguage;
    }
}

static AwakeSession NewSession()
{
    return new AwakeSession(
        AwakeSessionKind.Indefinite,
        DateTimeOffset.Now,
        null,
        null,
        true,
        true,
        LowBatteryProtectionEnabled: true,
        LowBatteryThresholdPercent: 20);
}

static void Assert(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

internal sealed class FakeAwakeStateService : IAwakeStateService
{
    public int ApplyCount { get; private set; }

    public bool? LastKeepDisplayOn { get; private set; }

    public void Apply(bool preventSystemSleep, bool keepDisplayOn)
    {
        ApplyCount++;
        LastKeepDisplayOn = keepDisplayOn;
    }

    public void Release()
    {
    }
}

internal sealed class FakePowerStatusProvider(PowerStatusSnapshot snapshot) : IPowerStatusProvider
{
    public PowerStatusSnapshot GetCurrent() => snapshot;
}

internal sealed class FakeProcessStatusProvider(string[] processNames) : IProcessStatusProvider
{
    public bool IsRunning(string? processName)
    {
        var normalized = ProcessName.Normalize(processName);
        return normalized is not null
            && processNames.Select(ProcessName.Normalize).Contains(normalized, StringComparer.OrdinalIgnoreCase);
    }
}

internal sealed class FakeForegroundProcessProvider(string? foregroundProcess) : IForegroundProcessProvider
{
    public bool IsForeground(string? processName)
    {
        return string.Equals(
            ProcessName.Normalize(processName),
            ProcessName.Normalize(foregroundProcess),
            StringComparison.OrdinalIgnoreCase);
    }
}

internal sealed class FakeNetworkStatusProvider(string[] localIps, string[] dnsServers, string[] onlineInterfaces) : INetworkStatusProvider
{
    public bool HasLocalIpAddress(string? address)
    {
        return Contains(localIps, address);
    }

    public bool HasDnsServer(string? address)
    {
        return Contains(dnsServers, address);
    }

    public bool IsInterfaceOnline(string? nameOrDescription)
    {
        return Contains(onlineInterfaces, nameOrDescription);
    }

    private static bool Contains(string[] values, string? value)
    {
        return !string.IsNullOrWhiteSpace(value)
            && values.Contains(value, StringComparer.OrdinalIgnoreCase);
    }
}

internal sealed class FakeDisplayStatusProvider(bool connected) : IDisplayStatusProvider
{
    public bool HasExternalDisplay() => connected;
}

internal sealed class FakeStorageStatusProvider(string[] mountedDrives) : IStorageStatusProvider
{
    public bool IsDriveMounted(string? rootOrLetter)
    {
        var normalized = Normalize(rootOrLetter);
        return mountedDrives
            .Select(Normalize)
            .Contains(normalized, StringComparer.OrdinalIgnoreCase);
    }

    private static string? Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return value.Trim().TrimEnd('\\', '/', ':');
    }
}

internal sealed class FakeSystemActivityProvider(SystemActivitySnapshot snapshot) : ISystemActivityProvider
{
    public SystemActivitySnapshot GetCurrent() => snapshot;
}

internal sealed class FakeDeviceStatusProvider(string[] usbDevices, string[] bluetoothDevices, string[] audioDevices) : IDeviceStatusProvider
{
    public bool HasUsbDevice(string? nameOrId)
    {
        return Contains(usbDevices, nameOrId);
    }

    public bool HasBluetoothDevice(string? nameOrId)
    {
        return Contains(bluetoothDevices, nameOrId);
    }

    public bool HasAudioDevice(string? nameOrId)
    {
        return Contains(audioDevices, nameOrId);
    }

    private static bool Contains(string[] values, string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? values.Length > 0
            : values.Any(item => item.Contains(value, StringComparison.OrdinalIgnoreCase));
    }
}

internal sealed class FakeDeviceUsageProvider(bool cameraInUse, bool microphoneInUse, bool audioOutputInUse) : IDeviceUsageProvider
{
    public bool IsCameraInUse() => cameraInUse;

    public bool IsMicrophoneInUse() => microphoneInUse;

    public bool IsAudioOutputInUse() => audioOutputInUse;
}
