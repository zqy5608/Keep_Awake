namespace KeepAwake;

internal static class AppDataPath
{
    public const string OverrideEnvironmentVariable = "KEEPAWAKE_APPDATA";

    public static string GetAppDirectory()
    {
        var overrideRoot = Environment.GetEnvironmentVariable(OverrideEnvironmentVariable);
        var root = string.IsNullOrWhiteSpace(overrideRoot)
            ? Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)
            : overrideRoot.Trim();

        return Path.Combine(root, "KeepAwake");
    }
}
