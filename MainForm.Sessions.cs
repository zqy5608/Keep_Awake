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
            MessageBox.Show(this, ex.Message, "无法开始会话", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
        ShowNotification("Keep Awake", $"{session.Title} 已开始。");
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
        StartSession(CreateSession(AwakeSessionKind.Duration, DateTimeOffset.Now.AddMinutes(minutes), null));
    }

    private AwakeSession? BuildSession()
    {
        if (!_preventSleepCheckBox.Checked && !_keepDisplayCheckBox.Checked)
        {
            MessageBox.Show(this, "至少需要选择一个保持唤醒选项。", "无法开始会话", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show(this, "请先选择一个正在运行的进程。", "无法开始会话", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

    private void ApplySettingsToControls()
    {
        _preventSleepCheckBox.Checked = _settings.PreventSystemSleep;
        _keepDisplayCheckBox.Checked = _settings.KeepDisplayOn;
        _closeToTrayCheckBox.Checked = _settings.CloseToTray;
        _lowBatteryProtectionCheckBox.Checked = _settings.LowBatteryProtectionEnabled;
        _hotKeyEnabledCheckBox.Checked = _settings.HotKeyEnabled;
        _launchAtLoginCheckBox.Checked = _settings.LaunchAtLogin;
        _notificationsEnabledCheckBox.Checked = _settings.NotificationsEnabled;
        _lowBatteryThreshold.Value = Math.Clamp(
            _settings.LowBatteryThresholdPercent,
            (int)_lowBatteryThreshold.Minimum,
            (int)_lowBatteryThreshold.Maximum);
        ApplyTriggerSettingsToControls();
        ApplyAdvancedSettingsToControls();
    }

    private void SaveSettingsFromControls()
    {
        _settings.PreventSystemSleep = _preventSleepCheckBox.Checked;
        _settings.KeepDisplayOn = _keepDisplayCheckBox.Checked;
        _settings.CloseToTray = _closeToTrayCheckBox.Checked;
        _settings.LowBatteryProtectionEnabled = _lowBatteryProtectionCheckBox.Checked;
        _settings.LowBatteryThresholdPercent = (int)_lowBatteryThreshold.Value;
        _settings.HotKeyEnabled = _hotKeyEnabledCheckBox.Checked;
        _settings.LaunchAtLogin = _launchAtLoginCheckBox.Checked;
        _settings.NotificationsEnabled = _notificationsEnabledCheckBox.Checked;
        SaveTriggerSettingsFromControls();
        SaveAdvancedSettingsFromControls();
        _settingsStore.Save(_settings);
        StartupManager.SetEnabled(_settings.LaunchAtLogin);
    }

    private void ApplyAdvancedSettingsToControls()
    {
        _driveAliveEnabledCheckBox.Checked = _settings.DriveAliveEnabled;
        _driveAliveInterval.Value = Math.Clamp(
            _settings.DriveAliveIntervalSeconds,
            (int)_driveAliveInterval.Minimum,
            (int)_driveAliveInterval.Maximum);

        var driveRoot = _settings.DriveAliveRoot;
        if (!string.IsNullOrWhiteSpace(driveRoot) && _driveAliveComboBox.Items.Contains(driveRoot))
        {
            _driveAliveComboBox.SelectedItem = driveRoot;
        }
        else if (_driveAliveComboBox.Items.Count > 0)
        {
            _driveAliveComboBox.SelectedIndex = 0;
        }

        _directoryActivityEnabledCheckBox.Checked = _settings.DirectoryActivityEnabled;
        _directoryActivityPathTextBox.Text = _settings.DirectoryActivityPath ?? string.Empty;
        _directoryQuietSeconds.Value = Math.Clamp(
            _settings.DirectoryActivityQuietSeconds,
            (int)_directoryQuietSeconds.Minimum,
            (int)_directoryQuietSeconds.Maximum);
    }

    private void SaveAdvancedSettingsFromControls()
    {
        _settings.DriveAliveEnabled = _driveAliveEnabledCheckBox.Checked;
        _settings.DriveAliveRoot = _driveAliveComboBox.SelectedItem as string;
        _settings.DriveAliveIntervalSeconds = (int)_driveAliveInterval.Value;
        _settings.DirectoryActivityEnabled = _directoryActivityEnabledCheckBox.Checked;
        _settings.DirectoryActivityPath = _directoryActivityPathTextBox.Text;
        _settings.DirectoryActivityQuietSeconds = (int)_directoryQuietSeconds.Value;
    }

    private void ApplyTriggerSettingsToControls()
    {
        var trigger = _settings.Triggers.FirstOrDefault() ?? new TriggerRule();
        var condition = trigger.Conditions.FirstOrDefault() ?? new TriggerCondition();
        var choice = TriggerConditionChoice.All.FirstOrDefault(item => item.Kind == condition.Kind)
            ?? TriggerConditionChoice.All[0];

        _settings.TriggersEnabled = _settings.TriggersEnabled && trigger.IsEnabled;
        _triggersEnabledCheckBox.Checked = _settings.TriggersEnabled;
        _triggerConditionComboBox.SelectedItem = choice;
        _triggerProcessTextBox.Text = condition.TextValue ?? string.Empty;
        _triggerBatteryThreshold.Value = Math.Clamp(
            condition.ThresholdPercent,
            (int)_triggerBatteryThreshold.Minimum,
            (int)_triggerBatteryThreshold.Maximum);
        UpdateTriggerInputState();
    }

    private void SaveTriggerSettingsFromControls()
    {
        var rule = BuildTriggerRuleFromControls();
        _settings.TriggersEnabled = _triggersEnabledCheckBox.Checked;
        _settings.Triggers = [rule];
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
        _statusDot.BackColor = _controller.CurrentSession is null
            ? Color.FromArgb(130, 130, 130)
            : _controller.IsKeepingAwake
                ? Color.FromArgb(36, 145, 85)
                : Color.FromArgb(217, 132, 0);

        _startButton.Enabled = true;
        _stopButton.Enabled = _controller.CurrentSession is not null;
        _notifyIcon.Text = _controller.IsKeepingAwake ? "Keep Awake - 正在保持唤醒" : "Keep Awake";
    }

    private void StopSession(string details = "已手动停止。")
    {
        var title = _controller.CurrentSession?.Title;
        _controller.Stop(details);
        UpdateStatus();

        if (title is not null)
        {
            _activityLog.Add($"{title} stopped");
            ShowNotification("Keep Awake", $"{title} 已停止。");
        }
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
