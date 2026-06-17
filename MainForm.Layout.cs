namespace KeepAwake;

internal sealed partial class MainForm
{
    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18),
            ColumnCount = 1,
            RowCount = 7
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        Controls.Add(root);

        var title = new Label
        {
            Text = "Keep Awake",
            AutoSize = true,
            Font = new Font(Font.FontFamily, 20F, FontStyle.Bold),
            Margin = new Padding(0, 0, 0, 3)
        };
        var subtitle = new Label
        {
            Text = "Windows 保持唤醒工具：手动、定时、按进程自动保持唤醒。",
            AutoSize = true,
            ForeColor = SystemColors.GrayText,
            Margin = new Padding(1, 0, 0, 14)
        };
        var header = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            WrapContents = false
        };
        header.Controls.Add(title);
        header.Controls.Add(subtitle);
        root.Controls.Add(header, 0, 0);

        root.Controls.Add(BuildStatusPanel(), 0, 1);
        root.Controls.Add(BuildSessionPanel(), 0, 2);
        root.Controls.Add(BuildTriggerPanel(), 0, 3);
        root.Controls.Add(BuildAdvancedPanel(), 0, 4);
        root.Controls.Add(BuildOptionsPanel(), 0, 5);
        root.Controls.Add(BuildActionPanel(), 0, 6);
    }

    private Control BuildStatusPanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            Padding = new Padding(14),
            Margin = new Padding(0, 0, 0, 14),
            BackColor = Color.FromArgb(247, 248, 250),
            ColumnCount = 2,
            RowCount = 2
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        _statusDot.Text = string.Empty;
        _statusDot.AutoSize = false;
        _statusDot.Width = 14;
        _statusDot.Height = 14;
        _statusDot.Margin = new Padding(0, 5, 10, 0);

        _statusTitle.AutoSize = true;
        _statusTitle.Font = new Font(Font.FontFamily, 11F, FontStyle.Bold);

        _statusDetails.AutoSize = true;
        _statusDetails.ForeColor = SystemColors.GrayText;
        _statusDetails.Margin = new Padding(24, 2, 0, 0);

        panel.Controls.Add(_statusDot, 0, 0);
        panel.Controls.Add(_statusTitle, 1, 0);
        panel.Controls.Add(_statusDetails, 1, 1);

        return panel;
    }

    private Control BuildSessionPanel()
    {
        var group = new GroupBox
        {
            Text = "会话模式",
            Dock = DockStyle.Fill,
            Padding = new Padding(14)
        };

        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 4
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        group.Controls.Add(grid);

        _indefiniteRadio.Text = "无限期";
        _indefiniteRadio.AutoSize = true;
        _indefiniteRadio.Checked = true;

        _durationRadio.Text = "持续时间";
        _durationRadio.AutoSize = true;
        _durationMinutes.Minimum = 1;
        _durationMinutes.Maximum = 7 * 24 * 60;
        _durationMinutes.Value = 30;
        _durationMinutes.Width = 90;

        _untilTimeRadio.Text = "直到时间";
        _untilTimeRadio.AutoSize = true;
        _untilTimePicker.Format = DateTimePickerFormat.Time;
        _untilTimePicker.ShowUpDown = true;
        _untilTimePicker.Width = 110;

        _processRadio.Text = "当进程运行时";
        _processRadio.AutoSize = true;
        _processComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _processComboBox.Width = 320;

        var refreshButton = new Button
        {
            Text = "刷新",
            AutoSize = true
        };
        refreshButton.Click += (_, _) => RefreshProcessList();

        grid.Controls.Add(_indefiniteRadio, 0, 0);
        grid.SetColumnSpan(_indefiniteRadio, 3);
        grid.Controls.Add(_durationRadio, 0, 1);
        grid.Controls.Add(_durationMinutes, 1, 1);
        grid.Controls.Add(new Label { Text = "分钟", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(4, 6, 0, 0) }, 2, 1);
        grid.Controls.Add(_untilTimeRadio, 0, 2);
        grid.Controls.Add(_untilTimePicker, 1, 2);
        grid.Controls.Add(_processRadio, 0, 3);
        grid.Controls.Add(_processComboBox, 1, 3);
        grid.Controls.Add(refreshButton, 2, 3);

        foreach (Control control in grid.Controls)
        {
            control.Margin = new Padding(0, 6, 10, 6);
        }

        _durationMinutes.Enter += (_, _) => _durationRadio.Checked = true;
        _untilTimePicker.Enter += (_, _) => _untilTimeRadio.Checked = true;
        _processComboBox.Enter += (_, _) => _processRadio.Checked = true;

        return group;
    }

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

        _preventSleepCheckBox.Text = "阻止系统睡眠";
        _preventSleepCheckBox.AutoSize = true;
        _preventSleepCheckBox.Checked = true;
        _preventSleepCheckBox.Margin = new Padding(0, 0, 20, 0);

        _keepDisplayCheckBox.Text = "同时保持屏幕常亮";
        _keepDisplayCheckBox.AutoSize = true;
        _keepDisplayCheckBox.Checked = true;
        _keepDisplayCheckBox.Margin = new Padding(0, 0, 20, 0);

        _closeToTrayCheckBox.Text = "关闭窗口时最小化到托盘";
        _closeToTrayCheckBox.AutoSize = true;
        _closeToTrayCheckBox.Checked = true;
        _closeToTrayCheckBox.Margin = new Padding(0, 0, 20, 0);

        _hotKeyEnabledCheckBox.Text = "快捷键 Ctrl+Alt+K";
        _hotKeyEnabledCheckBox.AutoSize = true;
        _hotKeyEnabledCheckBox.Checked = true;
        _hotKeyEnabledCheckBox.Margin = new Padding(0, 0, 20, 0);
        _hotKeyEnabledCheckBox.CheckedChanged += (_, _) => ApplyHotKeyRegistration();

        _launchAtLoginCheckBox.Text = "开机启动";
        _launchAtLoginCheckBox.AutoSize = true;
        _launchAtLoginCheckBox.Margin = new Padding(0, 0, 20, 0);

        _notificationsEnabledCheckBox.Text = "通知";
        _notificationsEnabledCheckBox.AutoSize = true;
        _notificationsEnabledCheckBox.Checked = true;
        _notificationsEnabledCheckBox.Margin = new Padding(0, 0, 20, 0);

        panel.Controls.Add(_preventSleepCheckBox);
        panel.Controls.Add(_keepDisplayCheckBox);
        panel.Controls.Add(_closeToTrayCheckBox);
        panel.Controls.Add(_hotKeyEnabledCheckBox);
        panel.Controls.Add(_launchAtLoginCheckBox);
        panel.Controls.Add(_notificationsEnabledCheckBox);
        panel.Controls.Add(BuildLowBatteryControls());

        return panel;
    }

    private Control BuildLowBatteryControls()
    {
        var panel = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = new Padding(0)
        };

        _lowBatteryProtectionCheckBox.Text = "低电量停止";
        _lowBatteryProtectionCheckBox.AutoSize = true;
        _lowBatteryProtectionCheckBox.Checked = true;

        _lowBatteryThreshold.Minimum = 1;
        _lowBatteryThreshold.Maximum = 100;
        _lowBatteryThreshold.Value = 20;
        _lowBatteryThreshold.Width = 58;

        panel.Controls.Add(_lowBatteryProtectionCheckBox);
        panel.Controls.Add(_lowBatteryThreshold);
        panel.Controls.Add(new Label { Text = "%", AutoSize = true, Margin = new Padding(0, 4, 0, 0) });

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
