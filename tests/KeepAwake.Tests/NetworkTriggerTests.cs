using KeepAwake;

using static TestAssert;
using static TriggerTestFactory;

internal static class NetworkTriggerTests
{
    public static void TriggerWifiAndVpnConditionsMatch()
    {
        var evaluator = NewTriggerEvaluator(
            wifiSsids: ["Studio Wi-Fi"],
            vpnConnections: ["Work VPN"]);
        var rule = new TriggerRule
        {
            MatchMode = TriggerMatchMode.All,
            Conditions =
            [
                new TriggerCondition { Kind = TriggerConditionKind.WifiSsidConnected, TextValue = "studio wi-fi" },
                new TriggerCondition { Kind = TriggerConditionKind.VpnConnected, TextValue = "work" }
            ]
        };

        True(evaluator.IsMatch(rule), "Wi-Fi SSID and VPN conditions should match network snapshot");
    }
}
