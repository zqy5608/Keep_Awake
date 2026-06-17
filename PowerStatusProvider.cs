using System.Runtime.InteropServices;

namespace KeepAwake;

internal interface IPowerStatusProvider
{
    PowerStatusSnapshot GetCurrent();
}

internal sealed record PowerStatusSnapshot(
    bool IsBatteryPresent,
    bool IsAcConnected,
    int? BatteryPercent,
    bool IsCharging = false,
    bool IsEnergySaverEnabled = false);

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
            percent,
            status.BatteryChargeStatus.HasFlag(BatteryChargeStatus.Charging),
            SystemPowerStatusReader.IsEnergySaverEnabled());
    }
}

internal static class SystemPowerStatusReader
{
    public static bool IsEnergySaverEnabled()
    {
        return GetSystemPowerStatus(out var status) && status.SystemStatusFlag == 1;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetSystemPowerStatus(out SystemPowerStatus status);

    private struct SystemPowerStatus
    {
        public byte AcLineStatus;
        public byte BatteryFlag;
        public byte BatteryLifePercent;
        public byte SystemStatusFlag;
        public int BatteryLifeTime;
        public int BatteryFullLifeTime;
    }
}
