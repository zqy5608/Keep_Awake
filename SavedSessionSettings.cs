namespace KeepAwake;

internal sealed class SavedSessionSettings
{
    public AwakeSessionKind Kind { get; set; } = AwakeSessionKind.Indefinite;

    public int? RemainingSeconds { get; set; }

    public DateTimeOffset? EndsAt { get; set; }

    public string? ProcessName { get; set; }

    public bool PreventSystemSleep { get; set; } = true;

    public bool KeepDisplayOn { get; set; } = true;

    public bool LowBatteryProtectionEnabled { get; set; } = true;

    public int LowBatteryThresholdPercent { get; set; } = 20;

    public static SavedSessionSettings? FromActiveManualSession(AwakeSession? session, DateTimeOffset now)
    {
        if (session is null || session.Origin != AwakeSessionOrigin.Manual)
        {
            return null;
        }

        var remaining = session.EndsAt is { } endsAt
            ? (int)Math.Ceiling((endsAt - now).TotalSeconds)
            : (int?)null;

        if (session.Kind == AwakeSessionKind.Duration && remaining is null or <= 0)
        {
            return null;
        }

        return new SavedSessionSettings
        {
            Kind = session.Kind,
            RemainingSeconds = session.Kind == AwakeSessionKind.Duration ? remaining : null,
            EndsAt = session.Kind == AwakeSessionKind.UntilTime ? session.EndsAt : null,
            ProcessName = session.ProcessName,
            PreventSystemSleep = session.PreventSystemSleep,
            KeepDisplayOn = session.KeepDisplayOn,
            LowBatteryProtectionEnabled = session.LowBatteryProtectionEnabled,
            LowBatteryThresholdPercent = session.LowBatteryThresholdPercent
        };
    }

    public AwakeSession? ToSession(DateTimeOffset now)
    {
        var endsAt = ResolveEndsAt(now);
        if (Kind is AwakeSessionKind.Duration or AwakeSessionKind.UntilTime && endsAt is null)
        {
            return null;
        }

        if (Kind == AwakeSessionKind.WhileProcessRuns && string.IsNullOrWhiteSpace(ProcessName))
        {
            return null;
        }

        return new AwakeSession(
            Kind,
            now,
            endsAt,
            ProcessName,
            PreventSystemSleep,
            KeepDisplayOn,
            LowBatteryProtectionEnabled,
            Math.Clamp(LowBatteryThresholdPercent, 1, 100));
    }

    private DateTimeOffset? ResolveEndsAt(DateTimeOffset now)
    {
        if (Kind == AwakeSessionKind.Duration)
        {
            return RemainingSeconds is > 0
                ? now.AddSeconds(RemainingSeconds.Value)
                : null;
        }

        if (Kind == AwakeSessionKind.UntilTime)
        {
            return EndsAt > now ? EndsAt : null;
        }

        return null;
    }
}
