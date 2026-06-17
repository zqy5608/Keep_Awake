namespace KeepAwake;

internal sealed record SessionHistoryEntry(
    string Title,
    DateTimeOffset StartedAt,
    DateTimeOffset EndedAt,
    string Reason)
{
    public TimeSpan Duration => EndedAt - StartedAt;
}

internal sealed class SessionHistory
{
    public List<SessionHistoryEntry> Entries { get; set; } = [];
}
