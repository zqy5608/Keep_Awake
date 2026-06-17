using System.Diagnostics;

namespace KeepAwake;

internal sealed class AwakeController : IDisposable
{
    private readonly IAwakeStateService _awakeStateService;
    private readonly IPowerStatusProvider _powerStatusProvider;
    private ExecutionState? _lastAppliedState;

    public AwakeController()
        : this(new WindowsAwakeStateService(), new WindowsPowerStatusProvider())
    {
    }

    public AwakeController(IAwakeStateService awakeStateService, IPowerStatusProvider powerStatusProvider)
    {
        _awakeStateService = awakeStateService;
        _powerStatusProvider = powerStatusProvider;
    }

    public AwakeSession? CurrentSession { get; private set; }

    public bool IsKeepingAwake { get; private set; }

    public string StatusTitle { get; private set; } = LanguageService.Text("未激活", "Inactive");

    public string StatusDetails { get; private set; } = LanguageService.Text("选择一种会话模式后即可开始。", "Choose a session mode to start.");

    public bool Use24HourTime { get; set; } = true;

    public void Start(AwakeSession session)
    {
        CurrentSession = session;
        Tick(DateTimeOffset.Now);
    }

    public void Stop(string? details = null)
    {
        CurrentSession = null;
        ReleaseIfNeeded();
        StatusTitle = LanguageService.Text("未激活", "Inactive");
        StatusDetails = details ?? LanguageService.Text("已手动停止。", "Stopped manually.");
    }

    public void SetCurrentDisplayWake(bool keepDisplayOn)
    {
        if (CurrentSession is null)
        {
            return;
        }

        CurrentSession = CurrentSession with { KeepDisplayOn = keepDisplayOn };
        Tick(DateTimeOffset.Now);
    }

    public void Tick(DateTimeOffset now)
    {
        if (CurrentSession is null)
        {
            ReleaseIfNeeded();
            return;
        }

        if (CurrentSession.EndsAt is { } endsAt && now >= endsAt)
        {
            Stop(LanguageService.Text("定时会话已结束。", "Timed session ended."));
            return;
        }

        if (ShouldStopForLowBattery(CurrentSession))
        {
            Stop(LanguageService.Text(
                $"低电量保护已停止会话：电量低于 {CurrentSession.LowBatteryThresholdPercent}%。",
                $"Low-battery protection stopped the session below {CurrentSession.LowBatteryThresholdPercent}%."));
            return;
        }

        var shouldStayAwake = CurrentSession.Kind != AwakeSessionKind.WhileProcessRuns
            || IsProcessRunning(CurrentSession.ProcessName);

        if (shouldStayAwake)
        {
            ApplyAwakeState(CurrentSession);
            StatusTitle = LanguageService.Text("正在保持唤醒", "Keeping awake");
            StatusDetails = BuildActiveDetails(now, CurrentSession);
        }
        else
        {
            ReleaseIfNeeded();
            StatusTitle = LanguageService.Text("等待进程启动", "Waiting for process");
            StatusDetails = LanguageService.Text(
                $"正在监控 {CurrentSession.ProcessName}，进程运行后会自动保持唤醒。",
                $"Monitoring {CurrentSession.ProcessName}; keep-awake starts when it runs.");
        }
    }

    public void Dispose()
    {
        ReleaseIfNeeded();
    }

    private static bool IsProcessRunning(string? processName)
    {
        if (string.IsNullOrWhiteSpace(processName))
        {
            return false;
        }

        try
        {
            return Process.GetProcessesByName(processName).Length > 0;
        }
        catch
        {
            return false;
        }
    }

    private string BuildActiveDetails(DateTimeOffset now, AwakeSession session)
    {
        var started = FormatClockTime(session.StartedAt);
        var prefix = LanguageService.Text($"开始 {started}，模式：{session.Title}", $"Started {started}, mode: {session.Title}");

        if (session.EndsAt is { } endsAt)
        {
            var remaining = endsAt - now;
            if (remaining < TimeSpan.Zero)
            {
                remaining = TimeSpan.Zero;
            }

            return LanguageService.Text($"{prefix}，剩余 {FormatDuration(remaining)}。", $"{prefix}, remaining {FormatDuration(remaining)}.");
        }

        if (session.Kind == AwakeSessionKind.WhileProcessRuns)
        {
            return LanguageService.Text(
                $"{prefix}；{session.ProcessName} 正在运行，系统将保持唤醒。",
                $"{prefix}; {session.ProcessName} is running, so the system will stay awake.");
        }

        return LanguageService.Text($"{prefix}。", $"{prefix}.");
    }

    private string FormatClockTime(DateTimeOffset time)
    {
        return time.ToLocalTime().ToString(Use24HourTime ? "HH:mm:ss" : "h:mm:ss tt");
    }

    private static string FormatDuration(TimeSpan duration)
    {
        if (duration.TotalHours >= 1)
        {
            return LanguageService.Text(
                $"{(int)duration.TotalHours} 小时 {duration.Minutes:D2} 分钟",
                $"{(int)duration.TotalHours}h {duration.Minutes:D2}m");
        }

        return LanguageService.Text(
            $"{duration.Minutes:D2} 分钟 {duration.Seconds:D2} 秒",
            $"{duration.Minutes:D2}m {duration.Seconds:D2}s");
    }

    private void ApplyAwakeState(AwakeSession session)
    {
        var state = ExecutionState.Continuous;

        if (session.PreventSystemSleep)
        {
            state |= ExecutionState.SystemRequired;
        }

        if (session.KeepDisplayOn)
        {
            state |= ExecutionState.DisplayRequired;
        }

        if (_lastAppliedState == state)
        {
            _awakeStateService.Apply(session.PreventSystemSleep, session.KeepDisplayOn);
            IsKeepingAwake = true;
            return;
        }

        _awakeStateService.Apply(session.PreventSystemSleep, session.KeepDisplayOn);
        _lastAppliedState = state;
        IsKeepingAwake = true;
    }

    private bool ShouldStopForLowBattery(AwakeSession session)
    {
        if (!session.LowBatteryProtectionEnabled)
        {
            return false;
        }

        var status = _powerStatusProvider.GetCurrent();
        return status.IsBatteryPresent
            && !status.IsAcConnected
            && status.BatteryPercent is { } percent
            && percent <= session.LowBatteryThresholdPercent;
    }

    private void ReleaseIfNeeded()
    {
        if (!IsKeepingAwake && _lastAppliedState == ExecutionState.Continuous)
        {
            return;
        }

        _awakeStateService.Release();
        _lastAppliedState = ExecutionState.Continuous;
        IsKeepingAwake = false;
    }
}
