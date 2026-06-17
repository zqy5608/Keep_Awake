namespace KeepAwake;

internal sealed partial class MainForm
{
    private sealed record LanguageChoice(string Label, string Code)
    {
        public static readonly LanguageChoice[] All =
        [
            new("简体中文", LanguageService.Chinese),
            new("English", LanguageService.English)
        ];

        public static LanguageChoice FromCode(string? code)
        {
            var normalized = LanguageService.Normalize(code);
            return All.First(item => item.Code == normalized);
        }

        public override string ToString() => Label;
    }

    private static string T(string chinese, string english)
    {
        return LanguageService.Text(chinese, english);
    }
}
