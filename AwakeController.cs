using System.Diagnostics;

namespace KeepAwake;

internal sealed class AwakeController : IDisposable
{
    private ExecutionState? _lastAppliedState;

    public AwakeSession? CurrentSession { get; private set; }

    public bool IsKeepingAwake { get; private set; }

    public string StatusTitle { get; private set; } = "未激活";

    public string StatusDetails { get; private set; } = "选择一种会话模式后即可开始。";

    public void Start(AwakeSession session)
    {
        CurrentSession = session;
        Tick(DateTimeOffset.Now);
    }

    public void Stop(string details = "已手动停止。")
    {
        CurrentSession = null;
        ReleaseIfNeeded();
        StatusTitle = "未激活";
        StatusDetails = details;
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
            Stop("定时会话已结束。");
            return;
        }

        var shouldStayAwake = CurrentSession.Kind != AwakeSessionKind.WhileProcessRuns
            || IsProcessRunning(CurrentSession.ProcessName);

        if (shouldStayAwake)
        {
            ApplyAwakeState(CurrentSession);
            StatusTitle = "正在保持唤醒";
            StatusDetails = BuildActiveDetails(now, CurrentSession);
        }
        else
        {
            ReleaseIfNeeded();
            StatusTitle = "等待进程启动";
            StatusDetails = $"正在监控 {CurrentSession.ProcessName}，进程运行后会自动保持唤醒。";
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

    private static string BuildActiveDetails(DateTimeOffset now, AwakeSession session)
    {
        if (session.EndsAt is { } endsAt)
        {
            var remaining = endsAt - now;
            if (remaining < TimeSpan.Zero)
            {
                remaining = TimeSpan.Zero;
            }

            return $"剩余 {FormatDuration(remaining)}，模式：{session.Title}。";
        }

        if (session.Kind == AwakeSessionKind.WhileProcessRuns)
        {
            return $"{session.ProcessName} 正在运行，系统将保持唤醒。";
        }

        return $"模式：{session.Title}。";
    }

    private static string FormatDuration(TimeSpan duration)
    {
        if (duration.TotalHours >= 1)
        {
            return $"{(int)duration.TotalHours} 小时 {duration.Minutes:D2} 分钟";
        }

        return $"{duration.Minutes:D2} 分钟 {duration.Seconds:D2} 秒";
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
            NativeAwakeApi.Apply(session.PreventSystemSleep, session.KeepDisplayOn);
            IsKeepingAwake = true;
            return;
        }

        NativeAwakeApi.Apply(session.PreventSystemSleep, session.KeepDisplayOn);
        _lastAppliedState = state;
        IsKeepingAwake = true;
    }

    private void ReleaseIfNeeded()
    {
        if (!IsKeepingAwake && _lastAppliedState == ExecutionState.Continuous)
        {
            return;
        }

        NativeAwakeApi.Release();
        _lastAppliedState = ExecutionState.Continuous;
        IsKeepingAwake = false;
    }
}
