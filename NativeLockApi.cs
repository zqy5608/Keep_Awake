using System.Runtime.InteropServices;

namespace KeepAwake;

internal static class NativeLockApi
{
    public static void Lock()
    {
        LockWorkStation();
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool LockWorkStation();
}
