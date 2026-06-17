namespace KeepAwake;

internal sealed partial class MainForm
{
    private Control BuildTriggerPanel()
    {
        var group = new GroupBox
        {
            Text = "Triggers",
            Dock = DockStyle.Fill,
            AutoSize = true,
            Padding = new Padding(14),
            Margin = new Padding(0, 12, 0, 0)
        };

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 2, RowCount = 2 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        _triggersEnabledCheckBox.Text = T("启用 Trigger", "Enable Triggers");
        _triggersEnabledCheckBox.AutoSize = true;
        root.Controls.Add(_triggersEnabledCheckBox, 0, 0);
        root.SetColumnSpan(_triggersEnabledCheckBox, 2);
        root.Controls.Add(BuildTriggerRuleListPanel(), 0, 1);
        root.Controls.Add(BuildTriggerDetailPanel(), 1, 1);
        group.Controls.Add(root);
        return group;
    }

    private Control BuildTriggerRuleListPanel()
    {
        var panel = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Margin = new Padding(0, 8, 16, 0)
        };

        _triggerRulesListBox.Width = 210;
        _triggerRulesListBox.Height = 116;
        _triggerRulesListBox.SelectedIndexChanged += (_, _) => LoadSelectedTriggerRule();

        var buttons = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
        buttons.Controls.Add(NewSmallButton(T("新增", "Add"), (_, _) => AddTriggerRule()));
        buttons.Controls.Add(NewSmallButton(T("删除", "Remove"), (_, _) => RemoveSelectedTriggerRule()));

        _triggerHitCountLabel.AutoSize = true;
        _triggerHitCountLabel.Margin = new Padding(0, 4, 0, 0);

