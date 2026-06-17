internal static class TestCatalog
{
    public static readonly TestCase[] All =
    [
        new("low battery stops before wake lock", ControllerTests.LowBatteryStopsBeforeWakeLock),
        new("ac power ignores low battery threshold", ControllerTests.AcPowerIgnoresLowBatteryThreshold),
        new("controller toggles current display wake", ControllerTests.ControllerTogglesCurrentDisplayWake),
        new("controller supports English status language", ControllerTests.ControllerSupportsEnglishStatusLanguage),
        new("controller supports 12 hour status time", ControllerTests.ControllerSupports12HourStatusTime),
        new("corrupt settings fall back to defaults", SettingsTests.CorruptSettingsFallBackToDefaults),
        new("theme service follows dark registry value", SettingsTests.ThemeServiceFollowsDarkRegistryValue),
        new("language service normalizes codes", SettingsTests.LanguageServiceNormalizesCodes),
        new("app data path honors override", SettingsTests.AppDataPathHonorsOverride),
        new("toast script escapes XML text", SettingsTests.ToastScriptEscapesXmlText),
        new("directory activity detects recent file", SettingsTests.DirectoryActivityDetectsRecentFile),
        new("behavior settings normalize ranges", SettingsTests.BehaviorSettingsNormalizeRanges),
        new("settings export import round trips", SettingsTests.SettingsExportImportRoundTrips),
        new("settings store preserves trigger enum compatibility", SettingsTests.SettingsStorePreservesTriggerEnumCompatibility),
        new("session history exports CSV and JSON", HistoryTests.SessionHistoryExportsCsvAndJson),
        new("local control parses duration command", LocalControlTests.LocalControlParsesDurationCommand),
        new("local control parses quoted process command", LocalControlTests.LocalControlParsesQuotedProcessCommand),
        new("saved duration session restores remaining time", LocalControlTests.SavedDurationSessionRestoresRemainingTime),
        new("trigger session is not saved for startup restore", LocalControlTests.TriggerSessionIsNotSavedForStartupRestore),
        new("trigger process condition matches", TriggerTests.TriggerProcessConditionMatches),
        new("trigger all mode requires every condition", TriggerTests.TriggerAllModeRequiresEveryCondition),
        new("trigger any mode accepts one matching condition", TriggerTests.TriggerAnyModeAcceptsOneMatchingCondition),
        new("trigger advanced process conditions match", TriggerTests.TriggerAdvancedProcessConditionsMatch),
        new("trigger selector returns first matching rule", TriggerTests.TriggerSelectorReturnsFirstMatchingRule),
        new("trigger network and storage conditions match", TriggerTests.TriggerNetworkAndStorageConditionsMatch),
        new("trigger Wi-Fi and VPN conditions match", NetworkTriggerTests.TriggerWifiAndVpnConditionsMatch),
        new("trigger file conditions match", TriggerTests.TriggerFileConditionsMatch),
        new("trigger power state conditions match", PowerTriggerTests.TriggerPowerStateConditionsMatch),
        new("trigger external display condition matches", TriggerTests.TriggerExternalDisplayConditionMatches),
        new("trigger system activity conditions match", TriggerTests.TriggerSystemActivityConditionsMatch),
        new("trigger device conditions match", TriggerTests.TriggerDeviceConditionsMatch),
        new("trigger device usage conditions match", TriggerTests.TriggerDeviceUsageConditionsMatch)
    ];
}
