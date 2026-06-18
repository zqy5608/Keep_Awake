using System.Media;

namespace KeepAwake;

internal sealed partial class MainForm
{
    private void BuildCustomizationControls(FlowLayoutPanel panel)
    {
        panel.Controls.Add(NewAdvancedLabel(T("图标", "Icon")));
        _customTrayIconPathTextBox.Width = 340;
        _customTrayIconPathTextBox.PlaceholderText = T("选择 .ico", "Choose .ico");
        panel.Controls.Add(_customTrayIconPathTextBox);
        panel.Controls.Add(NewBrowseButton(() => BrowseCustomizationFile(
            _customTrayIconPathTextBox,
            "Icon (*.ico)|*.ico",
            ApplyCustomTrayIcon)));
        panel.Controls.Add(NewClearButton(() =>
        {
            _customTrayIconPathTextBox.Clear();
            ApplyCustomTrayIcon();
        }));

        panel.Controls.Add(NewAdvancedLabel(T("声音", "Sound")));
        _customNotificationSoundPathTextBox.Width = 340;
        _customNotificationSoundPathTextBox.PlaceholderText = T("选择 .wav", "Choose .wav");
        panel.Controls.Add(_customNotificationSoundPathTextBox);
        panel.Controls.Add(NewBrowseButton(() => BrowseCustomizationFile(
            _customNotificationSoundPathTextBox,
            "Wave (*.wav)|*.wav",
            null)));
        panel.Controls.Add(NewClearButton(_customNotificationSoundPathTextBox.Clear));
    }

    private void ApplyCustomTrayIcon()
    {
        _customTrayIcon?.Dispose();
        _customTrayIcon = TryLoadIcon(_customTrayIconPathTextBox.Text);
        _notifyIcon.Icon = _customTrayIcon ?? AppIcon.Shared;
    }

    private void PlayCustomNotificationSound()
    {
        var path = _customNotificationSoundPathTextBox.Text;
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            return;
        }

        try
        {
            using var player = new SoundPlayer(path);
            player.Play();
        }
        catch
        {
        }
    }

    private static Icon? TryLoadIcon(string? path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            return null;
        }

        try
        {
            return new Icon(path);
        }
        catch
        {
            return null;
        }
    }

    private void BrowseCustomizationFile(TextBox target, string filter, Action? afterSelect)
    {
        using var dialog = new OpenFileDialog { Filter = filter };
        if (File.Exists(target.Text))
        {
            dialog.FileName = target.Text;
        }

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            target.Text = dialog.FileName;
            afterSelect?.Invoke();
        }
    }

    private static Label NewAdvancedLabel(string text)
    {
        return new Label { Text = text, AutoSize = true, Margin = new Padding(16, 5, 0, 0) };
    }

    private static Button NewBrowseButton(Action click)
    {
        var button = new FlatButton { Text = "...", Width = 34 };
        button.Click += (_, _) => click();
        return button;
    }

    private static Button NewClearButton(Action click)
    {
        var button = new FlatButton { Text = T("清除", "Clear"), Variant = FlatButtonVariant.Ghost, AutoSize = true };
        button.Click += (_, _) => click();
        return button;
    }
}
