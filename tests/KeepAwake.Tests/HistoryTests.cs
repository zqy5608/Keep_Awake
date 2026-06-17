using KeepAwake;

using static TestAssert;

internal static class HistoryTests
{
    public static void SessionHistoryExportsCsvAndJson()
    {
        var started = new DateTimeOffset(2026, 6, 17, 10, 0, 0, TimeSpan.Zero);
        var history = new SessionHistory
        {
            Entries =
            [
                new SessionHistoryEntry("Timed, session", started, started.AddMinutes(2), "Done \"ok\"")
            ]
        };

        var csv = SessionHistoryExporter.ToCsv(history);
        var json = SessionHistoryExporter.ToJson(history);

        True(csv.Contains("\"Timed, session\"", StringComparison.Ordinal), "CSV should quote comma values");
        True(csv.Contains("\"Done \"\"ok\"\"\"", StringComparison.Ordinal), "CSV should escape quotes");
        True(csv.Contains(",120,", StringComparison.Ordinal), "CSV should include duration seconds");
        True(json.Contains("Timed, session", StringComparison.Ordinal), "JSON should include history entries");
    }
}
