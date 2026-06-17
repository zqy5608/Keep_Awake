namespace KeepAwake;

internal sealed partial class MainForm
{
    private sealed record TriggerRuleListItem(TriggerRule Rule)
    {
        public override string ToString() => $"{(Rule.IsEnabled ? "启用" : "停用")} - {Rule.Name}";
    }

    private sealed record TriggerConditionListItem(TriggerCondition Condition)
    {
        public override string ToString()
        {
            var label = TriggerConditionChoice.LabelFor(Condition.Kind);
            var value = string.IsNullOrWhiteSpace(Condition.TextValue) ? string.Empty : $" {Condition.TextValue}";
            var threshold = Condition.Kind is TriggerConditionKind.BatteryAboveThreshold or TriggerConditionKind.BatteryBelowThreshold
                ? $" {Condition.ThresholdPercent}%"
                : string.Empty;
            return $"{label}{value}{threshold}";
        }
    }

    private sealed record TriggerMatchModeChoice(string Label, TriggerMatchMode Mode)
    {
        public static readonly TriggerMatchModeChoice[] All =
        [
            new("全部满足", TriggerMatchMode.All),
            new("任一满足", TriggerMatchMode.Any)
        ];

        public static TriggerMatchModeChoice FromMode(TriggerMatchMode mode)
        {
            return All.First(item => item.Mode == mode);
        }

        public override string ToString() => Label;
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

        public static TriggerConditionChoice FromKind(TriggerConditionKind kind)
        {
            return All.FirstOrDefault(item => item.Kind == kind) ?? All[0];
        }

        public static string LabelFor(TriggerConditionKind kind)
        {
            return FromKind(kind).Label;
        }

        public override string ToString() => Label;
    }
}