        panel.Controls.Add(_triggerRulesListBox);
        panel.Controls.Add(buttons);
        panel.Controls.Add(_triggerHitCountLabel);
        return panel;
    }

    private Control BuildTriggerDetailPanel()
    {
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 4, RowCount = 5, Margin = new Padding(0, 8, 0, 0) };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        _triggerNameTextBox.Width = 180;
        _triggerNameTextBox.TextChanged += (_, _) => UpdateSelectedTriggerRuleFromControls();
        _triggerRuleEnabledCheckBox.Text = T("启用此规则", "Enable this rule");
        _triggerRuleEnabledCheckBox.AutoSize = true;
        _triggerRuleEnabledCheckBox.CheckedChanged += (_, _) => UpdateSelectedTriggerRuleFromControls();
        _triggerMatchModeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _triggerMatchModeComboBox.Width = 120;
        _triggerMatchModeComboBox.Items.AddRange(TriggerMatchModeChoice.All);
        _triggerMatchModeComboBox.SelectedIndexChanged += (_, _) => UpdateSelectedTriggerRuleFromControls();
        _triggerPriority.Minimum = -100;
        _triggerPriority.Maximum = 100;
        _triggerPriority.Width = 64;
        _triggerPriority.ValueChanged += (_, _) => UpdateSelectedTriggerRuleFromControls();
        _triggerConflictComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _triggerConflictComboBox.Width = 150;
        _triggerConflictComboBox.Items.AddRange(TriggerConflictPolicyChoice.All);
        _triggerConflictComboBox.SelectedIndexChanged += (_, _) => UpdateSelectedTriggerRuleFromControls();

        _triggerConditionsListBox.Width = 260;
        _triggerConditionsListBox.Height = 84;
        _triggerConditionsListBox.SelectedIndexChanged += (_, _) => LoadSelectedTriggerCondition();

        var conditionButtons = BuildTriggerConditionButtons();
        var conditionEditor = BuildTriggerConditionEditor();
        panel.Controls.Add(NewLabel(T("名称", "Name")), 0, 0);
        panel.Controls.Add(_triggerNameTextBox, 1, 0);
        panel.Controls.Add(_triggerRuleEnabledCheckBox, 2, 0);
        panel.Controls.Add(_triggerMatchModeComboBox, 3, 0);
        panel.Controls.Add(NewLabel(T("优先级", "Priority")), 0, 1);
        panel.Controls.Add(_triggerPriority, 1, 1);
        panel.Controls.Add(NewLabel(T("冲突", "Conflict")), 2, 1);
        panel.Controls.Add(_triggerConflictComboBox, 3, 1);
        panel.Controls.Add(NewLabel(T("条件", "Conditions")), 0, 2);
        panel.Controls.Add(_triggerConditionsListBox, 1, 2);
        panel.SetColumnSpan(_triggerConditionsListBox, 3);
        panel.Controls.Add(conditionButtons, 1, 3);
        panel.SetColumnSpan(conditionButtons, 3);
        panel.Controls.Add(conditionEditor, 1, 4);
        panel.SetColumnSpan(conditionEditor, 3);
        return panel;
    }

    private Control BuildTriggerConditionButtons()
    {
        var buttons = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
        buttons.Controls.Add(NewSmallButton(T("新增条件", "Add condition"), (_, _) => AddTriggerCondition()));
        buttons.Controls.Add(NewSmallButton(T("删除条件", "Remove condition"), (_, _) => RemoveSelectedTriggerCondition()));
        return buttons;
    }

    private Control BuildTriggerConditionEditor()
    {
        var panel = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = true };

        _triggerConditionComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _triggerConditionComboBox.Width = 150;
        _triggerConditionComboBox.Items.AddRange(TriggerConditionChoice.All);
        _triggerConditionComboBox.SelectedIndexChanged += (_, _) =>
        {
            UpdateTriggerInputState();
            UpdateSelectedTriggerConditionFromControls();
        };

        _triggerProcessTextBox.Width = 180;
        _triggerProcessTextBox.PlaceholderText = T("进程名，如 Code.exe", "Process name, such as Code.exe");
        _triggerProcessTextBox.TextChanged += (_, _) => UpdateSelectedTriggerConditionFromControls();

        _triggerBatteryThreshold.Minimum = 1;
        _triggerBatteryThreshold.Maximum = 100;
        _triggerBatteryThreshold.Value = 50;
        _triggerBatteryThreshold.Width = 64;
        _triggerBatteryThreshold.ValueChanged += (_, _) => UpdateSelectedTriggerConditionFromControls();

        panel.Controls.Add(_triggerConditionComboBox);
        panel.Controls.Add(_triggerProcessTextBox);
        panel.Controls.Add(_triggerBatteryThreshold);
        _triggerThresholdSuffixLabel.AutoSize = true;
        _triggerThresholdSuffixLabel.Margin = new Padding(0, 5, 0, 0);
        panel.Controls.Add(_triggerThresholdSuffixLabel);
        return panel;
    }

    private void HandleTriggers()
    {
        var current = _controller.CurrentSession;
        UpdateSelectedTriggerRuleFromControls();
        UpdateSelectedTriggerConditionFromControls();
        var activeRule = _triggersEnabledCheckBox.Checked
            ? TriggerSelector.BestMatching(_triggerRules, _triggerEvaluator)
            : null;

        if (activeRule is null)
        {
            if (current?.Origin == AwakeSessionOrigin.Trigger)
            {
                StopSession(T("Trigger 条件不再满足。", "Trigger conditions no longer match."));
            }

            return;
        }

        if (current?.Origin == AwakeSessionOrigin.Manual && !TriggerSelector.CanStartDuringManualSession(activeRule))
        {
            return;
        }

        if (current?.Origin == AwakeSessionOrigin.Trigger && current.TriggerName == activeRule.Name)
        {
            return;
        }

        activeRule.RecordHit();
        _triggerRulesListBox.Refresh();
        UpdateTriggerHitCountLabel(activeRule);
        PersistTriggerStats();
        StartSession(CreateTriggerSession(activeRule));
    }

    private void UpdateTriggerHitCountLabel(TriggerRule? rule)
    {
        _triggerHitCountLabel.Text = rule is null
            ? T("命中 0 次", "Hits: 0")
            : T($"命中 {rule.HitCount} 次", $"Hits: {rule.HitCount}");
    }

    private void PersistTriggerStats()
    {
        _settings.TriggersEnabled = _triggersEnabledCheckBox.Checked;
        _settings.Triggers = [.. _triggerRules];
        _settingsStore.Save(_settings);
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

    private static Label NewLabel(string text)
    {
        return new Label { Text = text, AutoSize = true, Margin = new Padding(0, 6, 8, 0) };
    }

    private static Button NewSmallButton(string text, EventHandler click)
    {
        var button = new Button { Text = text, AutoSize = true };
        button.Click += click;
        return button;
    }
}
