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
        _startTriggersOnStartupCheckBox.Checked = _settings.StartTriggersOnStartup;
        _use24HourTimeCheckBox.Checked = _settings.Use24HourTime;
        _followSystemThemeCheckBox.Checked = _settings.FollowSystemTheme;
        _languageComboBox.SelectedItem = LanguageChoice.FromCode(_settings.LanguageCode);
        _controller.Use24HourTime = _settings.Use24HourTime;
        _defaultDurationMinutes.Value = ClampToRange(_settings.DefaultDurationMinutes, _defaultDurationMinutes);
        _durationMinutes.Value = _defaultDurationMinutes.Value;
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
        ApplyTheme();
    }

    private void SaveSettingsFromControls()
    {
        _settings.PreventSystemSleep = _preventSleepCheckBox.Checked;
        _settings.KeepDisplayOn = _keepDisplayCheckBox.Checked;
        _settings.CloseToTray = _closeToTrayCheckBox.Checked;
        _settings.StartMinimizedToTray = _startToTrayCheckBox.Checked;
        _settings.RestoreLastSessionOnStartup = _restoreLastSessionCheckBox.Checked;
        _settings.StartTriggersOnStartup = _startTriggersOnStartupCheckBox.Checked;
        _settings.Use24HourTime = _use24HourTimeCheckBox.Checked;
        _settings.FollowSystemTheme = _followSystemThemeCheckBox.Checked;
        _settings.LanguageCode = (_languageComboBox.SelectedItem as LanguageChoice)?.Code ?? LanguageService.Chinese;
        LanguageService.CurrentCode = _settings.LanguageCode;
        _controller.Use24HourTime = _settings.Use24HourTime;
        _settings.DefaultDurationMinutes = (int)_defaultDurationMinutes.Value;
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
        _customTrayIconPathTextBox.Text = _settings.CustomTrayIconPath ?? string.Empty;
        _customNotificationSoundPathTextBox.Text = _settings.CustomNotificationSoundPath ?? string.Empty;
        ApplyCustomTrayIcon();
    }

    private void SaveAdvancedSettingsFromControls()
    {
        _settings.DriveAliveEnabled = _driveAliveEnabledCheckBox.Checked;
        _settings.DriveAliveRoot = _driveAliveComboBox.SelectedItem as string;
        _settings.DriveAliveIntervalSeconds = (int)_driveAliveInterval.Value;
        _settings.DirectoryActivityEnabled = _directoryActivityEnabledCheckBox.Checked;
        _settings.DirectoryActivityPath = _directoryActivityPathTextBox.Text;
        _settings.DirectoryActivityQuietSeconds = (int)_directoryQuietSeconds.Value;
        _settings.CustomTrayIconPath = _customTrayIconPathTextBox.Text;
        _settings.CustomNotificationSoundPath = _customNotificationSoundPathTextBox.Text;
        ApplyCustomTrayIcon();
    }

    private void ApplyTriggerSettingsToControls()
    {
        LoadTriggerRulesFromSettings();
        if (!_settings.StartTriggersOnStartup)
        {
            _triggersEnabledCheckBox.Checked = false;
        }
    }

    private void SaveTriggerSettingsFromControls()
    {
        SaveTriggerRulesToSettings();
    }

    private static decimal ClampToRange(int value, NumericUpDown control)
    {
        return Math.Clamp(value, (int)control.Minimum, (int)control.Maximum);
    }
}
