using System.Text;

namespace KeepAwake;

internal sealed partial class MainForm
{
    private static string DirectoryActivityTriggerName => T("目录活动", "Directory activity");

    private Control BuildAdvancedPanel()
    {
        var group = new GroupBox
        {
            Text = T("高级", "Advanced"),
            Dock = DockStyle.Fill,
            AutoSize = true,
            Padding = new Padding(14),
            Margin = new Padding(0, 12, 0, 0)
        };

        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true
        };

        BuildDriveAliveControls(panel);
        BuildDirectoryActivityControls(panel);
        BuildCustomizationControls(panel);
        BuildConfigControls(panel);
        BuildHistoryExportControls(panel);
        BuildLidDiagnosticsControls(panel);

        _debugButton.Text = "Debug";
        _debugButton.AutoSize = true;
        _debugButton.Click += (_, _) => new DebugForm(BuildDebugSnapshot).Show(this);
        panel.Controls.Add(_debugButton);

        group.Controls.Add(panel);
        return group;
    }

    private void BuildDriveAliveControls(FlowLayoutPanel panel)
    {
        _driveAliveEnabledCheckBox.Text = "Drive Alive";
        _driveAliveEnabledCheckBox.AutoSize = true;
        _driveAliveEnabledCheckBox.Margin = new Padding(0, 4, 8, 0);

        _driveAliveComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _driveAliveComboBox.Width = 90;
        foreach (var drive in DriveInfo.GetDrives().Where(static drive => drive.IsReady))
        {
            _driveAliveComboBox.Items.Add(drive.RootDirectory.FullName);
        }

        _driveAliveInterval.Minimum = 15;
        _driveAliveInterval.Maximum = 3600;
        _driveAliveInterval.Value = 60;
        _driveAliveInterval.Width = 70;

        panel.Controls.Add(_driveAliveEnabledCheckBox);
        panel.Controls.Add(_driveAliveComboBox);
        panel.Controls.Add(new Label { Text = T("每", "Every"), AutoSize = true, Margin = new Padding(0, 5, 0, 0) });
        panel.Controls.Add(_driveAliveInterval);
        panel.Controls.Add(new Label { Text = T("秒", "sec"), AutoSize = true, Margin = new Padding(0, 5, 16, 0) });
    }

    private void BuildDirectoryActivityControls(FlowLayoutPanel panel)
    {
        _directoryActivityEnabledCheckBox.Text = T("目录活动", "Directory activity");
        _directoryActivityEnabledCheckBox.AutoSize = true;
        _directoryActivityEnabledCheckBox.Margin = new Padding(16, 4, 8, 0);

        _directoryActivityPathTextBox.Width = 210;
        _directoryActivityPathTextBox.PlaceholderText = T("选择目录", "Choose directory");

        var browseButton = new Button { Text = "...", Width = 34 };
        browseButton.Click += (_, _) => BrowseDirectoryActivityPath();

        _directoryQuietSeconds.Minimum = 5;
        _directoryQuietSeconds.Maximum = 3600;
        _directoryQuietSeconds.Value = 60;
        _directoryQuietSeconds.Width = 70;

        panel.Controls.Add(_directoryActivityEnabledCheckBox);
        panel.Controls.Add(_directoryActivityPathTextBox);
        panel.Controls.Add(browseButton);
        panel.Controls.Add(_directoryQuietSeconds);
        panel.Controls.Add(new Label { Text = T("秒内", "sec"), AutoSize = true, Margin = new Padding(0, 5, 16, 0) });
    }

    private void BuildLidDiagnosticsControls(FlowLayoutPanel panel)
    {
        var button = new Button { Text = T("合盖诊断", "Lid diagnostics"), AutoSize = true };
        button.Click += (_, _) =>
        {
            MessageBox.Show(this, _lidPolicyDiagnostics.GetCurrent().ToDisplayText(), button.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        };
        panel.Controls.Add(button);
    }

    private void BuildConfigControls(FlowLayoutPanel panel)
    {
        var exportButton = new Button { Text = T("导出配置", "Export settings"), AutoSize = true };
        exportButton.Click += (_, _) => ExportSettings();

        var importButton = new Button { Text = T("导入配置", "Import settings"), AutoSize = true };
        importButton.Click += (_, _) => ImportSettings();

        panel.Controls.Add(exportButton);
        panel.Controls.Add(importButton);
    }

    private void ExportSettings()
    {
        SaveSettingsFromControls();
        using var dialog = new SaveFileDialog
        {
            Filter = "JSON (*.json)|*.json",
            FileName = "keep-awake-settings.json"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            _settingsStore.ExportTo(dialog.FileName, _settings);
            ShowNotification("Keep Awake", T("配置已导出。", "Settings exported."));
        }
    }

    private void ImportSettings()
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "JSON (*.json)|*.json"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            _settings = _settingsStore.ImportFrom(dialog.FileName);
            ApplySettingsToControls();
            ShowNotification("Keep Awake", T("配置已导入。", "Settings imported."));
        }
    }

    private void BrowseDirectoryActivityPath()
    {
        using var dialog = new FolderBrowserDialog();
        if (Directory.Exists(_directoryActivityPathTextBox.Text))
        {
            dialog.SelectedPath = _directoryActivityPathTextBox.Text;
        }

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            _directoryActivityPathTextBox.Text = dialog.SelectedPath;
        }
    }

    private void HandleDriveAlive()
    {
        var message = _driveAliveService.Tick(
            _driveAliveEnabledCheckBox.Checked,
            _driveAliveComboBox.SelectedItem as string,
            (int)_driveAliveInterval.Value,
            DateTimeOffset.Now);

        if (message is not null)
        {
            _activityLog.Add(message);
        }
    }

    private void HandleDirectoryActivity()
    {
        var current = _controller.CurrentSession;
        if (current?.Origin == AwakeSessionOrigin.Manual || (current?.Origin == AwakeSessionOrigin.Trigger && current.TriggerName != DirectoryActivityTriggerName))
        {
            return;
        }

        var active = _directoryActivityMonitor.IsActive(
            _directoryActivityEnabledCheckBox.Checked,
            _directoryActivityPathTextBox.Text,
            (int)_directoryQuietSeconds.Value,
            DateTimeOffset.Now);

        if (active && current is null)
        {
            StartSession(CreateDirectoryActivitySession());
            return;
        }

        if (!active && current?.TriggerName == DirectoryActivityTriggerName)
        {
            StopSession(T("目录活动已停止。", "Directory activity stopped."));
        }
    }

    private AwakeSession CreateDirectoryActivitySession()
    {
        return new AwakeSession(
            AwakeSessionKind.Indefinite,
            DateTimeOffset.Now,
            null,
            null,
            _preventSleepCheckBox.Checked,
            _keepDisplayCheckBox.Checked,
            _lowBatteryProtectionCheckBox.Checked,
            (int)_lowBatteryThreshold.Value,
            AwakeSessionOrigin.Trigger,
            DirectoryActivityTriggerName);
    }

    private string BuildDebugSnapshot()
    {
        var power = new WindowsPowerStatusProvider().GetCurrent();
        var builder = new StringBuilder();
        builder.AppendLine($"Session: {_controller.StatusTitle}");
        builder.AppendLine($"Details: {_controller.StatusDetails}");
        builder.AppendLine($"KeepingAwake: {_controller.IsKeepingAwake}");
        builder.AppendLine($"Power: AC={power.IsAcConnected}, Battery={power.BatteryPercent?.ToString() ?? "n/a"}");
        builder.AppendLine($"Trigger: Enabled={_triggersEnabledCheckBox.Checked}, Condition={_triggerConditionComboBox.Text}");
        builder.AppendLine($"DriveAlive: {_driveAliveService.Status}");
        builder.AppendLine($"DirectoryActivity: {_directoryActivityMonitor.Status}");
        builder.AppendLine(_lidPolicyDiagnostics.GetCurrent().ToDisplayText());
        builder.AppendLine();
        builder.AppendLine("Recent Events:");
        builder.AppendLine(_activityLog.ToDisplayText());
        builder.AppendLine();
        builder.AppendLine("History:");
        builder.AppendLine(_historyTracker.BuildSummary());
        return builder.ToString();
    }
}
