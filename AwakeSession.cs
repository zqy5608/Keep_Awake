namespace KeepAwake;

internal enum AwakeSessionKind
{
    Indefinite,
    Duration,
    UntilTime,
    WhileProcessRuns
}

internal enum AwakeSessionOrigin
{
    Manual,
    Trigger
}

internal sealed record AwakeSession(
    AwakeSessionKind Kind,
    DateTimeOffset StartedAt,
    DateTimeOffset? EndsAt,
    string? ProcessName,
    bool PreventSystemSleep,
    bool KeepDisplayOn,
    bool LowBatteryProtectionEnabled = true,
    int LowBatteryThresholdPercent = 20,
    AwakeSessionOrigin Origin = AwakeSessionOrigin.Manual,
    string? TriggerName = null)
{
    public string Title => Origin == AwakeSessionOrigin.Trigger
        ? $"{LanguageService.Text("Trigger", "Trigger")}: {TriggerName ?? LanguageService.Text("未命名", "Unnamed")}"
        : Kind switch
        {
            AwakeSessionKind.Indefinite => LanguageService.Text("无限期保持唤醒", "Indefinite keep-awake"),
            AwakeSessionKind.Duration => LanguageService.Text("定时保持唤醒", "Timed keep-awake"),
            AwakeSessionKind.UntilTime => LanguageService.Text("保持唤醒直到指定时间", "Keep awake until a time"),
            AwakeSessionKind.WhileProcessRuns => LanguageService.Text($"当 {ProcessName} 运行时保持唤醒", $"Keep awake while {ProcessName} runs"),
            _ => LanguageService.Text("保持唤醒", "Keep awake")
        };
}
