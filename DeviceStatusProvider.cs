using System.Management;

namespace KeepAwake;

internal interface IDeviceStatusProvider
{
    bool HasUsbDevice(string? nameOrId);

    bool HasBluetoothDevice(string? nameOrId);

    bool HasAudioDevice(string? nameOrId);
}

internal sealed class WindowsDeviceStatusProvider : IDeviceStatusProvider
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromSeconds(5);
    private IReadOnlyList<DeviceInfo>? _pnpDevices;
    private DateTimeOffset _pnpDevicesAt;
    private IReadOnlyList<DeviceInfo>? _soundDevices;
    private DateTimeOffset _soundDevicesAt;

    public bool HasUsbDevice(string? nameOrId)
    {
        return GetPnpDevices().Any(device =>
            (StartsWith(device.PnpDeviceId, "USB") || StartsWith(device.DeviceId, "USB"))
            && Matches(device, nameOrId));
    }

    public bool HasBluetoothDevice(string? nameOrId)
    {
        return GetPnpDevices().Any(device =>
            (MatchesExact(device.PnpClass, "Bluetooth")
                || StartsWith(device.PnpDeviceId, "BTH")
                || Contains(device.Name, "Bluetooth"))
            && Matches(device, nameOrId));
    }

    public bool HasAudioDevice(string? nameOrId)
    {
        var pnpMatch = GetPnpDevices().Any(device =>
            (MatchesExact(device.PnpClass, "AudioEndpoint")
                || MatchesExact(device.PnpClass, "MEDIA"))
            && Matches(device, nameOrId));

        return pnpMatch || GetSoundDevices().Any(device => Matches(device, nameOrId));
    }

    private IReadOnlyList<DeviceInfo> GetPnpDevices()
    {
        if (_pnpDevices is not null && DateTimeOffset.Now - _pnpDevicesAt < CacheDuration)
        {
            return _pnpDevices;
        }

        _pnpDevices = QueryDevices("SELECT Name, Caption, Description, DeviceID, PNPDeviceID, PNPClass, Status FROM Win32_PnPEntity WHERE Status = 'OK'");
        _pnpDevicesAt = DateTimeOffset.Now;
        return _pnpDevices;
    }

    private IReadOnlyList<DeviceInfo> GetSoundDevices()
    {
        if (_soundDevices is not null && DateTimeOffset.Now - _soundDevicesAt < CacheDuration)
        {
            return _soundDevices;
        }

        _soundDevices = QueryDevices("SELECT Name, Caption, Description, DeviceID, PNPDeviceID, Status FROM Win32_SoundDevice WHERE Status = 'OK'");
        _soundDevicesAt = DateTimeOffset.Now;
        return _soundDevices;
    }

    private static IReadOnlyList<DeviceInfo> QueryDevices(string query)
    {
        try
        {
            using var searcher = new ManagementObjectSearcher(query);
            using var results = searcher.Get();
            var devices = new List<DeviceInfo>();
            foreach (ManagementBaseObject result in results)
            {
                devices.Add(new DeviceInfo(
                    GetString(result, "Name"),
                    GetString(result, "Caption"),
                    GetString(result, "Description"),
                    GetString(result, "DeviceID"),
                    GetString(result, "PNPDeviceID"),
                    GetString(result, "PNPClass")));
            }

            return devices;
        }
        catch
        {
            return [];
        }
    }

    private static bool Matches(DeviceInfo device, string? nameOrId)
    {
        if (string.IsNullOrWhiteSpace(nameOrId))
        {
            return true;
        }

        var expected = nameOrId.Trim();
        return device.Values.Any(value => Contains(value, expected));
    }

    private static string? GetString(ManagementBaseObject result, string propertyName)
    {
        try
        {
            return result[propertyName]?.ToString();
        }
        catch
        {
            return null;
        }
    }

    private static bool Contains(string? actual, string expected)
    {
        return actual?.Contains(expected, StringComparison.OrdinalIgnoreCase) == true;
    }

    private static bool StartsWith(string? actual, string expected)
    {
        return actual?.StartsWith(expected, StringComparison.OrdinalIgnoreCase) == true;
    }

    private static bool MatchesExact(string? actual, string expected)
    {
        return string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase);
    }
}

internal sealed record DeviceInfo(
    string? Name,
    string? Caption,
    string? Description,
    string? DeviceId,
    string? PnpDeviceId,
    string? PnpClass)
{
    public IEnumerable<string> Values
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(Name))
            {
                yield return Name;
            }

            if (!string.IsNullOrWhiteSpace(Caption))
            {
                yield return Caption;
            }

            if (!string.IsNullOrWhiteSpace(Description))
            {
                yield return Description;
            }

            if (!string.IsNullOrWhiteSpace(DeviceId))
            {
                yield return DeviceId;
            }

            if (!string.IsNullOrWhiteSpace(PnpDeviceId))
            {
                yield return PnpDeviceId;
            }
        }
    }
}
