using KeepAwake;

var tests = new (string Name, Action Test)[]
{
    ("low battery stops before wake lock", LowBatteryStopsBeforeWakeLock),
    ("ac power ignores low battery threshold", AcPowerIgnoresLowBatteryThreshold),
    ("corrupt settings fall back to defaults", CorruptSettingsFallBackToDefaults)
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

static void CorruptSettingsFallBackToDefaults()
{
    var path = Path.Combine(
        Path.GetTempPath(),
        "KeepAwake.Tests",
        Guid.NewGuid().ToString("N"),
        "settings.json");
    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
    File.WriteAllText(path, "{ bad json");

    var settings = new AppSettingsStore(path).Load();

    Assert(settings.PreventSystemSleep, "prevent sleep default should be true");
    Assert(settings.KeepDisplayOn, "display default should be true");
    Assert(settings.CloseToTray, "close to tray default should be true");
    Assert(settings.LowBatteryProtectionEnabled, "low battery default should be true");
    Assert(settings.LowBatteryThresholdPercent == 20, "low battery threshold default should be 20");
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
