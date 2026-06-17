namespace KeepAwake;

internal sealed partial class MainForm
{
    private sealed record TriggerRuleListItem(TriggerRule Rule)
    {
        public override string ToString() => $"{(Rule.IsEnabled ? "启用" : "停用")} - {Rule.Name}";
    }

    private sealed record TriggerConditionListItem(TriggerCondition Condition)
    {
        public override string ToString()
        {
            var label = TriggerConditionChoice.LabelFor(Condition.Kind);
            var value = string.IsNullOrWhiteSpace(Condition.TextValue) ? string.Empty : $" {Condition.TextValue}";
            var choice = TriggerConditionChoice.FromKind(Condition.Kind);
            var threshold = choice.NeedsThreshold
                ? $" {Condition.ThresholdPercent}{choice.ThresholdSuffix}"
                : string.Empty;
            return $"{label}{value}{threshold}";
        }
    }

    private sealed record TriggerMatchModeChoice(string Label, TriggerMatchMode Mode)
    {
        public static readonly TriggerMatchModeChoice[] All =
        [
            new("全部满足", TriggerMatchMode.All),
            new("任一满足", TriggerMatchMode.Any)
        ];

        public static TriggerMatchModeChoice FromMode(TriggerMatchMode mode)
        {
            return All.First(item => item.Mode == mode);
        }

        public override string ToString() => Label;
    }

    private sealed record TriggerConditionChoice(
        string Label,
        TriggerConditionKind Kind,
        bool NeedsTextValue,
        bool NeedsThreshold,
        string PlaceholderText,
        string ThresholdSuffix)
    {
        public static readonly TriggerConditionChoice[] All =
        [
            new("进程正在运行", TriggerConditionKind.ProcessRunning, true, false, "进程名，如 Code.exe", string.Empty),
            new("前台进程是", TriggerConditionKind.ForegroundProcess, true, false, "进程名，如 Code.exe", string.Empty),
            new("已接入电源", TriggerConditionKind.AcConnected, false, false, string.Empty, string.Empty),
            new("未接入电源", TriggerConditionKind.AcDisconnected, false, false, string.Empty, string.Empty),
            new("电池高于阈值", TriggerConditionKind.BatteryAboveThreshold, false, true, string.Empty, "%"),
            new("电池低于阈值", TriggerConditionKind.BatteryBelowThreshold, false, true, string.Empty, "%"),
            new("拥有本机 IP", TriggerConditionKind.LocalIpAddressPresent, true, false, "IP，如 192.168.1.10", string.Empty),
            new("使用 DNS", TriggerConditionKind.DnsServerPresent, true, false, "DNS IP，如 1.1.1.1", string.Empty),
            new("网络接口在线", TriggerConditionKind.NetworkInterfaceOnline, true, false, "接口名，如 Wi-Fi", string.Empty),
            new("外接显示器已连接", TriggerConditionKind.ExternalDisplayConnected, false, false, string.Empty, string.Empty),
            new("磁盘已挂载", TriggerConditionKind.DriveMounted, true, false, "盘符，如 D:", string.Empty),
            new("CPU 高于阈值", TriggerConditionKind.CpuUsageAboveThreshold, false, true, string.Empty, "%"),
            new("GPU 高于阈值", TriggerConditionKind.GpuUsageAboveThreshold, false, true, string.Empty, "%"),
            new("磁盘读写高于阈值", TriggerConditionKind.DiskThroughputAboveThreshold, false, true, string.Empty, " MB/s"),
            new("网络吞吐高于阈值", TriggerConditionKind.NetworkThroughputAboveThreshold, false, true, string.Empty, " MB/s"),
            new("USB 设备已连接", TriggerConditionKind.UsbDeviceConnected, true, false, "可留空，或填设备名/ID", string.Empty),
            new("Bluetooth 设备已连接", TriggerConditionKind.BluetoothDeviceConnected, true, false, "可留空，或填设备名/ID", string.Empty),
            new("音频设备可用", TriggerConditionKind.AudioDeviceAvailable, true, false, "可留空，或填设备名/ID", string.Empty)
        ];

        public static TriggerConditionChoice FromKind(TriggerConditionKind kind)
        {
            return All.FirstOrDefault(item => item.Kind == kind) ?? All[0];
        }

        public static string LabelFor(TriggerConditionKind kind)
        {
            return FromKind(kind).Label;
        }

        public override string ToString() => Label;
    }
}
