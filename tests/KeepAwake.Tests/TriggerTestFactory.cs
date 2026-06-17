using KeepAwake;

internal static class TriggerTestFactory
{
    public static TriggerEvaluator NewTriggerEvaluator(
        string[]? processes = null,
        string? foregroundProcess = null,
        string[]? windowTitles = null,
        string[]? commandLines = null,
        string[]? runningServices = null,
        PowerStatusSnapshot? power = null,
        string[]? localIps = null,
        string[]? dnsServers = null,
        string[]? onlineInterfaces = null,
        string[]? wifiSsids = null,
        string[]? vpnConnections = null,
        bool externalDisplayConnected = false,
        bool displayExtended = false,
        bool displayMirrored = false,
        string[]? mountedDrives = null,
        string[]? existingFiles = null,
        string[]? recentFiles = null,
        bool idleEnough = false,
        bool inTimeWindow = false,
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
            new FakeNetworkStatusProvider(localIps ?? [], dnsServers ?? [], onlineInterfaces ?? [], wifiSsids ?? [], vpnConnections ?? []),
            new FakeDisplayStatusProvider(externalDisplayConnected, displayExtended, displayMirrored),
            new FakeStorageStatusProvider(mountedDrives ?? []),
            new FakeFileStatusProvider(existingFiles ?? [], recentFiles ?? []),
            new FakeTimeStatusProvider(idleEnough, inTimeWindow),
            new FakeSystemActivityProvider(activity ?? new SystemActivitySnapshot(0, 0, 0, 0)),
            new FakeDeviceStatusProvider(usbDevices ?? [], bluetoothDevices ?? [], audioDevices ?? []),
            new FakeDeviceUsageProvider(cameraInUse, microphoneInUse, audioOutputInUse));
    }
}
