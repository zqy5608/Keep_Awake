namespace KeepAwake;

internal sealed partial class MainForm
{
    private NotifyIcon CreateNotifyIcon()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add("打开", null, (_, _) => RestoreFromTray());
        menu.Items.Add("无限期保持唤醒", null, (_, _) =>
        {
            _indefiniteRadio.Checked = true;
            StartSession();
        });
        menu.Items.Add("停止保持唤醒", null, (_, _) =>
        {
            _controller.Stop();
            UpdateStatus();
        });
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("退出", null, (_, _) =>
        {
            _allowExit = true;
            Close();
        });

        var notifyIcon = new NotifyIcon
        {
            Icon = SystemIcons.Application,
            Text = "Keep Awake",
            ContextMenuStrip = menu,
            Visible = true
        };
        notifyIcon.DoubleClick += (_, _) => RestoreFromTray();
        return notifyIcon;
    }

    private void HideToTray()
    {
        Hide();
        WindowState = FormWindowState.Minimized;
        ShowInTaskbar = false;
    }

    private void RestoreFromTray()
    {
        ShowInTaskbar = true;
        Show();
        WindowState = FormWindowState.Normal;
        Activate();
    }
}
