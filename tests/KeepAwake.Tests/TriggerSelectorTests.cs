using KeepAwake;

using static TestAssert;
using static TriggerTestFactory;

internal static class TriggerSelectorTests
{
    public static void TriggerSelectorPrefersHighestPriority()
    {
        var evaluator = NewTriggerEvaluator(processes: ["ffmpeg"]);
        var low = MatchingRule("low", 0);
        var high = MatchingRule("high", 5);

        var selected = TriggerSelector.BestMatching([low, high], evaluator);

        True(ReferenceEquals(high, selected), "selector should choose the highest-priority matching rule");
    }

    public static void TriggerSelectorKeepsOrderForPriorityTies()
    {
        var evaluator = NewTriggerEvaluator(processes: ["ffmpeg"]);
        var first = MatchingRule("first", 2);
        var second = MatchingRule("second", 2);

        var selected = TriggerSelector.BestMatching([first, second], evaluator);

        True(ReferenceEquals(first, selected), "selector should keep list order when priorities tie");
    }

    public static void TriggerConflictPolicyControlsManualOverride()
    {
        var keepManual = new TriggerRule { ConflictPolicy = TriggerConflictPolicy.KeepManualSession };
        var overrideManual = new TriggerRule { ConflictPolicy = TriggerConflictPolicy.OverrideManualSession };

        True(!TriggerSelector.CanStartDuringManualSession(keepManual), "default policy should keep manual sessions");
        True(TriggerSelector.CanStartDuringManualSession(overrideManual), "override policy should allow trigger start");
    }

    private static TriggerRule MatchingRule(string name, int priority)
    {
        return new TriggerRule
        {
            Name = name,
            Priority = priority,
            Conditions = [new TriggerCondition { Kind = TriggerConditionKind.ProcessRunning, TextValue = "ffmpeg" }]
        };
    }
}
