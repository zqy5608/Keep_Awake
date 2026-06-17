namespace KeepAwake;

internal sealed class DriveAliveService
{
    private DateTimeOffset _nextRun = DateTimeOffset.MinValue;

    public string Status { get; private set; } = LanguageService.Text("未启用", "Disabled");

    public string? Tick(bool enabled, string? rootPath, int intervalSeconds, DateTimeOffset now)
    {
        if (!enabled)
        {
            Status = LanguageService.Text("未启用", "Disabled");
            return null;
        }

        if (now < _nextRun)
        {
            return null;
        }

        _nextRun = now.AddSeconds(Math.Clamp(intervalSeconds, 15, 3600));
        if (string.IsNullOrWhiteSpace(rootPath) || !Directory.Exists(rootPath))
        {
            Status = LanguageService.Text("Drive Alive 路径不可用", "Drive Alive path is unavailable");
            return Status;
        }

        try
        {
            _ = Directory.GetLastWriteTimeUtc(rootPath);
            Status = LanguageService.Text($"Drive Alive 已访问 {rootPath}", $"Drive Alive touched {rootPath}");
            return Status;
        }
        catch (Exception ex)
        {
            Status = LanguageService.Text($"Drive Alive 失败：{ex.Message}", $"Drive Alive failed: {ex.Message}");
            return Status;
        }
    }
}
