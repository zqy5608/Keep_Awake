using KeepAwake;

var tests = new (string Name, Action Test)[]
{
    ("low battery stops before wake lock", LowBatteryStopsBeforeWakeLock),
    ("ac power ignores low battery threshold", AcPowerIgnoresLowBatteryThreshold)
};

var failed = 0;
foreach (var (name, test) in tests)
{
    try
    {
        test();
        Console.WriteLine($"PASS {name}");
    }
    catch (Exception ex)
    {
        failed++;
        Console.Error.WriteLine($"FAIL {name}: {ex.Message}");
    }
}

if (failed > 0)
{
    Environment.ExitCode = 1;
}

static void LowBatteryStopsBeforeWakeLock()
{
    var awake = new FakeAwakeStateService();
    var power = new FakePowerStatusProvider(new PowerStatusSnapshot(true, false, 19));
    using var controller = new AwakeController(awake, power);

    controller.Start(NewSession());

    Assert(controller.CurrentSession is null, "session should stop");
    Assert(!controller.IsKeepingAwake, "wake lock should be inactive");
    Assert(awake.ApplyCount == 0, "wake lock should not apply before low-battery stop");
}

static void AcPowerIgnoresLowBatteryThreshold()
{
    var awake = new FakeAwakeStateService();
    var power = new FakePowerStatusProvider(new PowerStatusSnapshot(true, true, 5));
    using var controller = new AwakeController(awake, power);

    controller.Start(NewSession());

    Assert(controller.CurrentSession is not null, "session should stay active on AC power");
    Assert(controller.IsKeepingAwake, "wake lock should be active");
    Assert(awake.ApplyCount > 0, "wake lock should apply");
}

static AwakeSession NewSession()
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

static void Assert(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

internal sealed class FakeAwakeStateService : IAwakeStateService
{
    public int ApplyCount { get; private set; }

    public void Apply(bool preventSystemSleep, bool keepDisplayOn)
    {
        ApplyCount++;
    }

    public void Release()
    {
    }
}

internal sealed class FakePowerStatusProvider(PowerStatusSnapshot snapshot) : IPowerStatusProvider
{
    public PowerStatusSnapshot GetCurrent() => snapshot;
}
