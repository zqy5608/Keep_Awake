namespace KeepAwake;

internal interface ITimeStatusProvider
{
    bool IsIdleForAtLeast(int minutes);

    bool IsInTimeWindow(string? window);
}

internal sealed class WindowsTimeStatusProvider : ITimeStatusProvider
{
    private readonly UserIdleService _userIdleService = new();

    public bool IsIdleForAtLeast(int minutes)
    {
        return _userIdleService.GetIdleTime() >= TimeSpan.FromMinutes(minutes);
    }

    public bool IsInTimeWindow(string? window)
    {
        return TimeWindowMatcher.IsActive(TimeOnly.FromDateTime(DateTime.Now), window);
    }
}

internal static class TimeWindowMatcher
{
    public static bool IsActive(TimeOnly now, string? window)
    {
        if (string.IsNullOrWhiteSpace(window))
        {
            return false;
        }

        var parts = window.Split('-', 2, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2 || !TimeOnly.TryParse(parts[0], out var start) || !TimeOnly.TryParse(parts[1], out var end))
        {
            return false;
        }

        return start <= end
            ? now >= start && now <= end
            : now >= start || now <= end;
    }
}
