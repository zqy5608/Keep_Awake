namespace KeepAwake;

internal interface IFileStatusProvider
{
    bool Exists(string? path);

    bool IsMissing(string? path);

    bool ChangedWithin(string? path, int seconds);
}

internal sealed class WindowsFileStatusProvider : IFileStatusProvider
{
    public bool Exists(string? path)
    {
        var normalized = Normalize(path);
        return normalized is not null && File.Exists(normalized);
    }

    public bool IsMissing(string? path)
    {
        var normalized = Normalize(path);
        return normalized is not null && !File.Exists(normalized);
    }

    public bool ChangedWithin(string? path, int seconds)
    {
        var normalized = Normalize(path);
        if (normalized is null || !File.Exists(normalized))
        {
            return false;
        }

        try
        {
            var age = DateTimeOffset.Now - File.GetLastWriteTime(normalized);
            return age <= TimeSpan.FromSeconds(seconds);
        }
        catch
        {
            return false;
        }
    }

    private static string? Normalize(string? path)
    {
        return string.IsNullOrWhiteSpace(path) ? null : path.Trim();
    }
}
