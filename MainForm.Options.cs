namespace KeepAwake;

internal sealed partial class MainForm
{
    private Control BuildOptionsPanel()
    {
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            Margin = new Padding(0, 14, 0, 12)
        };

        ConfigureOptionChecks();
        panel.Controls.Add(_preventSleepCheckBox);
        panel.Controls.Add(_keepDisplayCheckBox);
        panel.Controls.Add(_closeToTrayCheckBox);
        panel.Controls.Add(_startToTrayCheckBox);
        panel.Controls.Add(_restoreLastSessionCheckBox);
        panel.Controls.Add(_startTriggersOnStartupCheckBox);
        panel.Controls.Add(_use24HourTimeCheckBox);
        panel.Controls.Add(_followSystemThemeCheckBox);
        panel.Controls.Add(_hotKeyEnabledCheckBox);
        panel.Controls.Add(_launchAtLoginCheckBox);
        panel.Controls.Add(_notificationsEnabledCheckBox);
        panel.Controls.Add(_allowScreenSaverCheckBox);
        panel.Controls.Add(_stopWhenOnBatteryCheckBox);
        panel.Controls.Add(BuildLowBatteryControls());
        panel.Controls.Add(BuildIdleLockControls());
        panel.Controls.Add(BuildMouseJiggleControls());

        return panel;
    }

    private void ConfigureOptionChecks()
    {
        ConfigureCheckBox(_preventSleepCheckBox, "阻止系统睡眠");
        ConfigureCheckBox(_keepDisplayCheckBox, "同时保持屏幕常亮");
        ConfigureCheckBox(_closeToTrayCheckBox, "关闭窗口时最小化到托盘");
        ConfigureCheckBox(_startToTrayCheckBox, "启动到托盘");
        ConfigureCheckBox(_restoreLastSessionCheckBox, "启动恢复上次会话");
        ConfigureCheckBox(_startTriggersOnStartupCheckBox, "启动运行 Trigger");
        ConfigureCheckBox(_use24HourTimeCheckBox, "24 小时时间");
        ConfigureCheckBox(_followSystemThemeCheckBox, "跟随系统主题");
        ConfigureCheckBox(_hotKeyEnabledCheckBox, "快捷键 Ctrl+Alt+K");
        ConfigureCheckBox(_launchAtLoginCheckBox, "开机启动");
        ConfigureCheckBox(_notificationsEnabledCheckBox, "通知");
        ConfigureCheckBox(_allowScreenSaverCheckBox, "允许屏保");
        ConfigureCheckBox(_stopWhenOnBatteryCheckBox, "电池供电时停止");

        _preventSleepCheckBox.Checked = true;
        _keepDisplayCheckBox.Checked = true;
        _closeToTrayCheckBox.Checked = true;
        _startTriggersOnStartupCheckBox.Checked = true;
        _use24HourTimeCheckBox.Checked = true;
        _followSystemThemeCheckBox.Checked = true;
        _hotKeyEnabledCheckBox.Checked = true;
        _notificationsEnabledCheckBox.Checked = true;
        _allowScreenSaverCheckBox.Checked = true;
        _hotKeyEnabledCheckBox.CheckedChanged += (_, _) => ApplyHotKeyRegistration();
        _use24HourTimeCheckBox.CheckedChanged += (_, _) =>
        {
            _controller.Use24HourTime = _use24HourTimeCheckBox.Checked;
            _controller.Tick(DateTimeOffset.Now);
            UpdateStatus();
        };
        _followSystemThemeCheckBox.CheckedChanged += (_, _) => ApplyTheme();
    }

    private static void ConfigureCheckBox(CheckBox checkBox, string text)
    {
        checkBox.Text = text;
        checkBox.AutoSize = true;
        checkBox.Margin = new Padding(0, 0, 20, 0);
    }

    private Control BuildLowBatteryControls()
    {
        _lowBatteryProtectionCheckBox.Text = "低电量停止";
        _lowBatteryThreshold.Minimum = 1;
        _lowBatteryThreshold.Maximum = 100;
        _lowBatteryThreshold.Value = 20;
        return BuildInlineNumberOption(_lowBatteryProtectionCheckBox, _lowBatteryThreshold, "%");
    }

    private Control BuildIdleLockControls()
    {
        _idleLockCheckBox.Text = "闲置锁屏";
        _idleLockMinutes.Minimum = 1;
        _idleLockMinutes.Maximum = 240;
        _idleLockMinutes.Value = 30;
        return BuildInlineNumberOption(_idleLockCheckBox, _idleLockMinutes, "分钟");
    }

    private Control BuildMouseJiggleControls()
    {
        _mouseJiggleCheckBox.Text = "鼠标轻移";
        _mouseJiggleSeconds.Minimum = 15;
        _mouseJiggleSeconds.Maximum = 3600;
        _mouseJiggleSeconds.Value = 60;
        return BuildInlineNumberOption(_mouseJiggleCheckBox, _mouseJiggleSeconds, "秒");
    }

    private static Control BuildInlineNumberOption(CheckBox checkBox, NumericUpDown numeric, string suffix)
    {
        var panel = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = new Padding(0, 0, 20, 0)
        };

        checkBox.AutoSize = true;
        checkBox.Checked = true;
        numeric.Width = 58;
        panel.Controls.Add(checkBox);
        panel.Controls.Add(numeric);
        panel.Controls.Add(new Label { Text = suffix, AutoSize = true, Margin = new Padding(0, 4, 0, 0) });
        return panel;
    }

    private Control BuildActionPanel()
    {
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            FlowDirection = FlowDirection.RightToLeft
        };

        _startButton.Text = "开始";
        _startButton.Width = 110;
        _startButton.Click += (_, _) => StartSession();

        _stopButton.Text = "停止";
        _stopButton.Width = 110;
        _stopButton.Enabled = false;
        _stopButton.Click += (_, _) => StopSession();

        var trayButton = new Button
        {
            Text = "隐藏到托盘",
            Width = 110
        };
        trayButton.Click += (_, _) => HideToTray();

        panel.Controls.Add(_startButton);
        panel.Controls.Add(_stopButton);
        panel.Controls.Add(trayButton);

        return panel;
    }
}
