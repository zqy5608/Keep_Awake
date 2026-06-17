using KeepAwake;

using static TestAssert;
using static TriggerTestFactory;

internal static class PowerTriggerTests
{
    public static void TriggerPowerStateConditionsMatch()
    {
        var evaluator = NewTriggerEvaluator(power: new PowerStatusSnapshot(
            IsBatteryPresent: true,
            IsAcConnected: true,
            BatteryPercent: 80,
            IsCharging: true,
            IsEnergySaverEnabled: true));
        var rule = new TriggerRule
        {
            MatchMode = TriggerMatchMode.All,
            Conditions =
            [
                new TriggerCondition { Kind = TriggerConditionKind.BatteryCharging },
                new TriggerCondition { Kind = TriggerConditionKind.EnergySaverEnabled }
            ]
        };

        True(evaluator.IsMatch(rule), "charging and energy saver conditions should match power snapshot");
    }
}
