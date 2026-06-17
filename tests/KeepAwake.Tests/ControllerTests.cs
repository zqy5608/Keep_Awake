using KeepAwake;

using static TestAssert;
using static TestSessions;

internal static class ControllerTests
{
    public static void LowBatteryStopsBeforeWakeLock()
    {
        var awake = new FakeAwakeStateService();
        var power = new FakePowerStatusProvider(new PowerStatusSnapshot(true, false, 19));
        using var controller = new AwakeController(awake, power);

        controller.Start(NewSession());

        True(controller.CurrentSession is null, "session should stop");
        True(!controller.IsKeepingAwake, "wake lock should be inactive");
        True(awake.ApplyCount == 0, "wake lock should not apply before low-battery stop");
    }

    public static void AcPowerIgnoresLowBatteryThreshold()
    {
        var awake = new FakeAwakeStateService();
        var power = new FakePowerStatusProvider(new PowerStatusSnapshot(true, true, 5));
        using var controller = new AwakeController(awake, power);

        controller.Start(NewSession());

        True(controller.CurrentSession is not null, "session should stay active on AC power");
        True(controller.IsKeepingAwake, "wake lock should be active");
        True(awake.ApplyCount > 0, "wake lock should apply");
    }

    public static void ControllerTogglesCurrentDisplayWake()
    {
        var awake = new FakeAwakeStateService();
        using var controller = new AwakeController(awake, new FakePowerStatusProvider(new PowerStatusSnapshot(false, true, null)));

        controller.Start(NewSession());
        controller.SetCurrentDisplayWake(false);

        True(controller.CurrentSession?.KeepDisplayOn == false, "current session should store display wake choice");
        True(awake.LastKeepDisplayOn == false, "wake service should receive updated display wake choice");
    }

    public static void ControllerSupportsEnglishStatusLanguage()
    {
        var previousLanguage = LanguageService.CurrentCode;
        LanguageService.CurrentCode = LanguageService.English;
        var awake = new FakeAwakeStateService();
        var power = new FakePowerStatusProvider(new PowerStatusSnapshot(false, true, null));
        try
        {
            using var controller = new AwakeController(awake, power);
            controller.Start(new AwakeSession(
                AwakeSessionKind.Indefinite,
                DateTimeOffset.Now,
                null,
                null,
                true,
                true));

            True(controller.StatusTitle == "Keeping awake", "English status title should be used");
            True(controller.StatusDetails.Contains("mode:", StringComparison.OrdinalIgnoreCase), "English status details should be used");
        }
        finally
        {
            LanguageService.CurrentCode = previousLanguage;
        }
    }

    public static void ControllerSupports12HourStatusTime()
    {
        var previousLanguage = LanguageService.CurrentCode;
        LanguageService.CurrentCode = LanguageService.Chinese;
        var awake = new FakeAwakeStateService();
        var power = new FakePowerStatusProvider(new PowerStatusSnapshot(false, true, null));
        try
        {
            using var controller = new AwakeController(awake, power) { Use24HourTime = false };
            var startedAt = new DateTimeOffset(DateTime.Today.AddHours(13).AddMinutes(5));

            controller.Start(new AwakeSession(
                AwakeSessionKind.Indefinite,
                startedAt,
                null,
                null,
                true,
                true));

            True(controller.StatusDetails.Contains("1:05", StringComparison.Ordinal), "12-hour status should show 1:05");
            True(!controller.StatusDetails.Contains("13:05", StringComparison.Ordinal), "12-hour status should not show 13:05");
        }
        finally
        {
            LanguageService.CurrentCode = previousLanguage;
        }
    }
}
