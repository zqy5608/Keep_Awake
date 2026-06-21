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
    private readonly RadioButton _indefiniteRadio = new ChipRadio();
    private readonly RadioButton _durationRadio = new ChipRadio();
    private readonly RadioButton _untilTimeRadio = new ChipRadio();
    private readonly RadioButton _processRadio = new ChipRadio();
    private readonly NumericUpDown _durationMinutes = new FlatNumericUpDown();
    private readonly DateTimePicker _untilTimePicker = new FlatDateTimePicker();
    private readonly ComboBox _processComboBox = new FlatComboBox();
    private readonly CheckBox _preventSleepCheckBox = new ChipToggle();
    private readonly CheckBox _keepDisplayCheckBox = new ChipToggle();
    private readonly CheckBox _closeToTrayCheckBox = new ChipToggle();
    private readonly CheckBox _startToTrayCheckBox = new ChipToggle();
    private readonly CheckBox _restoreLastSessionCheckBox = new ChipToggle();
    private readonly CheckBox _startTriggersOnStartupCheckBox = new ChipToggle();
    private readonly CheckBox _use24HourTimeCheckBox = new ChipToggle();
    private readonly CheckBox _followSystemThemeCheckBox = new ChipToggle();
    private readonly ComboBox _languageComboBox = new FlatComboBox();
    private readonly NumericUpDown _defaultDurationMinutes = new FlatNumericUpDown();
    private readonly CheckBox _lowBatteryProtectionCheckBox = new ChipToggle();
    private readonly NumericUpDown _lowBatteryThreshold = new FlatNumericUpDown();
    private readonly CheckBox _hotKeyEnabledCheckBox = new ChipToggle();
    private readonly CheckBox _launchAtLoginCheckBox = new ChipToggle();
    private readonly CheckBox _notificationsEnabledCheckBox = new ChipToggle();
    private readonly FlatTextBox _customTrayIconPathTextBox = new();
    private readonly FlatTextBox _customNotificationSoundPathTextBox = new();
    private readonly CheckBox _allowScreenSaverCheckBox = new ChipToggle();
    private readonly CheckBox _stopWhenOnBatteryCheckBox = new ChipToggle();
    private readonly CheckBox _idleLockCheckBox = new ChipToggle();
    private readonly NumericUpDown _idleLockMinutes = new FlatNumericUpDown();
    private readonly CheckBox _mouseJiggleCheckBox = new ChipToggle();
    private readonly NumericUpDown _mouseJiggleSeconds = new FlatNumericUpDown();
    private readonly CheckBox _triggersEnabledCheckBox = new ChipToggle();
    private readonly List<TriggerRule> _triggerRules = [];
    private readonly ListBox _triggerRulesListBox = new FlatListBox();
    private readonly FlatTextBox _triggerNameTextBox = new();
    private readonly CheckBox _triggerRuleEnabledCheckBox = new ChipToggle();
    private readonly ComboBox _triggerMatchModeComboBox = new FlatComboBox();
    private readonly NumericUpDown _triggerPriority = new FlatNumericUpDown();
    private readonly ComboBox _triggerConflictComboBox = new FlatComboBox();
    private readonly ListBox _triggerConditionsListBox = new FlatListBox();
    private readonly ComboBox _triggerConditionComboBox = new FlatComboBox();
    private readonly FlatTextBox _triggerProcessTextBox = new();
    private readonly NumericUpDown _triggerBatteryThreshold = new FlatNumericUpDown();
    private readonly Label _triggerThresholdSuffixLabel = new();
    private readonly Label _triggerHitCountLabel = new();
    private readonly CheckBox _driveAliveEnabledCheckBox = new ChipToggle();
    private readonly ComboBox _driveAliveComboBox = new FlatComboBox();
    private readonly NumericUpDown _driveAliveInterval = new FlatNumericUpDown();
    private readonly CheckBox _directoryActivityEnabledCheckBox = new ChipToggle();
    private readonly FlatTextBox _directoryActivityPathTextBox = new();
    private readonly NumericUpDown _directoryQuietSeconds = new FlatNumericUpDown();
    private readonly FlatButton _debugButton = new();
    private readonly Label _statusTitle = new();
    private readonly Label _statusDetails = new();
    private readonly StatusDot _statusDot = new();
    private readonly FlatButton _startButton = new() { Variant = FlatButtonVariant.Primary };
    private readonly FlatButton _stopButton = new();
    private AppSettings _settings;
    private bool _allowExit;
    private bool _hotKeyRegistered;
    private bool _displayHotKeyRegistered;
    private bool _updatingTriggerEditor;
    private bool _hidingToTray;
    private Icon? _customTrayIcon;

    public MainForm()
    {
        _settings = _settingsStore.Load();
        LanguageService.CurrentCode = _settings.LanguageCode;
        _controller.Stop(LanguageService.Text("选择一种会话模式后即可开始。", "Choose a session mode to start."));
        Text = "Keep Awake";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(820, 700);
        Size = ScalePhysicalWindowSize(1776, 1221);
        AutoScroll = false;
        DoubleBuffered = true;
        Font = AppFonts.Create(AppFonts.Chinese, 10F);
        BackColor = ThemePalette.Light.Background;
        ForeColor = ThemePalette.Light.TextPrimary;
        Icon = AppIcon.Create();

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

    private Size ScalePhysicalWindowSize(int physicalWidth, int physicalHeight)
    {
        using var graphics = Graphics.FromHwnd(IntPtr.Zero);
        var scale = Math.Max(1f, graphics.DpiX / 96f);
        return new Size(
            Math.Max(MinimumSize.Width, (int)Math.Round(physicalWidth / scale)),
            Math.Max(MinimumSize.Height, (int)Math.Round(physicalHeight / scale)));
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);

        if (!_hidingToTray && WindowState == FormWindowState.Minimized)
        {
            HideToTray();
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!_allowExit && ShouldHideInsteadOfClose(e.CloseReason))
        {
            e.Cancel = true;
            SaveAndHideToTray();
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

    private static bool ShouldHideInsteadOfClose(CloseReason reason)
    {
        return reason != CloseReason.WindowsShutDown;
    }

    protected override void WndProc(ref Message m)
    {
        if (!_allowExit && IsCloseToTrayCommand(m))
        {
            SaveAndHideToTray();
            return;
        }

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

    private static bool IsCloseToTrayCommand(Message message)
    {
        const int wmClose = 0x0010;
        const int wmSysCommand = 0x0112;
        const int scClose = 0xF060;

        if (message.Msg == wmClose)
        {
            return true;
        }

        return message.Msg == wmSysCommand && ((int)message.WParam & 0xFFF0) == scClose;
    }
}
