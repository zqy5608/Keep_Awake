namespace KeepAwake;

internal sealed class TriggerEvaluator(
    IProcessStatusProvider processStatusProvider,
    IForegroundProcessProvider foregroundProcessProvider,
    IPowerStatusProvider powerStatusProvider,
    INetworkStatusProvider networkStatusProvider,
    IDisplayStatusProvider displayStatusProvider,
    IStorageStatusProvider storageStatusProvider,
    IFileStatusProvider fileStatusProvider,
    ITimeStatusProvider timeStatusProvider,
    ISystemActivityProvider systemActivityProvider,
    IDeviceStatusProvider deviceStatusProvider,
    IDeviceUsageProvider deviceUsageProvider)
{
    public static TriggerEvaluator CreateDefault()
    {
        return new TriggerEvaluator(
            new WindowsProcessStatusProvider(),
            new WindowsForegroundProcessProvider(),
            new WindowsPowerStatusProvider(),
            new WindowsNetworkStatusProvider(),
            new WindowsDisplayStatusProvider(),
            new WindowsStorageStatusProvider(),
            new WindowsFileStatusProvider(),
            new WindowsTimeStatusProvider(),
            new WindowsSystemActivityProvider(),
            new WindowsDeviceStatusProvider(),
            new WindowsDeviceUsageProvider());
    }

    public bool IsMatch(TriggerRule rule)
    {
        if (!rule.IsEnabled || rule.Conditions.Count == 0)
        {
            return false;
        }

        return rule.MatchMode == TriggerMatchMode.All
            ? rule.Conditions.All(IsMatch)
            : rule.Conditions.Any(IsMatch);
    }

    private bool IsMatch(TriggerCondition condition)
    {
        return condition.Kind switch
        {
            TriggerConditionKind.ProcessRunning => processStatusProvider.IsRunning(condition.TextValue),
            TriggerConditionKind.ForegroundProcess => foregroundProcessProvider.IsForeground(condition.TextValue),
            TriggerConditionKind.WindowTitleMatches => processStatusProvider.HasWindowTitle(condition.TextValue),
            TriggerConditionKind.CommandLineMatches => processStatusProvider.HasCommandLine(condition.TextValue),
            TriggerConditionKind.ServiceRunning => processStatusProvider.IsServiceRunning(condition.TextValue),
            TriggerConditionKind.AcConnected => powerStatusProvider.GetCurrent().IsAcConnected,
            TriggerConditionKind.AcDisconnected => !powerStatusProvider.GetCurrent().IsAcConnected,
            TriggerConditionKind.BatteryCharging => powerStatusProvider.GetCurrent().IsCharging,
            TriggerConditionKind.EnergySaverEnabled => powerStatusProvider.GetCurrent().IsEnergySaverEnabled,
            TriggerConditionKind.BatteryAboveThreshold => BatteryPercentIs(condition, static (actual, threshold) => actual >= threshold),
            TriggerConditionKind.BatteryBelowThreshold => BatteryPercentIs(condition, static (actual, threshold) => actual <= threshold),
            TriggerConditionKind.LocalIpAddressPresent => networkStatusProvider.HasLocalIpAddress(condition.TextValue),
            TriggerConditionKind.DnsServerPresent => networkStatusProvider.HasDnsServer(condition.TextValue),
            TriggerConditionKind.NetworkInterfaceOnline => networkStatusProvider.IsInterfaceOnline(condition.TextValue),
            TriggerConditionKind.WifiSsidConnected => networkStatusProvider.HasWifiSsid(condition.TextValue),
            TriggerConditionKind.VpnConnected => networkStatusProvider.IsVpnConnected(condition.TextValue),
            TriggerConditionKind.ExternalDisplayConnected => displayStatusProvider.HasExternalDisplay(),
            TriggerConditionKind.DisplayExtended => displayStatusProvider.IsExtendedMode(),
            TriggerConditionKind.DisplayMirrored => displayStatusProvider.IsMirroredMode(),
            TriggerConditionKind.DriveMounted => storageStatusProvider.IsDriveMounted(condition.TextValue),
            TriggerConditionKind.FileExists => fileStatusProvider.Exists(condition.TextValue),
            TriggerConditionKind.FileMissing => fileStatusProvider.IsMissing(condition.TextValue),
            TriggerConditionKind.FileChangedRecently => fileStatusProvider.ChangedWithin(condition.TextValue, condition.ThresholdPercent),
            TriggerConditionKind.SystemIdleAboveThreshold => timeStatusProvider.IsIdleForAtLeast(condition.ThresholdPercent),
            TriggerConditionKind.TimeWindowActive => timeStatusProvider.IsInTimeWindow(condition.TextValue),
            TriggerConditionKind.CpuUsageAboveThreshold => systemActivityProvider.GetCurrent().CpuPercent >= condition.ThresholdPercent,
            TriggerConditionKind.GpuUsageAboveThreshold => systemActivityProvider.GetCurrent().GpuPercent >= condition.ThresholdPercent,
            TriggerConditionKind.DiskThroughputAboveThreshold => BytesPerSecondIsAtLeast(systemActivityProvider.GetCurrent().DiskBytesPerSecond, condition),
            TriggerConditionKind.NetworkThroughputAboveThreshold => BytesPerSecondIsAtLeast(systemActivityProvider.GetCurrent().NetworkBytesPerSecond, condition),
            TriggerConditionKind.UsbDeviceConnected => deviceStatusProvider.HasUsbDevice(condition.TextValue),
            TriggerConditionKind.BluetoothDeviceConnected => deviceStatusProvider.HasBluetoothDevice(condition.TextValue),
            TriggerConditionKind.AudioDeviceAvailable => deviceStatusProvider.HasAudioDevice(condition.TextValue),
            TriggerConditionKind.CameraInUse => deviceUsageProvider.IsCameraInUse(),
            TriggerConditionKind.MicrophoneInUse => deviceUsageProvider.IsMicrophoneInUse(),
            TriggerConditionKind.AudioOutputInUse => deviceUsageProvider.IsAudioOutputInUse(),
            _ => false
        };
    }

    private bool BatteryPercentIs(TriggerCondition condition, Func<int, int, bool> predicate)
    {
        var status = powerStatusProvider.GetCurrent();
        return status.IsBatteryPresent
            && status.BatteryPercent is { } percent
            && predicate(percent, condition.ThresholdPercent);
    }

    private static bool BytesPerSecondIsAtLeast(double actualBytesPerSecond, TriggerCondition condition)
    {
        var thresholdBytesPerSecond = condition.ThresholdPercent * 1024d * 1024d;
        return actualBytesPerSecond >= thresholdBytesPerSecond;
    }
}
