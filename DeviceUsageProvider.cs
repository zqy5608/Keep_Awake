using Microsoft.Win32;

namespace KeepAwake;

internal interface IDeviceUsageProvider
{
    bool IsCameraInUse();

    bool IsMicrophoneInUse();

    bool IsAudioOutputInUse();
}

internal sealed class WindowsDeviceUsageProvider : IDeviceUsageProvider
{
    private const string ConsentStorePath = @"Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore";

    public bool IsCameraInUse()
    {
        return IsCapabilityInUse("webcam");
    }

    public bool IsMicrophoneInUse()
    {
        return IsCapabilityInUse("microphone");
    }

    public bool IsAudioOutputInUse()
    {
        return AudioOutputUsageProvider.IsDefaultOutputActive();
    }

    private static bool IsCapabilityInUse(string capabilityName)
    {
        try
        {
            using var root = Registry.CurrentUser.OpenSubKey(Path.Combine(ConsentStorePath, capabilityName));
            return root is not null && HasActiveUse(root);
        }
        catch
        {
            return false;
        }
    }

    private static bool HasActiveUse(RegistryKey key)
    {
        var start = ReadLong(key, "LastUsedTimeStart");
        var stop = ReadLong(key, "LastUsedTimeStop");
        if (start > 0 && (stop == 0 || stop < start))
        {
            return true;
        }

        foreach (var subKeyName in key.GetSubKeyNames())
        {
            using var child = key.OpenSubKey(subKeyName);
            if (child is not null && HasActiveUse(child))
            {
                return true;
            }
        }

        return false;
    }

    private static long ReadLong(RegistryKey key, string valueName)
    {
        return key.GetValue(valueName) switch
        {
            long value => value,
            int value => value,
            _ => 0
        };
    }
}
