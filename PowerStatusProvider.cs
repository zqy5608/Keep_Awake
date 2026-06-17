namespace KeepAwake;

internal interface IPowerStatusProvider
{
    PowerStatusSnapshot GetCurrent();
}

internal sealed record PowerStatusSnapshot(
    bool IsBatteryPresent,
    bool IsAcConnected,
    int? BatteryPercent);

internal sealed class WindowsPowerStatusProvider : IPowerStatusProvider
{
    public PowerStatusSnapshot GetCurrent()
    {
        var status = SystemInformation.PowerStatus;
        var hasBattery = !status.BatteryChargeStatus.HasFlag(BatteryChargeStatus.NoSystemBattery);
        var percent = hasBattery
            ? Math.Clamp((int)Math.Round(status.BatteryLifePercent * 100), 0, 100)
            : null as int?;

        return new PowerStatusSnapshot(
            hasBattery,
            status.PowerLineStatus == PowerLineStatus.Online,
            percent);
    }
}
