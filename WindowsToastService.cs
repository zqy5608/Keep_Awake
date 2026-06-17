using System.Diagnostics;
using System.Security;

namespace KeepAwake;

internal sealed class WindowsToastService
{
    private const string AppId = "KeepAwake";

    public bool TryShow(string title, string message)
    {
        try
        {
            using var process = Process.Start(CreateStartInfo(BuildScript(title, message)));
            return process is not null;
        }
        catch
        {
            return false;
        }
    }

    internal static string BuildScript(string title, string message)
    {
        var xml = $"""
<toast>
  <visual>
    <binding template="ToastGeneric">
      <text>{Escape(title)}</text>
      <text>{Escape(message)}</text>
    </binding>
  </visual>
</toast>
""";

        return $$"""
$ErrorActionPreference = 'Stop'
[Windows.UI.Notifications.ToastNotificationManager, Windows.UI.Notifications, ContentType = WindowsRuntime] | Out-Null
[Windows.UI.Notifications.ToastNotification, Windows.UI.Notifications, ContentType = WindowsRuntime] | Out-Null
[Windows.Data.Xml.Dom.XmlDocument, Windows.Data.Xml.Dom.XmlDocument, ContentType = WindowsRuntime] | Out-Null
$xml = New-Object Windows.Data.Xml.Dom.XmlDocument
$xml.LoadXml(@'
{{xml}}
'@)
$toast = [Windows.UI.Notifications.ToastNotification]::new($xml)
$notifier = [Windows.UI.Notifications.ToastNotificationManager]::CreateToastNotifier('{{AppId}}')
$notifier.Show($toast)
""";
    }

    private static ProcessStartInfo CreateStartInfo(string script)
    {
        var startInfo = new ProcessStartInfo("powershell.exe")
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            WindowStyle = ProcessWindowStyle.Hidden
        };
        startInfo.ArgumentList.Add("-NoProfile");
        startInfo.ArgumentList.Add("-ExecutionPolicy");
        startInfo.ArgumentList.Add("Bypass");
        startInfo.ArgumentList.Add("-Command");
        startInfo.ArgumentList.Add(script);
        return startInfo;
    }

    private static string Escape(string value)
    {
        return SecurityElement.Escape(value) ?? string.Empty;
    }
}
