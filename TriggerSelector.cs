namespace KeepAwake;

internal static class TriggerSelector
{
    public static TriggerRule? FirstMatching(IEnumerable<TriggerRule> rules, TriggerEvaluator evaluator)
    {
        return BestMatching(rules, evaluator);
    }

    public static TriggerRule? BestMatching(IEnumerable<TriggerRule> rules, TriggerEvaluator evaluator)
    {
        return rules
            .Where(evaluator.IsMatch)
            .OrderByDescending(rule => rule.Priority)
            .FirstOrDefault();
    }

    public static bool CanStartDuringManualSession(TriggerRule rule)
    {
        return rule.ConflictPolicy == TriggerConflictPolicy.OverrideManualSession;
    }
}
