namespace KeepAwake;

internal sealed class DriveAliveService
{
    private DateTimeOffset _nextRun = DateTimeOffset.MinValue;

    public string Status { get; private set; } = "未启用";

    public string? Tick(bool enabled, string? rootPath, int intervalSeconds, DateTimeOffset now)
    {
        if (!enabled)
        {
            Status = "未启用";
            return null;
        }

        if (now < _nextRun)
        {
            return null;
        }

        _nextRun = now.AddSeconds(Math.Clamp(intervalSeconds, 15, 3600));
        if (string.IsNullOrWhiteSpace(rootPath) || !Directory.Exists(rootPath))
        {
            Status = "Drive Alive 路径不可用";
            return Status;
        }

        try
        {
            _ = Directory.GetLastWriteTimeUtc(rootPath);
            Status = $"Drive Alive 已访问 {rootPath}";
            return Status;
        }
        catch (Exception ex)
        {
            Status = $"Drive Alive 失败：{ex.Message}";
            return Status;
        }
    }
}
