using System.Diagnostics;

namespace KeepAwake;

internal interface IProcessStatusProvider
{
    bool IsRunning(string? processName);
}

internal sealed class WindowsProcessStatusProvider : IProcessStatusProvider
{
    public bool IsRunning(string? processName)
    {
        var normalized = ProcessName.Normalize(processName);
        if (normalized is null)
        {
            return false;
        }

        try
        {
            return Process.GetProcessesByName(normalized).Length > 0;
        }
        catch
        {
            return false;
        }
    }
}
