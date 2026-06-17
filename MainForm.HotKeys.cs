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
        if (!_hotKeyRegistered)
        {
            _hotKeyEnabledCheckBox.Checked = false;
            ShowNotification("Keep Awake", T("快捷键 Ctrl+Alt+K 注册失败，可能已被占用。", "Hotkey Ctrl+Alt+K failed to register; it may already be in use."));
        }
    }

    private void ReleaseHotKey()
    {
        if (!_hotKeyRegistered || !IsHandleCreated)
        {
            return;
        }

        NativeHotKeyApi.UnregisterDefault(Handle);
        _hotKeyRegistered = false;
    }

    private void ToggleDefaultSession()
    {
        if (_controller.CurrentSession is not null)
        {
            StopSession(T("已通过快捷键停止。", "Stopped by hotkey."));
            return;
        }

        StartIndefiniteSession();
    }
}
