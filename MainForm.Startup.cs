namespace KeepAwake;

internal sealed partial class MainForm
{
    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);

        if (_settings.StartMinimizedToTray)
        {
            BeginInvoke(new Action(HideToTray));
        }
    }

    private void RestoreLastSessionOnStartup()
    {
        if (!_settings.RestoreLastSessionOnStartup)
        {
            return;
        }

        var session = _settings.LastSession?.ToSession(DateTimeOffset.Now);
        if (session is null)
        {
            return;
        }

        StartSession(session);
        _activityLog.Add("Last manual session restored");
    }
}
