using Microsoft.Win32;

namespace KeepAwake;

internal sealed partial class MainForm
{
    private void RegisterPowerEvents()
    {
        SystemEvents.PowerModeChanged += OnPowerModeChanged;
        SystemEvents.SessionEnding += OnSessionEnding;
    }

    private void UnregisterPowerEvents()
    {
        SystemEvents.PowerModeChanged -= OnPowerModeChanged;
        SystemEvents.SessionEnding -= OnSessionEnding;
    }

    private void OnPowerModeChanged(object sender, PowerModeChangedEventArgs e)
    {
        if (e.Mode == PowerModes.Suspend)
        {
            StopSession(T("系统即将挂起。", "System is suspending."));
            ReleaseSessionBehaviors();
        }
    }

    private void OnSessionEnding(object sender, SessionEndingEventArgs e)
    {
        StopSession(T("系统会话即将结束。", "Windows session is ending."));
        ReleaseSessionBehaviors();
    }
}
