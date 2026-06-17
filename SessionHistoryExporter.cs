using System.Text;
using System.Text.Json;

namespace KeepAwake;

internal static class SessionHistoryExporter
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public static string ToJson(SessionHistory history)
    {
        return JsonSerializer.Serialize(history, JsonOptions);
    }

    public static string ToCsv(SessionHistory history)
    {
        var builder = new StringBuilder();
        builder.AppendLine("Title,StartedAt,EndedAt,DurationSeconds,Reason");
        foreach (var entry in history.Entries)
        {
            builder
                .Append(Csv(entry.Title)).Append(',')
                .Append(Csv(entry.StartedAt.ToString("O"))).Append(',')
                .Append(Csv(entry.EndedAt.ToString("O"))).Append(',')
                .Append((int)Math.Round(entry.Duration.TotalSeconds)).Append(',')
                .Append(Csv(entry.Reason))
                .AppendLine();
        }

        return builder.ToString();
    }

    private static string Csv(string value)
    {
        if (!value.Contains('"') && !value.Contains(',') && !value.Contains('\n') && !value.Contains('\r'))
        {
            return value;
        }

        return '"' + value.Replace("\"", "\"\"") + '"';
    }
}
