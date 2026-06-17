using System.Diagnostics;

namespace KeepAwake;

internal sealed partial class MainForm
{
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
