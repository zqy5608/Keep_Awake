using KeepAwake;

using static TestAssert;

internal static class LidPolicyDiagnosticsTests
{
    public static void LidPolicyDiagnosticsParsesPowerCfgOutput()
    {
        var previousLanguage = LanguageService.CurrentCode;
        const string output = """
            Current AC Power Setting Index: 0x00000000
            Current DC Power Setting Index: 0x00000001
            """;

        try
        {
            LanguageService.CurrentCode = LanguageService.English;
            var diagnostic = LidPolicyDiagnostics.ParsePowerCfgOutput(output);

            True(diagnostic.IsAvailable, "lid policy should be available when AC or DC values are present");
            True(diagnostic.AcAction == 0, "AC lid action should parse from hex");
            True(diagnostic.DcAction == 1, "DC lid action should parse from hex");
            True(diagnostic.ToDisplayText().Contains("Do nothing", StringComparison.Ordinal), "display text should name action 0");
        }
        finally
        {
            LanguageService.CurrentCode = previousLanguage;
        }
    }

    public static void LidPolicyDiagnosticsHandlesMissingSetting()
    {
        var diagnostic = LidPolicyDiagnostics.ParsePowerCfgOutput("Power Scheme GUID: 381b4222-f694-41f0-9685-ff5bb260df2e");

        True(!diagnostic.IsAvailable, "missing lid action lines should be treated as unavailable");
    }
}
