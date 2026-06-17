namespace KeepAwake;

internal sealed class DirectoryActivityMonitor
{
    public string Status { get; private set; } = LanguageService.Text("未启用", "Disabled");

    public bool IsActive(bool enabled, string? path, int quietSeconds, DateTimeOffset now)
    {
        if (!enabled)
        {
            Status = LanguageService.Text("未启用", "Disabled");
            return false;
        }

        if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
        {
            Status = LanguageService.Text("目录不可用", "Directory unavailable");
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
            Status = active ? LanguageService.Text("目录活动中", "Directory active") : LanguageService.Text("目录空闲", "Directory idle");
            return active;
        }
        catch (Exception ex)
        {
            Status = LanguageService.Text($"目录监控失败：{ex.Message}", $"Directory monitor failed: {ex.Message}");
            return false;
        }
    }
}
