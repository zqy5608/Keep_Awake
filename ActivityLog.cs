namespace KeepAwake;

internal sealed class ActivityLog
{
    private readonly Queue<string> _entries = new();

    public void Add(string message)
    {
        _entries.Enqueue($"{DateTime.Now:HH:mm:ss} {message}");
        while (_entries.Count > 100)
        {
            _entries.Dequeue();
        }
    }

    public string ToDisplayText()
    {
        return _entries.Count == 0
            ? "No events yet."
            : string.Join(Environment.NewLine, _entries.Reverse());
    }
}
