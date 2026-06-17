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
            StopSession("系统即将挂起。");
            ReleaseSessionBehaviors();
        }
    }

    private void OnSessionEnding(object sender, SessionEndingEventArgs e)
    {
        StopSession("系统会话即将结束。");
        ReleaseSessionBehaviors();
    }
}
