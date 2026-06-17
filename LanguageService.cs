namespace KeepAwake;

internal static class LanguageService
{
    public const string Chinese = "zh-CN";
    public const string English = "en-US";

    public static string CurrentCode { get; set; } = Chinese;

    public static string Normalize(string? code)
    {
        return string.Equals(code, English, StringComparison.OrdinalIgnoreCase)
            ? English
            : Chinese;
    }

    public static string Text(string chinese, string english)
    {
        return CurrentCode == English ? english : chinese;
    }
}
