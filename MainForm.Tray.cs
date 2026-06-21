namespace KeepAwake;

internal sealed partial class MainForm
{
    private NotifyIcon CreateNotifyIcon()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add(T("打开", "Open"), null, (_, _) => RestoreFromTray());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(T("无限期保持唤醒", "Keep awake indefinitely"), null, (_, _) => StartIndefiniteSession());
        menu.Items.Add(T("保持 15 分钟", "Keep awake for 15 minutes"), null, (_, _) => StartDurationSession(15));
        menu.Items.Add(T("保持 30 分钟", "Keep awake for 30 minutes"), null, (_, _) => StartDurationSession(30));
        menu.Items.Add(T("保持 1 小时", "Keep awake for 1 hour"), null, (_, _) => StartDurationSession(60));
        menu.Items.Add(T("保持 2 小时", "Keep awake for 2 hours"), null, (_, _) => StartDurationSession(120));
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(T("停止保持唤醒", "Stop keeping awake"), null, (_, _) =>
        {
            StopSession();
        });
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(T("退出", "Exit"), null, (_, _) =>
        {
            _allowExit = true;
            Close();
        });

        var notifyIcon = new NotifyIcon
        {
            Icon = AppIcon.Shared,
            Text = "Keep Awake",
            ContextMenuStrip = menu,
            Visible = true
        };
        notifyIcon.DoubleClick += (_, _) => RestoreFromTray();
        return notifyIcon;
    }

    private void ShowNotification(string title, string message)
    {
        if (!_notificationsEnabledCheckBox.Checked)
        {
            return;
        }

        if (!_toastService.TryShow(title, message))
        {
            _notifyIcon.BalloonTipTitle = title;
            _notifyIcon.BalloonTipText = message;
            _notifyIcon.ShowBalloonTip(2500);
        }

        PlayCustomNotificationSound();
    }

    private void HideToTray()
    {
        if (_hidingToTray)
        {
            return;
        }

        _hidingToTray = true;
        try
        {
            Hide();
            ShowInTaskbar = false;
        }
        finally
        {
            _hidingToTray = false;
        }
    }

    private void SaveAndHideToTray()
    {
        HideToTray();
        SaveSettingsFromControls();
    }

    private void RestoreFromTray()
    {
        ShowInTaskbar = true;
        Show();
        WindowState = FormWindowState.Normal;
        Activate();
    }
}
