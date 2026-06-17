namespace KeepAwake;

internal sealed class DirectoryActivityMonitor
{
    public string Status { get; private set; } = "未启用";

    public bool IsActive(bool enabled, string? path, int quietSeconds, DateTimeOffset now)
    {
        if (!enabled)
        {
            Status = "未启用";
            return false;
        }

        if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
        {
            Status = "目录不可用";
            return false;
        }

        try
        {
            var latest = Directory.GetLastWriteTimeUtc(path);
            foreach (var file in Directory.EnumerateFiles(path))
            {
                var writeTime = File.GetLastWriteTimeUtc(file);
                if (writeTime > latest)
                {
                    latest = writeTime;
                }
            }

            var age = now.UtcDateTime - latest;
            var active = age <= TimeSpan.FromSeconds(Math.Clamp(quietSeconds, 5, 3600));
            Status = active ? "目录活动中" : "目录空闲";
            return active;
        }
        catch (Exception ex)
        {
            Status = $"目录监控失败：{ex.Message}";
            return false;
        }
    }
}
