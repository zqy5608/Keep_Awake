using System.Reflection;

namespace KeepAwake;

internal static class AppIcon
{
    private static Icon? _shared;

    // Stable instance for the tray fallback (never disposed by a Form).
    public static Icon Shared => _shared ??= Create();

    // Fresh instance for windows that may dispose their own Icon on close.
    public static Icon Create()
    {
        try
        {
            var assembly = typeof(AppIcon).Assembly;
            var resourceName = Array.Find(
                assembly.GetManifestResourceNames(),
                name => name.EndsWith("KeepAwake.ico", StringComparison.OrdinalIgnoreCase));
            if (resourceName is not null)
            {
                using var stream = assembly.GetManifestResourceStream(resourceName);
                if (stream is not null)
                {
                    using var icon = new Icon(stream);
                    return (Icon)icon.Clone();
                }
            }
        }
        catch
        {
        }

        return SystemIcons.Application;
    }
}
