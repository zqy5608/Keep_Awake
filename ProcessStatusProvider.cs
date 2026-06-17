using System.Diagnostics;
using System.Management;

namespace KeepAwake;

internal interface IProcessStatusProvider
{
    bool IsRunning(string? processName);

    bool HasWindowTitle(string? titleFragment);

    bool HasCommandLine(string? commandLineFragment);

    bool IsServiceRunning(string? serviceName);
}

internal sealed class WindowsProcessStatusProvider : IProcessStatusProvider
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromSeconds(5);
    private IReadOnlyList<string>? _commandLines;
    private DateTimeOffset _commandLinesAt;
    private IReadOnlyList<ServiceInfo>? _runningServices;
    private DateTimeOffset _runningServicesAt;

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

    public bool HasWindowTitle(string? titleFragment)
    {
        if (string.IsNullOrWhiteSpace(titleFragment))
        {
            return false;
        }

        var expected = titleFragment.Trim();
        return Process.GetProcesses().Any(process => Contains(GetMainWindowTitle(process), expected));
    }

    public bool HasCommandLine(string? commandLineFragment)
    {
        if (string.IsNullOrWhiteSpace(commandLineFragment))
        {
            return false;
        }

        var expected = commandLineFragment.Trim();
        return GetCommandLines().Any(commandLine => Contains(commandLine, expected));
    }

    public bool IsServiceRunning(string? serviceName)
    {
        if (string.IsNullOrWhiteSpace(serviceName))
        {
            return false;
        }

        var expected = serviceName.Trim();
        return GetRunningServices().Any(service =>
            Matches(service.Name, expected)
            || Matches(service.DisplayName, expected));
    }

    private IReadOnlyList<string> GetCommandLines()
    {
        if (_commandLines is not null && DateTimeOffset.Now - _commandLinesAt < CacheDuration)
        {
            return _commandLines;
        }

        _commandLines = QueryStrings("SELECT CommandLine FROM Win32_Process", "CommandLine");
        _commandLinesAt = DateTimeOffset.Now;
        return _commandLines;
    }

    private IReadOnlyList<ServiceInfo> GetRunningServices()
    {
        if (_runningServices is not null && DateTimeOffset.Now - _runningServicesAt < CacheDuration)
        {
            return _runningServices;
        }

        _runningServices = QueryServices();
        _runningServicesAt = DateTimeOffset.Now;
        return _runningServices;
    }

    private static string? GetMainWindowTitle(Process process)
    {
        try
        {
            return process.MainWindowTitle;
        }
        catch
        {
            return null;
        }
    }

    private static IReadOnlyList<string> QueryStrings(string query, string propertyName)
    {
        try
        {
            using var searcher = new ManagementObjectSearcher(query);
            using var results = searcher.Get();
            return results
                .Cast<ManagementBaseObject>()
                .Select(result => result[propertyName]?.ToString())
                .Where(static value => !string.IsNullOrWhiteSpace(value))
                .Select(static value => value!)
                .ToList();
        }
        catch
        {
            return [];
        }
    }

    private static IReadOnlyList<ServiceInfo> QueryServices()
    {
        try
        {
            using var searcher = new ManagementObjectSearcher("SELECT Name, DisplayName FROM Win32_Service WHERE State = 'Running'");
            using var results = searcher.Get();
            return results
                .Cast<ManagementBaseObject>()
                .Select(static result => new ServiceInfo(result["Name"]?.ToString(), result["DisplayName"]?.ToString()))
                .ToList();
        }
        catch
        {
            return [];
        }
    }

    private static bool Matches(string? actual, string expected)
    {
        return string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase)
            || Contains(actual, expected);
    }

    private static bool Contains(string? actual, string expected)
    {
        return actual?.Contains(expected, StringComparison.OrdinalIgnoreCase) == true;
    }
}

internal sealed record ServiceInfo(string? Name, string? DisplayName);
