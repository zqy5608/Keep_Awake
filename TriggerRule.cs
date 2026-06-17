namespace KeepAwake;

internal enum TriggerMatchMode
{
    All,
    Any
}

internal enum TriggerConditionKind
{
    ProcessRunning,
    ForegroundProcess,
    WindowTitleMatches,
    CommandLineMatches,
    ServiceRunning,
    AcConnected,
    AcDisconnected,
    BatteryAboveThreshold,
    BatteryBelowThreshold,
    LocalIpAddressPresent,
    DnsServerPresent,
    NetworkInterfaceOnline,
    ExternalDisplayConnected,
    DriveMounted,
    CpuUsageAboveThreshold,
    GpuUsageAboveThreshold,
    DiskThroughputAboveThreshold,
    NetworkThroughputAboveThreshold,
    UsbDeviceConnected,
    BluetoothDeviceConnected,
    AudioDeviceAvailable,
    CameraInUse,
    MicrophoneInUse,
    AudioOutputInUse
}

internal sealed class TriggerRule
{
    public string Name { get; set; } = "Trigger v1";

    public bool IsEnabled { get; set; } = true;

    public TriggerMatchMode MatchMode { get; set; } = TriggerMatchMode.All;

    public List<TriggerCondition> Conditions { get; set; } = [new()];

    public bool PreventSystemSleep { get; set; } = true;

    public bool KeepDisplayOn { get; set; } = true;

    public void Normalize()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            Name = "Trigger v1";
        }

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
