using KeepAwake;

using static TestAssert;

internal static class LocalControlTests
{
    public static void LocalControlParsesDurationCommand()
    {
        var ok = LocalControlCommandParser.TryParse(
            "start --duration 2h",
            out var command,
            out var error);

        True(ok, $"duration command should parse: {error}");
        True(command is not null, "duration command should not be null");
        True(command?.Action == LocalControlAction.StartDuration, "duration action should be selected");
        True(command!.DurationMinutes == 120, "2h should parse to 120 minutes");
    }

    public static void LocalControlParsesQuotedProcessCommand()
    {
        var ok = LocalControlCommandParser.TryParse(
            "start --while-process \"ffmpeg worker\"",
            out var command,
            out var error);

        True(ok, $"process command should parse: {error}");
        True(command is not null, "process command should not be null");
        True(command?.Action == LocalControlAction.StartProcess, "process action should be selected");
        True(command!.ProcessName == "ffmpeg worker", "quoted process name should be preserved");
    }

    public static void SavedDurationSessionRestoresRemainingTime()
    {
        var now = DateTimeOffset.Now;
        var session = new AwakeSession(
            AwakeSessionKind.Duration,
            now.AddMinutes(-5),
            now.AddSeconds(90),
            null,
            true,
            false);

        var saved = SavedSessionSettings.FromActiveManualSession(session, now);
        var restored = saved?.ToSession(now.AddMinutes(10));

        True(saved is not null, "active manual duration session should be saved");
        True(restored is not null, "saved duration session should restore");
        True(restored!.EndsAt is not null, "restored duration should have an end time");
        var restoredEndsAt = restored.EndsAt!.Value;
        True((int)Math.Round((restoredEndsAt - now.AddMinutes(10)).TotalSeconds) == 90, "remaining time should be restored");
        True(!restored.KeepDisplayOn, "session behavior should be preserved");
    }

    public static void TriggerSessionIsNotSavedForStartupRestore()
    {
        var session = new AwakeSession(
            AwakeSessionKind.Indefinite,
            DateTimeOffset.Now,
            null,
            null,
            true,
            true,
            Origin: AwakeSessionOrigin.Trigger,
            TriggerName: "AC power");

        var saved = SavedSessionSettings.FromActiveManualSession(session, DateTimeOffset.Now);

        True(saved is null, "trigger sessions should not be saved as manual startup sessions");
    }
}
