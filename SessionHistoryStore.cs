using System.Text.Json;

namespace KeepAwake;

internal sealed class SessionHistoryStore(string filePath)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public static SessionHistoryStore CreateDefault()
    {
        var directory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "KeepAwake");
        return new SessionHistoryStore(Path.Combine(directory, "history.json"));
    }

    public SessionHistory Load()
    {
        try
        {
            if (!File.Exists(filePath))
            {
                return new SessionHistory();
            }

            return JsonSerializer.Deserialize<SessionHistory>(File.ReadAllText(filePath), JsonOptions)
                ?? new SessionHistory();
        }
        catch
        {
            return new SessionHistory();
        }
    }

    public void Save(SessionHistory history)
    {
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(filePath, JsonSerializer.Serialize(history, JsonOptions));
    }
}
