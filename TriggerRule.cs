namespace KeepAwake;

internal enum TriggerMatchMode
{
    All,
    Any
}

internal enum TriggerConflictPolicy
{
    KeepManualSession = 0,
    OverrideManualSession = 1
}

internal enum TriggerConditionKind
{
    ProcessRunning = 0,
    ForegroundProcess = 1,
    AcConnected = 2,
    AcDisconnected = 3,
    BatteryAboveThreshold = 4,
    BatteryBelowThreshold = 5,
    LocalIpAddressPresent = 6,
    DnsServerPresent = 7,
    NetworkInterfaceOnline = 8,
    ExternalDisplayConnected = 9,
    DriveMounted = 10,
    CpuUsageAboveThreshold = 11,
    GpuUsageAboveThreshold = 12,
    DiskThroughputAboveThreshold = 13,
    NetworkThroughputAboveThreshold = 14,
    UsbDeviceConnected = 15,
    BluetoothDeviceConnected = 16,
    AudioDeviceAvailable = 17,
    CameraInUse = 18,
    MicrophoneInUse = 19,
    AudioOutputInUse = 20,
    WindowTitleMatches = 21,
    CommandLineMatches = 22,
    ServiceRunning = 23,
    FileExists = 24,
    FileMissing = 25,
    FileChangedRecently = 26,
    BatteryCharging = 27,
    EnergySaverEnabled = 28,
    WifiSsidConnected = 29,
    VpnConnected = 30,
    SystemIdleAboveThreshold = 31,
    TimeWindowActive = 32,
    DisplayExtended = 33,
    DisplayMirrored = 34
}

internal sealed class TriggerRule
{
    public string Name { get; set; } = "Trigger v1";

    public bool IsEnabled { get; set; } = true;

    public TriggerMatchMode MatchMode { get; set; } = TriggerMatchMode.All;

    public int Priority { get; set; }

    public TriggerConflictPolicy ConflictPolicy { get; set; } = TriggerConflictPolicy.KeepManualSession;

    public List<TriggerCondition> Conditions { get; set; } = [new()];

    public bool PreventSystemSleep { get; set; } = true;

    public bool KeepDisplayOn { get; set; } = true;

    public int HitCount { get; set; }

    public void RecordHit()
    {
        if (HitCount < int.MaxValue)
        {
            HitCount++;
        }
    }

    public void Normalize()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            Name = "Trigger v1";
        }

        HitCount = Math.Max(0, HitCount);
        Priority = Math.Clamp(Priority, -100, 100);

        if (Conditions.Count == 0)
        {
            Conditions.Add(new TriggerCondition());
        }

        foreach (var condition in Conditions)
        {
            condition.Normalize();
        }
    }
}

internal sealed class TriggerCondition
{
    public TriggerConditionKind Kind { get; set; } = TriggerConditionKind.ProcessRunning;

    public string? TextValue { get; set; }

    public int ThresholdPercent { get; set; } = 50;

    public void Normalize()
    {
        TextValue = string.IsNullOrWhiteSpace(TextValue) ? null : TextValue.Trim();
        ThresholdPercent = Math.Clamp(ThresholdPercent, 1, 100);
    }
}
