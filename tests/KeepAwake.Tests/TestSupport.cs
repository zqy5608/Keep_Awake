using KeepAwake;

internal static class TestAssert
{
    public static void True(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}

internal static class TestSessions
{
    public static AwakeSession NewSession()
    {
        return new AwakeSession(
            AwakeSessionKind.Indefinite,
            DateTimeOffset.Now,
            null,
            null,
            true,
            true,
            LowBatteryProtectionEnabled: true,
            LowBatteryThresholdPercent: 20);
    }
}
