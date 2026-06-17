namespace KeepAwake;

internal sealed partial class MainForm
{
    private sealed record TriggerRuleListItem(TriggerRule Rule)
    {
        public override string ToString()
        {
            var state = Rule.IsEnabled ? T("启用", "On") : T("停用", "Off");
            var hits = T($"命中 {Rule.HitCount}", $"Hits {Rule.HitCount}");
            return $"{state} - P{Rule.Priority} - {Rule.Name} ({hits})";
        }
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
            new(T("全部满足", "All"), TriggerMatchMode.All),
            new(T("任一满足", "Any"), TriggerMatchMode.Any)
        ];

        public static TriggerMatchModeChoice FromMode(TriggerMatchMode mode)
        {
            return All.First(item => item.Mode == mode);
        }

        public override string ToString() => Label;
    }

    private sealed record TriggerConflictPolicyChoice(string Label, TriggerConflictPolicy Policy)
    {
        public static readonly TriggerConflictPolicyChoice[] All =
        [
            new(T("保留手动会话", "Keep manual session"), TriggerConflictPolicy.KeepManualSession),
            new(T("覆盖手动会话", "Override manual session"), TriggerConflictPolicy.OverrideManualSession)
        ];

        public static TriggerConflictPolicyChoice FromPolicy(TriggerConflictPolicy policy)
        {
            return All.First(item => item.Policy == policy);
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
            new(T("进程正在运行", "Process is running"), TriggerConditionKind.ProcessRunning, true, false, T("进程名，如 Code.exe", "Process name, such as Code.exe"), string.Empty),
            new(T("前台进程是", "Foreground process is"), TriggerConditionKind.ForegroundProcess, true, false, T("进程名，如 Code.exe", "Process name, such as Code.exe"), string.Empty),
            new(T("窗口标题包含", "Window title contains"), TriggerConditionKind.WindowTitleMatches, true, false, T("标题片段，如 Render", "Title fragment, such as Render"), string.Empty),
            new(T("命令行包含", "Command line contains"), TriggerConditionKind.CommandLineMatches, true, false, T("参数片段，如 --export", "Argument fragment, such as --export"), string.Empty),
            new(T("Windows 服务正在运行", "Windows service is running"), TriggerConditionKind.ServiceRunning, true, false, T("服务名，如 Spooler", "Service name, such as Spooler"), string.Empty),
            new(T("已接入电源", "AC connected"), TriggerConditionKind.AcConnected, false, false, string.Empty, string.Empty),
            new(T("未接入电源", "AC disconnected"), TriggerConditionKind.AcDisconnected, false, false, string.Empty, string.Empty),
            new(T("电池正在充电", "Battery is charging"), TriggerConditionKind.BatteryCharging, false, false, string.Empty, string.Empty),
            new(T("节能模式开启", "Energy saver is on"), TriggerConditionKind.EnergySaverEnabled, false, false, string.Empty, string.Empty),
            new(T("电池高于阈值", "Battery above threshold"), TriggerConditionKind.BatteryAboveThreshold, false, true, string.Empty, "%"),
            new(T("电池低于阈值", "Battery below threshold"), TriggerConditionKind.BatteryBelowThreshold, false, true, string.Empty, "%"),
            new(T("拥有本机 IP", "Local IP present"), TriggerConditionKind.LocalIpAddressPresent, true, false, T("IP，如 192.168.1.10", "IP, such as 192.168.1.10"), string.Empty),
            new(T("使用 DNS", "DNS server present"), TriggerConditionKind.DnsServerPresent, true, false, T("DNS IP，如 1.1.1.1", "DNS IP, such as 1.1.1.1"), string.Empty),
            new(T("网络接口在线", "Network interface online"), TriggerConditionKind.NetworkInterfaceOnline, true, false, T("接口名，如 Wi-Fi", "Interface name, such as Wi-Fi"), string.Empty),
            new(T("连接 Wi-Fi", "Connected Wi-Fi SSID"), TriggerConditionKind.WifiSsidConnected, true, false, T("Wi-Fi 名称", "Wi-Fi SSID"), string.Empty),
            new(T("VPN 已连接", "VPN connected"), TriggerConditionKind.VpnConnected, true, false, T("可留空，或填 VPN 名称", "Blank for any, or enter VPN name"), string.Empty),
            new(T("外接显示器已连接", "External display connected"), TriggerConditionKind.ExternalDisplayConnected, false, false, string.Empty, string.Empty),
            new(T("显示器处于扩展模式", "Display is extended"), TriggerConditionKind.DisplayExtended, false, false, string.Empty, string.Empty),
            new(T("显示器处于镜像模式", "Display is mirrored"), TriggerConditionKind.DisplayMirrored, false, false, string.Empty, string.Empty),
            new(T("磁盘已挂载", "Drive mounted"), TriggerConditionKind.DriveMounted, true, false, T("盘符，如 D:", "Drive letter, such as D:"), string.Empty),
            new(T("文件存在", "File exists"), TriggerConditionKind.FileExists, true, false, T("完整文件路径", "Full file path"), string.Empty),
            new(T("文件缺失", "File is missing"), TriggerConditionKind.FileMissing, true, false, T("完整文件路径", "Full file path"), string.Empty),
            new(T("文件最近变化", "File changed recently"), TriggerConditionKind.FileChangedRecently, true, true, T("完整文件路径", "Full file path"), T(" 秒", " sec")),
            new(T("系统空闲超过", "System idle above"), TriggerConditionKind.SystemIdleAboveThreshold, false, true, string.Empty, T(" 分钟", " min")),
            new(T("处于时间段", "Within time window"), TriggerConditionKind.TimeWindowActive, true, false, T("09:00-18:00", "09:00-18:00"), string.Empty),
            new(T("CPU 高于阈值", "CPU above threshold"), TriggerConditionKind.CpuUsageAboveThreshold, false, true, string.Empty, "%"),
            new(T("GPU 高于阈值", "GPU above threshold"), TriggerConditionKind.GpuUsageAboveThreshold, false, true, string.Empty, "%"),
            new(T("磁盘读写高于阈值", "Disk throughput above threshold"), TriggerConditionKind.DiskThroughputAboveThreshold, false, true, string.Empty, " MB/s"),
            new(T("网络吞吐高于阈值", "Network throughput above threshold"), TriggerConditionKind.NetworkThroughputAboveThreshold, false, true, string.Empty, " MB/s"),
            new(T("USB 设备已连接", "USB device connected"), TriggerConditionKind.UsbDeviceConnected, true, false, T("可留空，或填设备名/ID", "Blank for any, or enter device name/ID"), string.Empty),
            new(T("Bluetooth 设备已连接", "Bluetooth device connected"), TriggerConditionKind.BluetoothDeviceConnected, true, false, T("可留空，或填设备名/ID", "Blank for any, or enter device name/ID"), string.Empty),
            new(T("音频设备可用", "Audio device available"), TriggerConditionKind.AudioDeviceAvailable, true, false, T("可留空，或填设备名/ID", "Blank for any, or enter device name/ID"), string.Empty),
            new(T("摄像头正在使用", "Camera in use"), TriggerConditionKind.CameraInUse, false, false, string.Empty, string.Empty),
            new(T("麦克风正在使用", "Microphone in use"), TriggerConditionKind.MicrophoneInUse, false, false, string.Empty, string.Empty),
            new(T("音频输出正在使用", "Audio output in use"), TriggerConditionKind.AudioOutputInUse, false, false, string.Empty, string.Empty)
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
