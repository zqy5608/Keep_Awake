using System.Diagnostics;
using System.Runtime.InteropServices;

namespace KeepAwake;

internal interface IForegroundProcessProvider
{
    bool IsForeground(string? processName);
}

internal sealed class WindowsForegroundProcessProvider : IForegroundProcessProvider
{
    public bool IsForeground(string? processName)
    {
        var normalized = ProcessName.Normalize(processName);
        if (normalized is null)
        {
            return false;
        }

        var handle = GetForegroundWindow();
        if (handle == IntPtr.Zero)
        {
            return false;
        }

        GetWindowThreadProcessId(handle, out var processId);
        try
        {
            using var process = Process.GetProcessById((int)processId);
            return string.Equals(ProcessName.Normalize(process.ProcessName), normalized, StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);
}
