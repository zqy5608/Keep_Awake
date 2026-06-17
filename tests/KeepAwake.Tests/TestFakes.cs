using KeepAwake;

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

internal sealed class FakeProcessStatusProvider(
    string[] processNames,
    string[] windowTitles,
    string[] commandLines,
    string[] runningServices) : IProcessStatusProvider
{
    public bool IsRunning(string? processName)
    {
        var normalized = ProcessName.Normalize(processName);
        return normalized is not null
            && processNames.Select(ProcessName.Normalize).Contains(normalized, StringComparer.OrdinalIgnoreCase);
    }

    public bool HasWindowTitle(string? titleFragment)
    {
        return Contains(windowTitles, titleFragment);
    }

    public bool HasCommandLine(string? commandLineFragment)
    {
        return Contains(commandLines, commandLineFragment);
    }

    public bool IsServiceRunning(string? serviceName)
    {
        return Contains(runningServices, serviceName);
    }

    private static bool Contains(string[] values, string? value)
    {
        return !string.IsNullOrWhiteSpace(value)
            && values.Any(item => item.Contains(value, StringComparison.OrdinalIgnoreCase));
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

internal sealed class FakeNetworkStatusProvider(
    string[] localIps,
    string[] dnsServers,
    string[] onlineInterfaces,
    string[] wifiSsids,
    string[] vpnConnections) : INetworkStatusProvider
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

    public bool HasWifiSsid(string? ssid)
    {
        return Contains(wifiSsids, ssid);
    }

    public bool IsVpnConnected(string? nameOrDescription)
    {
        return string.IsNullOrWhiteSpace(nameOrDescription)
            ? vpnConnections.Length > 0
            : ContainsFragment(vpnConnections, nameOrDescription);
    }

    private static bool Contains(string[] values, string? value)
    {
        return !string.IsNullOrWhiteSpace(value)
            && values.Contains(value, StringComparer.OrdinalIgnoreCase);
    }

    private static bool ContainsFragment(string[] values, string? value)
    {
        return !string.IsNullOrWhiteSpace(value)
            && values.Any(item => item.Contains(value, StringComparison.OrdinalIgnoreCase));
    }
}

internal sealed class FakeDisplayStatusProvider(bool connected, bool extended, bool mirrored) : IDisplayStatusProvider
{
    public bool HasExternalDisplay() => connected;

    public bool IsExtendedMode() => extended;

    public bool IsMirroredMode() => mirrored;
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

internal sealed class FakeFileStatusProvider(string[] existingFiles, string[] recentFiles) : IFileStatusProvider
{
    public bool Exists(string? path)
    {
        return Contains(existingFiles, path);
    }

    public bool IsMissing(string? path)
    {
        return !Contains(existingFiles, path);
    }

    public bool ChangedWithin(string? path, int seconds)
    {
        return seconds > 0 && Contains(recentFiles, path);
    }

    private static bool Contains(string[] values, string? value)
    {
        return !string.IsNullOrWhiteSpace(value)
            && values.Contains(value, StringComparer.OrdinalIgnoreCase);
    }
}

internal sealed class FakeTimeStatusProvider(bool idleEnough, bool inTimeWindow) : ITimeStatusProvider
{
    public bool IsIdleForAtLeast(int minutes)
    {
        return minutes > 0 && idleEnough;
    }

    public bool IsInTimeWindow(string? window)
    {
        return !string.IsNullOrWhiteSpace(window) && inTimeWindow;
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
