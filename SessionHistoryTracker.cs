namespace KeepAwake;

internal sealed class SessionHistoryTracker(SessionHistoryStore store)
{
    private readonly SessionHistory _history = store.Load();

    public void Record(AwakeSession session, DateTimeOffset endedAt, string reason)
    {
        _history.Entries.Add(new SessionHistoryEntry(session.Title, session.StartedAt, endedAt, reason));
        if (_history.Entries.Count > 500)
        {
            _history.Entries.RemoveRange(0, _history.Entries.Count - 500);
        }

        store.Save(_history);
    }

    public string BuildSummary()
    {
        var today = DateTimeOffset.Now.Date;
        var todayDuration = _history.Entries
            .Where(entry => entry.StartedAt.LocalDateTime.Date == today)
            .Aggregate(TimeSpan.Zero, static (sum, entry) => sum + entry.Duration);

        var recent = _history.Entries
            .OrderByDescending(static entry => entry.EndedAt)
            .Take(8)
            .Select(static entry => $"{entry.EndedAt:MM-dd HH:mm} {entry.Title} {FormatDuration(entry.Duration)} {entry.Reason}");

        return $"Today: {FormatDuration(todayDuration)}{Environment.NewLine}"
            + $"Total sessions: {_history.Entries.Count}{Environment.NewLine}"
            + string.Join(Environment.NewLine, recent);
    }

    private static string FormatDuration(TimeSpan duration)
    {
        return duration.TotalHours >= 1
            ? $"{(int)duration.TotalHours}h {duration.Minutes:D2}m"
            : $"{duration.Minutes:D2}m {duration.Seconds:D2}s";
    }
}
