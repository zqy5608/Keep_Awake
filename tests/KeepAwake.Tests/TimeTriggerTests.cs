using KeepAwake;

using static TestAssert;
using static TriggerTestFactory;

internal static class TimeTriggerTests
{
    public static void TriggerIdleAndTimeWindowConditionsMatch()
    {
        var evaluator = NewTriggerEvaluator(idleEnough: true, inTimeWindow: true);
        var rule = new TriggerRule
        {
            MatchMode = TriggerMatchMode.All,
            Conditions =
            [
                new TriggerCondition { Kind = TriggerConditionKind.SystemIdleAboveThreshold, ThresholdPercent = 15 },
                new TriggerCondition { Kind = TriggerConditionKind.TimeWindowActive, TextValue = "09:00-18:00" }
            ]
        };

        True(evaluator.IsMatch(rule), "idle and time-window conditions should match configured fakes");
    }

    public static void TimeWindowMatcherHandlesMidnight()
    {
        True(TimeWindowMatcher.IsActive(new TimeOnly(23, 30), "22:00-06:00"), "late time should match cross-midnight window");
        True(TimeWindowMatcher.IsActive(new TimeOnly(5, 30), "22:00-06:00"), "early time should match cross-midnight window");
        True(!TimeWindowMatcher.IsActive(new TimeOnly(12, 0), "22:00-06:00"), "midday should not match cross-midnight window");
    }
}
