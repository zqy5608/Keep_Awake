namespace KeepAwake;

internal sealed partial class MainForm
{
    private void ApplyHotKeyRegistration()
    {
        if (!IsHandleCreated)
        {
            return;
        }

        ReleaseHotKey();
        if (!_hotKeyEnabledCheckBox.Checked)
        {
            return;
        }

        _hotKeyRegistered = NativeHotKeyApi.RegisterDefault(Handle);
        _displayHotKeyRegistered = NativeHotKeyApi.RegisterDisplayWake(Handle);
        if (!_hotKeyRegistered || !_displayHotKeyRegistered)
        {
            ReleaseHotKey();
            _hotKeyEnabledCheckBox.Checked = false;
            ShowNotification("Keep Awake", T("快捷键 Ctrl+Alt+K 或 Ctrl+Alt+D 注册失败，可能已被占用。", "Hotkey Ctrl+Alt+K or Ctrl+Alt+D failed to register; one may already be in use."));
        }
    }

    private void ReleaseHotKey()
    {
        if (!IsHandleCreated)
        {
            return;
        }

        if (_hotKeyRegistered)
        {
            NativeHotKeyApi.UnregisterDefault(Handle);
            _hotKeyRegistered = false;
        }

        if (_displayHotKeyRegistered)
        {
            NativeHotKeyApi.UnregisterDisplayWake(Handle);
            _displayHotKeyRegistered = false;
        }
    }

    private void ToggleDefaultSession()
    {
        if (_controller.CurrentSession is not null)
        {
            StopSession(T("已通过快捷键停止。", "Stopped by hotkey."));
            return;
        }

        StartDurationSession((int)_defaultDurationMinutes.Value);
    }

    private void ToggleDisplayWake()
    {
        _keepDisplayCheckBox.Checked = !_keepDisplayCheckBox.Checked;
        _controller.SetCurrentDisplayWake(_keepDisplayCheckBox.Checked);
        UpdateStatus();
        ShowNotification(
            "Keep Awake",
            _keepDisplayCheckBox.Checked
                ? T("屏幕常亮已开启。", "Display wake is on.")
                : T("屏幕常亮已关闭。", "Display wake is off."));
    }
}
