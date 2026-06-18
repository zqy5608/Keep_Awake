using System.Diagnostics;

namespace KeepAwake;

internal sealed partial class MainForm
{
    private void StartSession()
    {
        try
        {
            StartSession(BuildSession());
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, T("无法开始会话", "Cannot start session"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void StartSession(AwakeSession? session)
    {
        if (session is null)
        {
            return;
        }

        _controller.Start(session);
        _activityLog.Add($"{session.Title} started");
        UpdateStatus();
        ShowNotification("Keep Awake", T($"{session.Title} 已开始。", $"{session.Title} started."));
    }

    private void StartIndefiniteSession()
    {
        _indefiniteRadio.Checked = true;
        StartSession(CreateSession(AwakeSessionKind.Indefinite, null, null));
    }

    private void StartDurationSession(int minutes)
    {
        _durationRadio.Checked = true;
        _durationMinutes.Value = Math.Clamp(minutes, (int)_durationMinutes.Minimum, (int)_durationMinutes.Maximum);
        StartSession(CreateSession(AwakeSessionKind.Duration, DateTimeOffset.Now.AddMinutes((double)_durationMinutes.Value), null));
    }

    private AwakeSession? BuildSession()
    {
        if (!_preventSleepCheckBox.Checked && !_keepDisplayCheckBox.Checked)
        {
            MessageBox.Show(this, T("至少需要选择一个保持唤醒选项。", "Select at least one keep-awake option."), T("无法开始会话", "Cannot start session"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }

        var now = DateTimeOffset.Now;

        if (_durationRadio.Checked)
        {
            return CreateSession(AwakeSessionKind.Duration, now.AddMinutes((double)_durationMinutes.Value), null);
        }

        if (_untilTimeRadio.Checked)
        {
            var target = DateTime.Today
                .AddHours(_untilTimePicker.Value.Hour)
                .AddMinutes(_untilTimePicker.Value.Minute);
            if (target <= DateTime.Now)
            {
                target = target.AddDays(1);
            }

            return CreateSession(AwakeSessionKind.UntilTime, new DateTimeOffset(target), null);
        }

        if (_processRadio.Checked)
        {
            if (_processComboBox.SelectedItem is not ProcessChoice process)
            {
                MessageBox.Show(this, T("请先选择一个正在运行的进程。", "Choose a running process first."), T("无法开始会话", "Cannot start session"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            return CreateSession(AwakeSessionKind.WhileProcessRuns, null, process.ProcessName);
        }

        return CreateSession(AwakeSessionKind.Indefinite, null, null);
    }

    private AwakeSession CreateSession(AwakeSessionKind kind, DateTimeOffset? endsAt, string? processName)
    {
        var now = DateTimeOffset.Now;
        return new AwakeSession(
            kind,
            now,
            endsAt,
            processName,
            _preventSleepCheckBox.Checked,
            _keepDisplayCheckBox.Checked,
            _lowBatteryProtectionCheckBox.Checked,
            (int)_lowBatteryThreshold.Value);
    }

    private void RefreshProcessList()
    {
        var selectedProcessName = (_processComboBox.SelectedItem as ProcessChoice)?.ProcessName;
        var processes = Process.GetProcesses()
            .Select(ProcessChoice.TryCreate)
            .Where(static choice => choice is not null)
            .Select(static choice => choice!)
            .GroupBy(static choice => choice.ProcessName, StringComparer.OrdinalIgnoreCase)
            .Select(static group => new ProcessChoice(group.Key, $"{group.Key} ({group.Count()})"))
            .OrderBy(static choice => choice.ProcessName, StringComparer.OrdinalIgnoreCase)
            .ToList();

        _processComboBox.Items.Clear();
        foreach (var process in processes)
        {
            _processComboBox.Items.Add(process);
        }

        var selected = processes.FirstOrDefault(process => string.Equals(process.ProcessName, selectedProcessName, StringComparison.OrdinalIgnoreCase))
            ?? processes.FirstOrDefault(process => process.ProcessName.Equals("devenv", StringComparison.OrdinalIgnoreCase))
            ?? processes.FirstOrDefault(process => process.ProcessName.Equals("Code", StringComparison.OrdinalIgnoreCase))
            ?? processes.FirstOrDefault();

        if (selected is not null)
        {
            _processComboBox.SelectedItem = _processComboBox.Items
                .Cast<ProcessChoice>()
                .First(process => process.ProcessName.Equals(selected.ProcessName, StringComparison.OrdinalIgnoreCase));
        }
    }

    private void UpdateStatus()
    {
        _statusTitle.Text = _controller.StatusTitle;
        _statusDetails.Text = _controller.StatusDetails;
        var palette = ThemeService.Current;
        _statusDot.StatusColor = _controller.CurrentSession is null
            ? palette.StatusIdle
            : _controller.IsKeepingAwake
                ? palette.StatusActive
                : palette.StatusWarn;

        _startButton.Enabled = true;
        _stopButton.Enabled = _controller.CurrentSession is not null;
        _notifyIcon.Text = BuildTrayText(DateTimeOffset.Now);
    }

    private string BuildTrayText(DateTimeOffset now)
    {
        if (_controller.CurrentSession is not { } session)
        {
            return "Keep Awake";
        }

        var text = session.EndsAt is { } endsAt
            ? T($"Keep Awake - 剩余 {FormatTrayDuration(endsAt - now)}", $"Keep Awake - {FormatTrayDuration(endsAt - now)} left")
            : _controller.IsKeepingAwake
                ? T("Keep Awake - 正在保持唤醒", "Keep Awake - active")
                : T("Keep Awake - 等待中", "Keep Awake - waiting");

        return text.Length <= 63 ? text : text[..60] + "...";
    }

    private static string FormatTrayDuration(TimeSpan duration)
    {
        if (duration < TimeSpan.Zero)
        {
            duration = TimeSpan.Zero;
        }

        return duration.TotalHours >= 1
            ? $"{(int)duration.TotalHours}h {duration.Minutes:D2}m"
            : $"{duration.Minutes:D2}m {duration.Seconds:D2}s";
    }

    private void StopSession(string? details = null)
    {
        var session = _controller.CurrentSession;
        var title = session?.Title;
        _controller.Stop(details);
        UpdateStatus();

        if (session is not null)
        {
            _historyTracker.Record(session, DateTimeOffset.Now, details ?? T("已手动停止。", "Stopped manually."));
            _activityLog.Add($"{title} stopped");
            ShowNotification("Keep Awake", T($"{title} 已停止。", $"{title} stopped."));
        }
    }

    private void RecordTickEndedSession(AwakeSession? sessionBeforeTick)
    {
        if (sessionBeforeTick is null || _controller.CurrentSession is not null)
        {
            return;
        }

        _historyTracker.Record(sessionBeforeTick, DateTimeOffset.Now, _controller.StatusDetails);
        _activityLog.Add($"{sessionBeforeTick.Title} ended automatically");
        ShowNotification("Keep Awake", T($"{sessionBeforeTick.Title} 已结束。", $"{sessionBeforeTick.Title} ended."));
    }

    private sealed record ProcessChoice(string ProcessName, string DisplayName)
    {
        public override string ToString() => DisplayName;

        public static ProcessChoice? TryCreate(Process process)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(process.ProcessName))
                {
                    return null;
                }

                return new ProcessChoice(process.ProcessName, process.ProcessName);
            }
            catch
            {
                return null;
            }
        }
    }
}
