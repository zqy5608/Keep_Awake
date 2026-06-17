namespace KeepAwake;

internal sealed partial class MainForm
{
    private Control BuildTriggerPanel()
    {
        var group = new GroupBox
        {
            Text = "Trigger v1",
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

        _triggersEnabledCheckBox.Text = "启用";
        _triggersEnabledCheckBox.AutoSize = true;
        _triggersEnabledCheckBox.Margin = new Padding(0, 4, 16, 0);

        _triggerConditionComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _triggerConditionComboBox.Width = 150;
        _triggerConditionComboBox.Items.AddRange(TriggerConditionChoice.All);
        _triggerConditionComboBox.SelectedIndexChanged += (_, _) => UpdateTriggerInputState();

        _triggerProcessTextBox.Width = 180;
        _triggerProcessTextBox.PlaceholderText = "进程名，如 Code.exe";

        _triggerBatteryThreshold.Minimum = 1;
        _triggerBatteryThreshold.Maximum = 100;
        _triggerBatteryThreshold.Value = 50;
        _triggerBatteryThreshold.Width = 64;

        panel.Controls.Add(_triggersEnabledCheckBox);
        panel.Controls.Add(_triggerConditionComboBox);
        panel.Controls.Add(_triggerProcessTextBox);
        panel.Controls.Add(_triggerBatteryThreshold);
        panel.Controls.Add(new Label { Text = "%", AutoSize = true, Margin = new Padding(0, 5, 0, 0) });
        group.Controls.Add(panel);
        return group;
    }

    private void HandleTriggers()
    {
        var current = _controller.CurrentSession;
        if (current?.Origin == AwakeSessionOrigin.Manual)
        {
            return;
        }

        var rule = BuildTriggerRuleFromControls();
        var isActive = _triggersEnabledCheckBox.Checked && _triggerEvaluator.IsMatch(rule);

        if (!isActive)
        {
            if (current?.Origin == AwakeSessionOrigin.Trigger)
            {
                _controller.Stop("Trigger 条件不再满足。");
            }

            return;
        }

        if (current?.Origin == AwakeSessionOrigin.Trigger && current.TriggerName == rule.Name)
        {
            return;
        }

        StartSession(CreateTriggerSession(rule));
    }

    private TriggerRule BuildTriggerRuleFromControls()
    {
        var choice = _triggerConditionComboBox.SelectedItem as TriggerConditionChoice
            ?? TriggerConditionChoice.All[0];

        return new TriggerRule
        {
            Name = "Trigger v1",
            IsEnabled = _triggersEnabledCheckBox.Checked,
            MatchMode = TriggerMatchMode.All,
            PreventSystemSleep = _preventSleepCheckBox.Checked,
            KeepDisplayOn = _keepDisplayCheckBox.Checked,
            Conditions =
            [
                new TriggerCondition
                {
                    Kind = choice.Kind,
                    TextValue = _triggerProcessTextBox.Text,
                    ThresholdPercent = (int)_triggerBatteryThreshold.Value
                }
            ]
        };
    }

    private AwakeSession CreateTriggerSession(TriggerRule rule)
    {
        return new AwakeSession(
            AwakeSessionKind.Indefinite,
            DateTimeOffset.Now,
            null,
            null,
            rule.PreventSystemSleep,
            rule.KeepDisplayOn,
            _lowBatteryProtectionCheckBox.Checked,
            (int)_lowBatteryThreshold.Value,
            AwakeSessionOrigin.Trigger,
            rule.Name);
    }

    private void UpdateTriggerInputState()
    {
        var choice = _triggerConditionComboBox.SelectedItem as TriggerConditionChoice;
        var needsProcess = choice?.NeedsProcessName == true;
        var needsThreshold = choice?.NeedsBatteryThreshold == true;
        _triggerProcessTextBox.Enabled = needsProcess;
        _triggerBatteryThreshold.Enabled = needsThreshold;
    }

    private sealed record TriggerConditionChoice(string Label, TriggerConditionKind Kind, bool NeedsProcessName, bool NeedsBatteryThreshold)
    {
        public static readonly TriggerConditionChoice[] All =
        [
            new("进程正在运行", TriggerConditionKind.ProcessRunning, true, false),
            new("前台进程是", TriggerConditionKind.ForegroundProcess, true, false),
            new("已接入电源", TriggerConditionKind.AcConnected, false, false),
            new("未接入电源", TriggerConditionKind.AcDisconnected, false, false),
            new("电池高于阈值", TriggerConditionKind.BatteryAboveThreshold, false, true),
            new("电池低于阈值", TriggerConditionKind.BatteryBelowThreshold, false, true)
        ];

        public override string ToString() => Label;
    }
}
