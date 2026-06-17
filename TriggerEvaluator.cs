namespace KeepAwake;

internal sealed class TriggerEvaluator(
    IProcessStatusProvider processStatusProvider,
    IForegroundProcessProvider foregroundProcessProvider,
    IPowerStatusProvider powerStatusProvider)
{
    public static TriggerEvaluator CreateDefault()
    {
        return new TriggerEvaluator(
            new WindowsProcessStatusProvider(),
            new WindowsForegroundProcessProvider(),
            new WindowsPowerStatusProvider());
    }

    public bool IsMatch(TriggerRule rule)
    {
        if (!rule.IsEnabled || rule.Conditions.Count == 0)
        {
            return false;
        }

        return rule.MatchMode == TriggerMatchMode.All
            ? rule.Conditions.All(IsMatch)
            : rule.Conditions.Any(IsMatch);
    }

    private bool IsMatch(TriggerCondition condition)
    {
        return condition.Kind switch
        {
            TriggerConditionKind.ProcessRunning => processStatusProvider.IsRunning(condition.TextValue),
            TriggerConditionKind.ForegroundProcess => foregroundProcessProvider.IsForeground(condition.TextValue),
            TriggerConditionKind.AcConnected => powerStatusProvider.GetCurrent().IsAcConnected,
            TriggerConditionKind.AcDisconnected => !powerStatusProvider.GetCurrent().IsAcConnected,
            TriggerConditionKind.BatteryAboveThreshold => BatteryPercentIs(condition, static (actual, threshold) => actual >= threshold),
            TriggerConditionKind.BatteryBelowThreshold => BatteryPercentIs(condition, static (actual, threshold) => actual <= threshold),
            _ => false
        };
    }

    private bool BatteryPercentIs(TriggerCondition condition, Func<int, int, bool> predicate)
    {
        var status = powerStatusProvider.GetCurrent();
        return status.IsBatteryPresent
            && status.BatteryPercent is { } percent
            && predicate(percent, condition.ThresholdPercent);
    }
}
