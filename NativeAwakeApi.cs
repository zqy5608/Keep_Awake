using System.ComponentModel;
using System.Runtime.InteropServices;

namespace KeepAwake;

[Flags]
internal enum ExecutionState : uint
{
    Continuous = 0x80000000,
    SystemRequired = 0x00000001,
    DisplayRequired = 0x00000002
}

internal static class NativeAwakeApi
{
    public static void Apply(bool preventSystemSleep, bool keepDisplayOn)
    {
        var state = ExecutionState.Continuous;

        if (preventSystemSleep)
        {
            state |= ExecutionState.SystemRequired;
        }

        if (keepDisplayOn)
        {
            state |= ExecutionState.DisplayRequired;
        }

        SetExecutionStateOrThrow(state);
    }

    public static void Release()
    {
        SetExecutionStateOrThrow(ExecutionState.Continuous);
    }

    private static void SetExecutionStateOrThrow(ExecutionState state)
    {
        if (SetThreadExecutionState(state) == 0)
        {
            throw new Win32Exception(Marshal.GetLastWin32Error(), "SetThreadExecutionState failed.");
        }
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern ExecutionState SetThreadExecutionState(ExecutionState esFlags);
}
