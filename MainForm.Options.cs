namespace KeepAwake;

internal sealed partial class MainForm
{
    private Control BuildOptionsPanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 4,
            RowCount = 5,
            Margin = new Padding(0, 10, 0, 8),
            Padding = Padding.Empty
        };
        for (var i = 0; i < 4; i++)
        {
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        }

        for (var i = 0; i < 5; i++)
        {
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }

        ConfigureOptionChecks();
        AddOption(panel, _preventSleepCheckBox, 0, 0);
        AddOption(panel, _keepDisplayCheckBox, 1, 0);
        AddOption(panel, _closeToTrayCheckBox, 2, 0);
        AddOption(panel, _startToTrayCheckBox, 3, 0);
        AddOption(panel, _restoreLastSessionCheckBox, 0, 1);
        AddOption(panel, _startTriggersOnStartupCheckBox, 1, 1);
        AddOption(panel, _use24HourTimeCheckBox, 2, 1);
        AddOption(panel, _followSystemThemeCheckBox, 3, 1);
        AddOption(panel, BuildLanguageControls(), 0, 2);
        AddOption(panel, BuildDefaultDurationControls(), 1, 2);
        AddOption(panel, _hotKeyEnabledCheckBox, 2, 2, 2);
        AddOption(panel, _launchAtLoginCheckBox, 0, 3);
        AddOption(panel, _notificationsEnabledCheckBox, 1, 3);
        AddOption(panel, _allowScreenSaverCheckBox, 2, 3);
        AddOption(panel, _stopWhenOnBatteryCheckBox, 3, 3);
        AddOption(panel, BuildIdleLockControls(), 0, 4);
        AddOption(panel, BuildMouseJiggleControls(), 1, 4);
        AddOption(panel, BuildLowBatteryControls(), 2, 4, 2);

        return SectionCard(T("选项", "Options"), panel);
    }

    private static void AddOption(TableLayoutPanel panel, Control control, int column, int row, int columnSpan = 1)
    {
        control.Anchor = control is ChipToggle
            ? AnchorStyles.Left | AnchorStyles.Right
            : AnchorStyles.Left;
        control.Margin = new Padding(0, 3, 18, 3);
        panel.Controls.Add(control, column, row);
        if (columnSpan > 1)
        {
            panel.SetColumnSpan(control, columnSpan);
        }
    }

    private void ConfigureOptionChecks()
    {
        ConfigureCheckBox(_preventSleepCheckBox, T("阻止系统睡眠", "Prevent system sleep"));
        ConfigureCheckBox(_keepDisplayCheckBox, T("同时保持屏幕常亮", "Keep display on"));
        ConfigureCheckBox(_closeToTrayCheckBox, T("关闭窗口时最小化到托盘", "Close to tray"));
        ConfigureCheckBox(_startToTrayCheckBox, T("启动到托盘", "Start in tray"));
        ConfigureCheckBox(_restoreLastSessionCheckBox, T("启动恢复上次会话", "Restore last session"));
        ConfigureCheckBox(_startTriggersOnStartupCheckBox, T("启动运行 Trigger", "Run Triggers at startup"));
        ConfigureCheckBox(_use24HourTimeCheckBox, T("24 小时时间", "24-hour time"));
        ConfigureCheckBox(_followSystemThemeCheckBox, T("跟随系统主题", "Follow system theme"));
        ConfigureCheckBox(_hotKeyEnabledCheckBox, T("快捷键 Ctrl+Alt+K / Ctrl+Alt+D", "Hotkeys Ctrl+Alt+K / Ctrl+Alt+D"));
        ConfigureCheckBox(_launchAtLoginCheckBox, T("开机启动", "Launch at login"));
        ConfigureCheckBox(_notificationsEnabledCheckBox, T("通知", "Notifications"));
        ConfigureCheckBox(_allowScreenSaverCheckBox, T("允许屏保", "Allow screen saver"));
        ConfigureCheckBox(_stopWhenOnBatteryCheckBox, T("电池供电时停止", "Stop on battery"));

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

    private Control BuildLanguageControls()
    {
        _languageComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _languageComboBox.Width = 110;
        _languageComboBox.Items.AddRange(LanguageChoice.All);
        _languageComboBox.SelectedIndexChanged += (_, _) =>
        {
            if (_languageComboBox.SelectedItem is LanguageChoice choice)
            {
                LanguageService.CurrentCode = choice.Code;
            }
        };

        var panel = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = Padding.Empty
        };
        panel.Controls.Add(new Label { Text = T("语言", "Language"), AutoSize = true, Margin = new Padding(0, 4, 4, 0) });
        panel.Controls.Add(_languageComboBox);
        return panel;
    }

    private static void ConfigureCheckBox(CheckBox checkBox, string text)
    {
        checkBox.Text = text;
        checkBox.AutoSize = true;
        checkBox.Margin = Padding.Empty;
    }

    private Control BuildDefaultDurationControls()
    {
        _defaultDurationMinutes.Minimum = 1;
        _defaultDurationMinutes.Maximum = 7 * 24 * 60;
        _defaultDurationMinutes.Value = 30;
        return BuildInlineNumberOption(T("默认时长", "Default duration"), _defaultDurationMinutes, T("分钟", "min"));
    }

    private Control BuildLowBatteryControls()
    {
        _lowBatteryProtectionCheckBox.Text = T("低电量停止", "Stop on low battery");
        _lowBatteryThreshold.Minimum = 1;
        _lowBatteryThreshold.Maximum = 100;
        _lowBatteryThreshold.Value = 20;
        return BuildInlineNumberOption(_lowBatteryProtectionCheckBox, _lowBatteryThreshold, "%");
    }

    private Control BuildIdleLockControls()
    {
        _idleLockCheckBox.Text = T("闲置锁屏", "Idle lock");
        _idleLockMinutes.Minimum = 1;
        _idleLockMinutes.Maximum = 240;
        _idleLockMinutes.Value = 30;
        return BuildInlineNumberOption(_idleLockCheckBox, _idleLockMinutes, T("分钟", "min"));
    }

    private Control BuildMouseJiggleControls()
    {
        _mouseJiggleCheckBox.Text = T("鼠标轻移", "Mouse jiggle");
        _mouseJiggleSeconds.Minimum = 15;
        _mouseJiggleSeconds.Maximum = 3600;
        _mouseJiggleSeconds.Value = 60;
        return BuildInlineNumberOption(_mouseJiggleCheckBox, _mouseJiggleSeconds, T("秒", "sec"));
    }

    private static Control BuildInlineNumberOption(CheckBox checkBox, NumericUpDown numeric, string suffix)
    {
        var panel = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = Padding.Empty
        };

        checkBox.AutoSize = true;
        checkBox.Checked = true;
        numeric.Width = 66;
        panel.Controls.Add(checkBox);
        panel.Controls.Add(numeric);
        panel.Controls.Add(new Label { Text = suffix, AutoSize = true, Margin = new Padding(0, 4, 0, 0) });
        return panel;
    }

    private static Control BuildInlineNumberOption(string label, NumericUpDown numeric, string suffix)
    {
        var panel = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = Padding.Empty
        };

        numeric.Width = 66;
        panel.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(0, 4, 4, 0) });
        panel.Controls.Add(numeric);
        panel.Controls.Add(new Label { Text = suffix, AutoSize = true, Margin = new Padding(0, 4, 0, 0) });
        return panel;
    }

}
