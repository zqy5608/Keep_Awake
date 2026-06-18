namespace KeepAwake;

internal sealed partial class MainForm
{
    private void LoadTriggerRulesFromSettings()
    {
        _triggerRules.Clear();
        foreach (var trigger in _settings.Triggers)
        {
            trigger.Normalize();
            _triggerRules.Add(trigger);
        }

        if (_triggerRules.Count == 0)
        {
            _triggerRules.Add(new TriggerRule());
        }

        _triggersEnabledCheckBox.Checked = _settings.TriggersEnabled;
        RefreshTriggerRuleList(0);
    }

    private void SaveTriggerRulesToSettings()
    {
        UpdateSelectedTriggerRuleFromControls();
        UpdateSelectedTriggerConditionFromControls();
        _settings.TriggersEnabled = _triggersEnabledCheckBox.Checked;
        _settings.Triggers = _triggerRules.Count == 0 ? [new TriggerRule()] : [.. _triggerRules];
    }

    private void AddTriggerRule()
    {
        var rule = new TriggerRule { Name = $"Trigger {_triggerRules.Count + 1}" };
        _triggerRules.Add(rule);
        RefreshTriggerRuleList(_triggerRules.Count - 1);
    }

    private void RemoveSelectedTriggerRule()
    {
        var index = _triggerRulesListBox.SelectedIndex;
        if (index < 0)
        {
            return;
        }

        _triggerRules.RemoveAt(index);
        if (_triggerRules.Count == 0)
        {
            _triggerRules.Add(new TriggerRule());
        }

        RefreshTriggerRuleList(Math.Min(index, _triggerRules.Count - 1));
    }

    private void AddTriggerCondition()
    {
        var rule = SelectedTriggerRule;
        if (rule is null)
        {
            return;
        }

        rule.Conditions.Add(new TriggerCondition());
        RefreshTriggerConditionList(rule.Conditions.Count - 1);
    }

    private void RemoveSelectedTriggerCondition()
    {
        var rule = SelectedTriggerRule;
        var index = _triggerConditionsListBox.SelectedIndex;
        if (rule is null || index < 0)
        {
            return;
        }

        rule.Conditions.RemoveAt(index);
        if (rule.Conditions.Count == 0)
        {
            rule.Conditions.Add(new TriggerCondition());
        }

        RefreshTriggerConditionList(Math.Min(index, rule.Conditions.Count - 1));
    }

    private void RefreshTriggerRuleList(int selectedIndex)
    {
        _updatingTriggerEditor = true;
        _triggerRulesListBox.Items.Clear();
        foreach (var rule in _triggerRules)
        {
            _triggerRulesListBox.Items.Add(new TriggerRuleListItem(rule));
        }

        _triggerRulesListBox.SelectedIndex = _triggerRulesListBox.Items.Count == 0 ? -1 : selectedIndex;
        _updatingTriggerEditor = false;
        LoadSelectedTriggerRule();
    }

    private void RefreshTriggerConditionList(int selectedIndex)
    {
        var rule = SelectedTriggerRule;
        _updatingTriggerEditor = true;
        _triggerConditionsListBox.Items.Clear();
        foreach (var condition in rule?.Conditions ?? [])
        {
            _triggerConditionsListBox.Items.Add(new TriggerConditionListItem(condition));
        }

        _triggerConditionsListBox.SelectedIndex = _triggerConditionsListBox.Items.Count == 0 ? -1 : selectedIndex;
        _updatingTriggerEditor = false;
        LoadSelectedTriggerCondition();
    }

    private void LoadSelectedTriggerRule()
    {
        if (_updatingTriggerEditor)
        {
            return;
        }

        var rule = SelectedTriggerRule;
        _updatingTriggerEditor = true;
        _triggerNameTextBox.Text = rule?.Name ?? string.Empty;
        _triggerRuleEnabledCheckBox.Checked = rule?.IsEnabled == true;
        _triggerMatchModeComboBox.SelectedItem = TriggerMatchModeChoice.FromMode(rule?.MatchMode ?? TriggerMatchMode.All);
        _triggerPriority.Value = ClampToRange(rule?.Priority ?? 0, _triggerPriority);
        _triggerConflictComboBox.SelectedItem = TriggerConflictPolicyChoice.FromPolicy(rule?.ConflictPolicy ?? TriggerConflictPolicy.KeepManualSession);
        UpdateTriggerHitCountLabel(rule);
        _updatingTriggerEditor = false;
        RefreshTriggerConditionList(0);
    }

    private void LoadSelectedTriggerCondition()
    {
        var condition = SelectedTriggerCondition;
        var choice = TriggerConditionChoice.FromKind(condition?.Kind ?? TriggerConditionKind.ProcessRunning);
        _updatingTriggerEditor = true;
        _triggerConditionComboBox.SelectedItem = choice;
        _triggerProcessTextBox.Text = condition?.TextValue ?? string.Empty;
        _triggerBatteryThreshold.Value = ClampToRange(condition?.ThresholdPercent ?? 50, _triggerBatteryThreshold);
        _updatingTriggerEditor = false;
        UpdateTriggerInputState();
    }

    private void UpdateSelectedTriggerRuleFromControls()
    {
        var rule = SelectedTriggerRule;
        if (_updatingTriggerEditor || rule is null)
        {
            return;
        }

        rule.Name = string.IsNullOrWhiteSpace(_triggerNameTextBox.Text) ? "Trigger" : _triggerNameTextBox.Text.Trim();
        rule.IsEnabled = _triggerRuleEnabledCheckBox.Checked;
        rule.MatchMode = (_triggerMatchModeComboBox.SelectedItem as TriggerMatchModeChoice)?.Mode ?? TriggerMatchMode.All;
        rule.Priority = (int)_triggerPriority.Value;
        rule.ConflictPolicy = (_triggerConflictComboBox.SelectedItem as TriggerConflictPolicyChoice)?.Policy ?? TriggerConflictPolicy.KeepManualSession;
        rule.PreventSystemSleep = _preventSleepCheckBox.Checked;
        rule.KeepDisplayOn = _keepDisplayCheckBox.Checked;
        _triggerRulesListBox.Refresh();
    }

    private void UpdateSelectedTriggerConditionFromControls()
    {
        var condition = SelectedTriggerCondition;
        if (_updatingTriggerEditor || condition is null)
        {
            return;
        }

        var choice = _triggerConditionComboBox.SelectedItem as TriggerConditionChoice ?? TriggerConditionChoice.All[0];
        condition.Kind = choice.Kind;
        condition.TextValue = _triggerProcessTextBox.Text;
        condition.ThresholdPercent = (int)_triggerBatteryThreshold.Value;
        _triggerConditionsListBox.Refresh();
    }

    private void UpdateTriggerInputState()
    {
        var choice = _triggerConditionComboBox.SelectedItem as TriggerConditionChoice;
        _triggerProcessTextBox.Visible = choice?.NeedsTextValue == true;
        _triggerProcessTextBox.PlaceholderText = choice?.PlaceholderText ?? string.Empty;
        _triggerBatteryThreshold.Visible = choice?.NeedsThreshold == true;
        _triggerThresholdSuffixLabel.Visible = choice?.NeedsThreshold == true;
        _triggerThresholdSuffixLabel.Text = choice?.ThresholdSuffix ?? string.Empty;
    }

    private TriggerRule? SelectedTriggerRule => (_triggerRulesListBox.SelectedItem as TriggerRuleListItem)?.Rule;

    private TriggerCondition? SelectedTriggerCondition => (_triggerConditionsListBox.SelectedItem as TriggerConditionListItem)?.Condition;
}
