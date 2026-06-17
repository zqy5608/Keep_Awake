namespace KeepAwake;

internal interface IStorageStatusProvider
{
    bool IsDriveMounted(string? rootOrLetter);
}

internal sealed class WindowsStorageStatusProvider : IStorageStatusProvider
{
    public bool IsDriveMounted(string? rootOrLetter)
    {
        var expected = NormalizeRoot(rootOrLetter);
        if (expected is null)
        {
            return false;
        }

        return DriveInfo.GetDrives().Any(drive =>
            drive.IsReady
            && string.Equals(NormalizeRoot(drive.Name), expected, StringComparison.OrdinalIgnoreCase));
    }

    private static string? NormalizeRoot(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
        if (trimmed.Length == 1 && char.IsLetter(trimmed[0]))
        {
            trimmed += ":";
        }

        if (trimmed.Length == 2 && trimmed[1] == ':')
        {
            trimmed += Path.DirectorySeparatorChar;
        }

        try
        {
            var root = Path.GetPathRoot(trimmed);
            return string.IsNullOrWhiteSpace(root) ? null : root.TrimEnd('\\', '/').ToUpperInvariant();
        }
        catch
        {
            return null;
        }
    }
}
