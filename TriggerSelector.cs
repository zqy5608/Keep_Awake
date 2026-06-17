namespace KeepAwake;

internal static class TriggerSelector
{
    public static TriggerRule? FirstMatching(IEnumerable<TriggerRule> rules, TriggerEvaluator evaluator)
    {
        return rules.FirstOrDefault(evaluator.IsMatch);
    }
}
