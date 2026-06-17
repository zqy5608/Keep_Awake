namespace KeepAwake;

internal sealed partial class MainForm
{
    private DateTimeOffset _lastIdleLock = DateTimeOffset.MinValue;

    private void HandleSessionBehaviors()
    {
        if (_controller.CurrentSession is null)
        {
            ReleaseSessionBehaviors();
            return;
        }

        _screenSaverService.Apply(_allowScreenSaverCheckBox.Checked);
        StopIfBatteryPower();
        HandleIdleLock();
        _mouseJiggleService.Tick(
            _mouseJiggleCheckBox.Checked,
            TimeSpan.FromSeconds((double)_mouseJiggleSeconds.Value),
            TimeSpan.FromSeconds((double)_mouseJiggleSeconds.Value),
            _userIdleService,
            DateTimeOffset.Now);
    }

    private void StopIfBatteryPower()
    {
        if (!_stopWhenOnBatteryCheckBox.Checked)
        {
            return;
        }

        var power = _powerStatusProvider.GetCurrent();
        if (power.IsBatteryPresent && !power.IsAcConnected)
        {
            StopSession(T("已切换到电池供电。", "Switched to battery power."));
        }
    }

    private void HandleIdleLock()
    {
        if (!_idleLockCheckBox.Checked)
        {
            return;
        }

        var now = DateTimeOffset.Now;
        if (now - _lastIdleLock < TimeSpan.FromMinutes(1))
        {
            return;
        }

        if (_userIdleService.GetIdleTime() >= TimeSpan.FromMinutes((double)_idleLockMinutes.Value))
        {
            _lastIdleLock = now;
            NativeLockApi.Lock();
            _activityLog.Add("idle lock requested");
        }
    }

    private void ReleaseSessionBehaviors()
    {
        _screenSaverService.Restore();
    }
}
