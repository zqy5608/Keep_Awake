namespace KeepAwake;

internal sealed partial class MainForm
{
    private void ApplySettingsToControls()
    {
        _preventSleepCheckBox.Checked = _settings.PreventSystemSleep;
        _keepDisplayCheckBox.Checked = _settings.KeepDisplayOn;
        _closeToTrayCheckBox.Checked = _settings.CloseToTray;
        _startToTrayCheckBox.Checked = _settings.StartMinimizedToTray;
        _restoreLastSessionCheckBox.Checked = _settings.RestoreLastSessionOnStartup;
        _use24HourTimeCheckBox.Checked = _settings.Use24HourTime;
        _controller.Use24HourTime = _settings.Use24HourTime;
        _lowBatteryProtectionCheckBox.Checked = _settings.LowBatteryProtectionEnabled;
        _hotKeyEnabledCheckBox.Checked = _settings.HotKeyEnabled;
        _launchAtLoginCheckBox.Checked = _settings.LaunchAtLogin;
        _notificationsEnabledCheckBox.Checked = _settings.NotificationsEnabled;
        _allowScreenSaverCheckBox.Checked = _settings.AllowScreenSaver;
        _stopWhenOnBatteryCheckBox.Checked = _settings.StopWhenOnBattery;
        _idleLockCheckBox.Checked = _settings.IdleLockEnabled;
        _mouseJiggleCheckBox.Checked = _settings.MouseJiggleEnabled;
        _lowBatteryThreshold.Value = ClampToRange(_settings.LowBatteryThresholdPercent, _lowBatteryThreshold);
        _idleLockMinutes.Value = ClampToRange(_settings.IdleLockMinutes, _idleLockMinutes);
        _mouseJiggleSeconds.Value = ClampToRange(_settings.MouseJiggleSeconds, _mouseJiggleSeconds);

        ApplyTriggerSettingsToControls();
        ApplyAdvancedSettingsToControls();
    }

    private void SaveSettingsFromControls()
    {
        _settings.PreventSystemSleep = _preventSleepCheckBox.Checked;
        _settings.KeepDisplayOn = _keepDisplayCheckBox.Checked;
        _settings.CloseToTray = _closeToTrayCheckBox.Checked;
        _settings.StartMinimizedToTray = _startToTrayCheckBox.Checked;
        _settings.RestoreLastSessionOnStartup = _restoreLastSessionCheckBox.Checked;
        _settings.Use24HourTime = _use24HourTimeCheckBox.Checked;
        _controller.Use24HourTime = _settings.Use24HourTime;
        _settings.LowBatteryProtectionEnabled = _lowBatteryProtectionCheckBox.Checked;
        _settings.LowBatteryThresholdPercent = (int)_lowBatteryThreshold.Value;
        _settings.HotKeyEnabled = _hotKeyEnabledCheckBox.Checked;
        _settings.LaunchAtLogin = _launchAtLoginCheckBox.Checked;
        _settings.NotificationsEnabled = _notificationsEnabledCheckBox.Checked;
        _settings.AllowScreenSaver = _allowScreenSaverCheckBox.Checked;
        _settings.StopWhenOnBattery = _stopWhenOnBatteryCheckBox.Checked;
        _settings.IdleLockEnabled = _idleLockCheckBox.Checked;
        _settings.IdleLockMinutes = (int)_idleLockMinutes.Value;
        _settings.MouseJiggleEnabled = _mouseJiggleCheckBox.Checked;
        _settings.MouseJiggleSeconds = (int)_mouseJiggleSeconds.Value;

        SaveTriggerSettingsFromControls();
        SaveAdvancedSettingsFromControls();
        _settings.LastSession = _settings.RestoreLastSessionOnStartup
            ? SavedSessionSettings.FromActiveManualSession(_controller.CurrentSession, DateTimeOffset.Now)
            : null;
        _settingsStore.Save(_settings);
        StartupManager.SetEnabled(_settings.LaunchAtLogin);
    }

    private void ApplyAdvancedSettingsToControls()
    {
        _driveAliveEnabledCheckBox.Checked = _settings.DriveAliveEnabled;
        _driveAliveInterval.Value = ClampToRange(_settings.DriveAliveIntervalSeconds, _driveAliveInterval);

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
        _directoryQuietSeconds.Value = ClampToRange(_settings.DirectoryActivityQuietSeconds, _directoryQuietSeconds);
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
        _triggerBatteryThreshold.Value = ClampToRange(condition.ThresholdPercent, _triggerBatteryThreshold);
        UpdateTriggerInputState();
    }

    private void SaveTriggerSettingsFromControls()
    {
        var rule = BuildTriggerRuleFromControls();
        _settings.TriggersEnabled = _triggersEnabledCheckBox.Checked;
        _settings.Triggers = [rule];
    }

    private static decimal ClampToRange(int value, NumericUpDown control)
    {
        return Math.Clamp(value, (int)control.Minimum, (int)control.Maximum);
    }
}
