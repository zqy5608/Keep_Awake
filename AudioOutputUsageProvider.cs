using System.Runtime.InteropServices;

namespace KeepAwake;

internal static class AudioOutputUsageProvider
{
    private static readonly Guid AudioSessionManager2Id = new("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F");

    public static bool IsDefaultOutputActive()
    {
        object? enumeratorObject = null;
        object? deviceObject = null;
        object? managerObject = null;
        IAudioSessionEnumerator? sessions = null;

        try
        {
            enumeratorObject = new MMDeviceEnumerator();
            var enumerator = (IMMDeviceEnumerator)enumeratorObject;
            if (enumerator.GetDefaultAudioEndpoint(EDataFlow.Render, ERole.Multimedia, out var device) != 0 || device is null)
            {
                return false;
            }

            deviceObject = device;
            var managerId = AudioSessionManager2Id;
            if (device.Activate(ref managerId, ClsCtxAll, IntPtr.Zero, out managerObject) != 0
                || managerObject is not IAudioSessionManager2 manager
                || manager.GetSessionEnumerator(out sessions) != 0
                || sessions is null)
            {
                return false;
            }

            return HasActiveSession(sessions);
        }
        catch
        {
            return false;
        }
        finally
        {
            ReleaseCom(sessions);
            ReleaseCom(managerObject);
            ReleaseCom(deviceObject);
            ReleaseCom(enumeratorObject);
        }
    }

    private static bool HasActiveSession(IAudioSessionEnumerator sessions)
    {
        if (sessions.GetCount(out var count) != 0)
        {
            return false;
        }

        for (var index = 0; index < count; index++)
        {
            IAudioSessionControl? session = null;
            try
            {
                if (sessions.GetSession(index, out session) == 0
                    && session is not null
                    && session.GetState(out var state) == 0
                    && state == AudioSessionState.Active)
                {
                    return true;
                }
            }
            finally
            {
                ReleaseCom(session);
            }
        }

        return false;
    }

    private static void ReleaseCom(object? value)
    {
        if (value is not null && Marshal.IsComObject(value))
        {
            Marshal.ReleaseComObject(value);
        }
    }

    private const int ClsCtxAll = 23;

    private enum EDataFlow
    {
        Render = 0
    }

    private enum ERole
    {
        Multimedia = 1
    }

    private enum AudioSessionState
    {
        Inactive = 0,
        Active = 1,
        Expired = 2
    }

    [ComImport]
    [Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
    private sealed class MMDeviceEnumerator
    {
    }

    [ComImport]
    [Guid("A95664D2-9614-4F35-A746-DE8DB63617E6")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMMDeviceEnumerator
    {
        [PreserveSig]
        int EnumAudioEndpoints();

        [PreserveSig]
        int GetDefaultAudioEndpoint(EDataFlow dataFlow, ERole role, out IMMDevice? device);
    }

    [ComImport]
    [Guid("D666063F-1587-4E43-81F1-B948E807363F")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMMDevice
    {
        [PreserveSig]
        int Activate(ref Guid interfaceId, int classContext, IntPtr activationParams, [MarshalAs(UnmanagedType.Interface)] out object? instance);
    }

    [ComImport]
    [Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IAudioSessionManager2
    {
        [PreserveSig]
        int GetAudioSessionControl();

        [PreserveSig]
        int GetSimpleAudioVolume();

        [PreserveSig]
        int GetSessionEnumerator(out IAudioSessionEnumerator? sessionEnumerator);
    }

    [ComImport]
    [Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IAudioSessionEnumerator
    {
        [PreserveSig]
        int GetCount(out int sessionCount);

        [PreserveSig]
        int GetSession(int sessionIndex, out IAudioSessionControl? session);
    }

    [ComImport]
    [Guid("F4B1A599-7266-4319-A8CA-E70ACB11E8CD")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IAudioSessionControl
    {
        [PreserveSig]
        int GetState(out AudioSessionState state);
    }
}
