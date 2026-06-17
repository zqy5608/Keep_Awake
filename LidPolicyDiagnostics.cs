using System.Diagnostics;
using System.Text.RegularExpressions;

namespace KeepAwake;

internal sealed class LidPolicyDiagnostics
{
    private const string ButtonSubgroupGuid = "4f971e89-eebd-4455-a8de-9e59040e7347";
    private const string LidActionGuid = "5ca83367-6e45-459f-a27b-476b1d01c936";

    public LidPolicyDiagnostic GetCurrent()
    {
        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "powercfg",
                Arguments = $"/query SCHEME_CURRENT {ButtonSubgroupGuid} {LidActionGuid}",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using var process = Process.Start(startInfo);
            if (process is null)
            {
                return LidPolicyDiagnostic.Unavailable("powercfg could not be started.");
            }

            var output = process.StandardOutput.ReadToEnd();
            var error = process.StandardError.ReadToEnd();
            process.WaitForExit();
            return ParsePowerCfgOutput(output, error, process.ExitCode);
        }
        catch (Exception ex)
        {
            return LidPolicyDiagnostic.Unavailable(ex.Message);
        }
    }

    internal static LidPolicyDiagnostic ParsePowerCfgOutput(string output, string error = "", int exitCode = 0)
    {
        if (exitCode != 0)
        {
            return LidPolicyDiagnostic.Unavailable(string.IsNullOrWhiteSpace(error) ? $"powercfg exited with {exitCode}." : error.Trim());
        }

        var ac = FindIndex(output, "AC");
        var dc = FindIndex(output, "DC");
        return ac is null && dc is null
            ? LidPolicyDiagnostic.Unavailable(LanguageService.Text("未检测到合盖电源策略。", "No lid-close power policy was detected."))
            : new LidPolicyDiagnostic(ac, dc, string.Empty);
    }

    private static int? FindIndex(string output, string powerKind)
    {
        var match = Regex.Match(output, $@"Current\s+{powerKind}\s+Power\s+Setting\s+Index:\s*0x([0-9a-fA-F]+)", RegexOptions.IgnoreCase);
        return match.Success ? Convert.ToInt32(match.Groups[1].Value, 16) : null;
    }
}

internal sealed record LidPolicyDiagnostic(int? AcAction, int? DcAction, string Message)
{
    public bool IsAvailable => AcAction is not null || DcAction is not null;

    public static LidPolicyDiagnostic Unavailable(string message)
    {
        return new LidPolicyDiagnostic(null, null, message);
    }

    public string ToDisplayText()
    {
        if (!IsAvailable)
        {
            return LanguageService.Text(
                $"合盖策略：不可用。{Message} Windows 或当前设备可能未暴露合盖电源项。",
                $"Lid policy: unavailable. {Message} Windows or this device may not expose lid power settings.");
        }

        return LanguageService.Text(
            $"合盖策略：接入电源={Format(AcAction)}，电池供电={Format(DcAction)}。保持唤醒不会强行绕过厂商或系统合盖睡眠限制。",
            $"Lid policy: AC={Format(AcAction)}, battery={Format(DcAction)}. Keep Awake does not bypass vendor or system lid-sleep limits.");
    }

    private static string Format(int? action)
    {
        return action switch
        {
            0 => LanguageService.Text("不执行操作", "Do nothing"),
            1 => LanguageService.Text("睡眠", "Sleep"),
            2 => LanguageService.Text("休眠", "Hibernate"),
            3 => LanguageService.Text("关机", "Shut down"),
            null => "n/a",
            _ => LanguageService.Text($"未知({action})", $"Unknown({action})")
        };
    }
}
