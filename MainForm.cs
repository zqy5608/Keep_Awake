using System.Diagnostics;

namespace KeepAwake;

internal sealed class MainForm : Form
{
    private readonly AwakeController _controller = new();
    private readonly System.Windows.Forms.Timer _statusTimer = new();
    private readonly NotifyIcon _notifyIcon;
    private readonly RadioButton _indefiniteRadio = new();
    private readonly RadioButton _durationRadio = new();
    private readonly RadioButton _untilTimeRadio = new();
    private readonly RadioButton _processRadio = new();
    private readonly NumericUpDown _durationMinutes = new();
    private readonly DateTimePicker _untilTimePicker = new();
    private readonly ComboBox _processComboBox = new();
    private readonly CheckBox _preventSleepCheckBox = new();
    private readonly CheckBox _keepDisplayCheckBox = new();
    private readonly CheckBox _closeToTrayCheckBox = new();
    private readonly Label _statusTitle = new();
    private readonly Label _statusDetails = new();
    private readonly Label _statusDot = new();
    private readonly Button _startButton = new();
    private readonly Button _stopButton = new();
    private bool _allowExit;

    public MainForm()
    {
        Text = "Keep Awake";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(760, 560);
        Font = new Font("Segoe UI", 9F);
        Icon = SystemIcons.Application;

        _notifyIcon = CreateNotifyIcon();
        BuildLayout();
        RefreshProcessList();
        UpdateStatus();

        _statusTimer.Interval = 1000;
        _statusTimer.Tick += (_, _) =>
        {
            try
            {
                _controller.Tick(DateTimeOffset.Now);
                UpdateStatus();
            }
            catch (Exception ex)
            {
                _controller.Stop("唤醒状态已释放。");
                UpdateStatus();
                MessageBox.Show(this, ex.Message, "保持唤醒失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };
        _statusTimer.Start();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);

        if (WindowState == FormWindowState.Minimized)
        {
            HideToTray();
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!_allowExit && e.CloseReason == CloseReason.UserClosing && _closeToTrayCheckBox.Checked)
        {
            e.Cancel = true;
            HideToTray();
            return;
        }

        _statusTimer.Stop();
        _notifyIcon.Visible = false;
        _controller.Dispose();
        base.OnFormClosing(e);
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18),
            ColumnCount = 1,
            RowCount = 5
        };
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
        root.Controls.Add(BuildOptionsPanel(), 0, 3);
        root.Controls.Add(BuildActionPanel(), 0, 4);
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

        panel.Controls.Add(_preventSleepCheckBox);
        panel.Controls.Add(_keepDisplayCheckBox);
        panel.Controls.Add(_closeToTrayCheckBox);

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
        _stopButton.Click += (_, _) =>
        {
            _controller.Stop();
            UpdateStatus();
        };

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

    private NotifyIcon CreateNotifyIcon()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add("打开", null, (_, _) => RestoreFromTray());
        menu.Items.Add("无限期保持唤醒", null, (_, _) =>
        {
            _indefiniteRadio.Checked = true;
            StartSession();
        });
        menu.Items.Add("停止保持唤醒", null, (_, _) =>
        {
            _controller.Stop();
            UpdateStatus();
        });
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("退出", null, (_, _) =>
        {
            _allowExit = true;
            Close();
        });

        var notifyIcon = new NotifyIcon
        {
            Icon = SystemIcons.Application,
            Text = "Keep Awake",
            ContextMenuStrip = menu,
            Visible = true
        };
        notifyIcon.DoubleClick += (_, _) => RestoreFromTray();
        return notifyIcon;
    }

    private void StartSession()
    {
        try
        {
            var session = BuildSession();
            if (session is null)
            {
                return;
            }

            _controller.Start(session);
            UpdateStatus();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "无法开始会话", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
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
            return new AwakeSession(
                AwakeSessionKind.Duration,
                now,
                now.AddMinutes((double)_durationMinutes.Value),
                null,
                _preventSleepCheckBox.Checked,
                _keepDisplayCheckBox.Checked);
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

            return new AwakeSession(
                AwakeSessionKind.UntilTime,
                now,
                new DateTimeOffset(target),
                null,
                _preventSleepCheckBox.Checked,
                _keepDisplayCheckBox.Checked);
        }

        if (_processRadio.Checked)
        {
            if (_processComboBox.SelectedItem is not ProcessChoice process)
            {
                MessageBox.Show(this, "请先选择一个正在运行的进程。", "无法开始会话", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            return new AwakeSession(
                AwakeSessionKind.WhileProcessRuns,
                now,
                null,
                process.ProcessName,
                _preventSleepCheckBox.Checked,
                _keepDisplayCheckBox.Checked);
        }

        return new AwakeSession(
            AwakeSessionKind.Indefinite,
            now,
            null,
            null,
            _preventSleepCheckBox.Checked,
            _keepDisplayCheckBox.Checked);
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

    private void HideToTray()
    {
        Hide();
        WindowState = FormWindowState.Minimized;
        ShowInTaskbar = false;
    }

    private void RestoreFromTray()
    {
        ShowInTaskbar = true;
        Show();
        WindowState = FormWindowState.Normal;
        Activate();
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
