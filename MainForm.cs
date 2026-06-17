using System.Diagnostics;

namespace KeepAwake;

internal sealed partial class MainForm : Form
{
    private readonly AwakeController _controller = new();
    private readonly TriggerEvaluator _triggerEvaluator = TriggerEvaluator.CreateDefault();
    private readonly IPowerStatusProvider _powerStatusProvider = new WindowsPowerStatusProvider();
    private readonly ScreenSaverService _screenSaverService = new();
    private readonly UserIdleService _userIdleService = new();
    private readonly MouseJiggleService _mouseJiggleService = new();
    private readonly DriveAliveService _driveAliveService = new();
    private readonly DirectoryActivityMonitor _directoryActivityMonitor = new();
    private readonly ActivityLog _activityLog = new();
    private readonly WindowsToastService _toastService = new();
    private readonly LidPolicyDiagnostics _lidPolicyDiagnostics = new();
    private readonly SessionHistoryTracker _historyTracker = new(SessionHistoryStore.CreateDefault());
    private readonly AppSettingsStore _settingsStore = AppSettingsStore.CreateDefault();
    private readonly LocalControlServer _localControlServer;
    private readonly System.Windows.Forms.Timer _statusTimer = new();
    private readonly NotifyIcon _notifyIcon;
    private readonly RadioButton _indefiniteRadio = new();
    private readonly RadioButton _durationRadio = new();
    private readonly RadioButton _untilTimeRadio = new();
    private readonly RadioButton _processRadio = new();
    private readonly NumericUpDown _durationMinutes = new();
    private readonly DateTimePicker _untilTimePicker = new();
    private readonly ComboBox _processComboBox = new();
    private readonly CheckBox _preventSleepCheckBox = new();
    private readonly CheckBox _keepDisplayCheckBox = new();
    private readonly CheckBox _closeToTrayCheckBox = new();
    private readonly CheckBox _startToTrayCheckBox = new();
    private readonly CheckBox _restoreLastSessionCheckBox = new();
    private readonly CheckBox _startTriggersOnStartupCheckBox = new();
    private readonly CheckBox _use24HourTimeCheckBox = new();
    private readonly CheckBox _followSystemThemeCheckBox = new();
    private readonly ComboBox _languageComboBox = new();
    private readonly NumericUpDown _defaultDurationMinutes = new();
    private readonly CheckBox _lowBatteryProtectionCheckBox = new();
    private readonly NumericUpDown _lowBatteryThreshold = new();
    private readonly CheckBox _hotKeyEnabledCheckBox = new();
    private readonly CheckBox _launchAtLoginCheckBox = new();
    private readonly CheckBox _notificationsEnabledCheckBox = new();
    private readonly TextBox _customTrayIconPathTextBox = new();
    private readonly TextBox _customNotificationSoundPathTextBox = new();
    private readonly CheckBox _allowScreenSaverCheckBox = new();
    private readonly CheckBox _stopWhenOnBatteryCheckBox = new();
    private readonly CheckBox _idleLockCheckBox = new();
    private readonly NumericUpDown _idleLockMinutes = new();
    private readonly CheckBox _mouseJiggleCheckBox = new();
    private readonly NumericUpDown _mouseJiggleSeconds = new();
    private readonly CheckBox _triggersEnabledCheckBox = new();
    private readonly List<TriggerRule> _triggerRules = [];
    private readonly ListBox _triggerRulesListBox = new();
    private readonly TextBox _triggerNameTextBox = new();
    private readonly CheckBox _triggerRuleEnabledCheckBox = new();
    private readonly ComboBox _triggerMatchModeComboBox = new();
    private readonly NumericUpDown _triggerPriority = new();
    private readonly ComboBox _triggerConflictComboBox = new();
    private readonly ListBox _triggerConditionsListBox = new();
    private readonly ComboBox _triggerConditionComboBox = new();
    private readonly TextBox _triggerProcessTextBox = new();
    private readonly NumericUpDown _triggerBatteryThreshold = new();
    private readonly Label _triggerThresholdSuffixLabel = new();
    private readonly Label _triggerHitCountLabel = new();
    private readonly CheckBox _driveAliveEnabledCheckBox = new();
    private readonly ComboBox _driveAliveComboBox = new();
    private readonly NumericUpDown _driveAliveInterval = new();
    private readonly CheckBox _directoryActivityEnabledCheckBox = new();
    private readonly TextBox _directoryActivityPathTextBox = new();
    private readonly NumericUpDown _directoryQuietSeconds = new();
    private readonly Button _debugButton = new();
    private readonly Label _statusTitle = new();
    private readonly Label _statusDetails = new();
    private readonly Label _statusDot = new();
    private readonly Button _startButton = new();
    private readonly Button _stopButton = new();
    private AppSettings _settings;
    private bool _allowExit;
    private bool _hotKeyRegistered;
    private bool _displayHotKeyRegistered;
    private bool _updatingTriggerEditor;
    private Icon? _customTrayIcon;

    public MainForm()
    {
        _settings = _settingsStore.Load();
        LanguageService.CurrentCode = _settings.LanguageCode;
        _controller.Stop(LanguageService.Text("选择一种会话模式后即可开始。", "Choose a session mode to start."));
        Text = "Keep Awake";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(820, 720);
        AutoScroll = true;
        Font = new Font("Segoe UI", 9F);
        Icon = SystemIcons.Application;

        _localControlServer = new LocalControlServer(HandleLocalControlCommand);
        _notifyIcon = CreateNotifyIcon();
        BuildLayout();
        ApplySettingsToControls();
        ApplyHotKeyRegistration();
        RegisterPowerEvents();
        StartLocalControlServer();
        RefreshProcessList();
        UpdateStatus();
        RestoreLastSessionOnStartup();

        _statusTimer.Interval = 1000;
        _statusTimer.Tick += (_, _) =>
        {
            try
            {
                HandleTriggers();
                HandleSessionBehaviors();
                HandleDirectoryActivity();
                HandleDriveAlive();
                var sessionBeforeTick = _controller.CurrentSession;
                _controller.Tick(DateTimeOffset.Now);
                RecordTickEndedSession(sessionBeforeTick);
                UpdateStatus();
            }
            catch (Exception ex)
            {
                _controller.Stop(T("唤醒状态已释放。", "Wake state released."));
                UpdateStatus();
                MessageBox.Show(this, ex.Message, T("保持唤醒失败", "Keep-awake failed"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };
        _statusTimer.Start();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);

        if (WindowState == FormWindowState.Minimized)
        {
            HideToTray();
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!_allowExit && e.CloseReason == CloseReason.UserClosing && _closeToTrayCheckBox.Checked)
        {
            e.Cancel = true;
            HideToTray();
            return;
        }

        _statusTimer.Stop();
        ReleaseHotKey();
        ReleaseSessionBehaviors();
        UnregisterPowerEvents();
        _localControlServer.Dispose();
        SaveSettingsFromControls();
        _notifyIcon.Visible = false;
        _controller.Dispose();
        _screenSaverService.Dispose();
        _customTrayIcon?.Dispose();
        base.OnFormClosing(e);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == NativeHotKeyApi.WmHotKey)
        {
            if (m.WParam.ToInt32() == NativeHotKeyApi.DefaultHotKeyId)
            {
                ToggleDefaultSession();
                return;
            }

            if (m.WParam.ToInt32() == NativeHotKeyApi.DisplayWakeHotKeyId)
            {
                ToggleDisplayWake();
                return;
            }
        }

        base.WndProc(ref m);
    }
}
