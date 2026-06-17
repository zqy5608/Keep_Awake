using KeepAwake;

using static TestAssert;

internal static class TriggerTests
{
    public static void TriggerProcessConditionMatches()
    {
        var evaluator = NewTriggerEvaluator(processes: ["ffmpeg"]);
        var rule = new TriggerRule
        {
            Conditions =
            [
                new TriggerCondition { Kind = TriggerConditionKind.ProcessRunning, TextValue = "ffmpeg.exe" }
            ]
        };

        True(evaluator.IsMatch(rule), "process trigger should match normalized exe name");
    }

    public static void TriggerAllModeRequiresEveryCondition()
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

        True(!evaluator.IsMatch(rule), "all mode should fail when any condition is false");
    }

    public static void TriggerAnyModeAcceptsOneMatchingCondition()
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

        True(evaluator.IsMatch(rule), "any mode should pass when one condition is true");
    }

    public static void TriggerAdvancedProcessConditionsMatch()
    {
        var evaluator = NewTriggerEvaluator(
            windowTitles: ["Render Queue"],
            commandLines: ["ffmpeg --export project"],
            runningServices: ["Spooler"]);
        var rule = new TriggerRule
        {
            MatchMode = TriggerMatchMode.All,
            Conditions =
            [
                new TriggerCondition { Kind = TriggerConditionKind.WindowTitleMatches, TextValue = "render" },
                new TriggerCondition { Kind = TriggerConditionKind.CommandLineMatches, TextValue = "--export" },
                new TriggerCondition { Kind = TriggerConditionKind.ServiceRunning, TextValue = "spool" }
            ]
        };

        True(evaluator.IsMatch(rule), "window, command line, and service conditions should match configured fakes");
    }

    public static void TriggerSelectorReturnsFirstMatchingRule()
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

        True(ReferenceEquals(second, selected), "selector should return the first matching rule");
    }

    public static void TriggerNetworkAndStorageConditionsMatch()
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

        True(evaluator.IsMatch(rule), "network and storage conditions should match configured fakes");
    }

    public static void TriggerFileConditionsMatch()
    {
        var evaluator = NewTriggerEvaluator(
            existingFiles: ["C:\\Downloads\\movie.part"],
            recentFiles: ["C:\\Downloads\\movie.part"]);
        var rule = new TriggerRule
        {
            MatchMode = TriggerMatchMode.All,
            Conditions =
            [
                new TriggerCondition { Kind = TriggerConditionKind.FileExists, TextValue = "C:\\Downloads\\movie.part" },
                new TriggerCondition { Kind = TriggerConditionKind.FileMissing, TextValue = "C:\\Downloads\\movie.done" },
                new TriggerCondition { Kind = TriggerConditionKind.FileChangedRecently, TextValue = "C:\\Downloads\\movie.part", ThresholdPercent = 30 }
            ]
        };

        True(evaluator.IsMatch(rule), "file exists, missing, and recent-change conditions should match configured fakes");
    }

    public static void TriggerExternalDisplayConditionMatches()
    {
        var evaluator = NewTriggerEvaluator(externalDisplayConnected: true);
        var rule = new TriggerRule
        {
            Conditions =
            [
                new TriggerCondition { Kind = TriggerConditionKind.ExternalDisplayConnected }
            ]
        };

        True(evaluator.IsMatch(rule), "external display condition should match when display provider reports one");
    }

    public static void TriggerSystemActivityConditionsMatch()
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

        True(evaluator.IsMatch(rule), "system activity conditions should match configured sample");
    }

    public static void TriggerDeviceConditionsMatch()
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

        True(evaluator.IsMatch(rule), "device conditions should match configured fakes");
    }

    public static void TriggerDeviceUsageConditionsMatch()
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

        True(evaluator.IsMatch(rule), "device usage conditions should match configured fakes");
    }

    private static TriggerEvaluator NewTriggerEvaluator(
        string[]? processes = null,
        string? foregroundProcess = null,
        string[]? windowTitles = null,
        string[]? commandLines = null,
        string[]? runningServices = null,
        PowerStatusSnapshot? power = null,
        string[]? localIps = null,
        string[]? dnsServers = null,
        string[]? onlineInterfaces = null,
        bool externalDisplayConnected = false,
        string[]? mountedDrives = null,
        string[]? existingFiles = null,
        string[]? recentFiles = null,
        SystemActivitySnapshot? activity = null,
        string[]? usbDevices = null,
        string[]? bluetoothDevices = null,
        string[]? audioDevices = null,
        bool cameraInUse = false,
        bool microphoneInUse = false,
        bool audioOutputInUse = false)
    {
        return new TriggerEvaluator(
            new FakeProcessStatusProvider(processes ?? [], windowTitles ?? [], commandLines ?? [], runningServices ?? []),
            new FakeForegroundProcessProvider(foregroundProcess),
            new FakePowerStatusProvider(power ?? new PowerStatusSnapshot(false, true, null)),
            new FakeNetworkStatusProvider(localIps ?? [], dnsServers ?? [], onlineInterfaces ?? []),
            new FakeDisplayStatusProvider(externalDisplayConnected),
            new FakeStorageStatusProvider(mountedDrives ?? []),
            new FakeFileStatusProvider(existingFiles ?? [], recentFiles ?? []),
            new FakeSystemActivityProvider(activity ?? new SystemActivitySnapshot(0, 0, 0, 0)),
            new FakeDeviceStatusProvider(usbDevices ?? [], bluetoothDevices ?? [], audioDevices ?? []),
            new FakeDeviceUsageProvider(cameraInUse, microphoneInUse, audioOutputInUse));
    }
}
