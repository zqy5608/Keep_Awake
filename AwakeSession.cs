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
        ? $"Trigger：{TriggerName ?? "未命名"}"
        : Kind switch
    {
        AwakeSessionKind.Indefinite => "无限期保持唤醒",
        AwakeSessionKind.Duration => "定时保持唤醒",
        AwakeSessionKind.UntilTime => "保持唤醒直到指定时间",
        AwakeSessionKind.WhileProcessRuns => $"当 {ProcessName} 运行时保持唤醒",
        _ => "保持唤醒"
    };
}
