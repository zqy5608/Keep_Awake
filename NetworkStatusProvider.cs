using System.Net;
using System.Net.NetworkInformation;
using System.Diagnostics;

namespace KeepAwake;

internal interface INetworkStatusProvider
{
    bool HasLocalIpAddress(string? address);

    bool HasDnsServer(string? address);

    bool IsInterfaceOnline(string? nameOrDescription);

    bool HasWifiSsid(string? ssid);

    bool IsVpnConnected(string? nameOrDescription);
}

internal sealed class WindowsNetworkStatusProvider : INetworkStatusProvider
{
    public bool HasLocalIpAddress(string? address)
    {
        if (!IPAddress.TryParse(address, out var expected))
        {
            return false;
        }

        return OnlineInterfaces()
            .SelectMany(network => network.GetIPProperties().UnicastAddresses)
            .Any(unicast => unicast.Address.Equals(expected));
    }

    public bool HasDnsServer(string? address)
    {
        if (!IPAddress.TryParse(address, out var expected))
        {
            return false;
        }

        return OnlineInterfaces()
            .SelectMany(network => network.GetIPProperties().DnsAddresses)
            .Any(expected.Equals);
    }

    public bool IsInterfaceOnline(string? nameOrDescription)
    {
        if (string.IsNullOrWhiteSpace(nameOrDescription))
        {
            return false;
        }

        var expected = nameOrDescription.Trim();
        return OnlineInterfaces().Any(network =>
            Matches(network.Name, expected)
            || Matches(network.Description, expected)
            || Matches(network.NetworkInterfaceType.ToString(), expected));
    }

    public bool HasWifiSsid(string? ssid)
    {
        if (string.IsNullOrWhiteSpace(ssid))
        {
            return false;
        }

        var expected = ssid.Trim();
        return GetWifiSsids().Any(actual => actual.Equals(expected, StringComparison.OrdinalIgnoreCase));
    }

    public bool IsVpnConnected(string? nameOrDescription)
    {
        var expected = string.IsNullOrWhiteSpace(nameOrDescription) ? null : nameOrDescription.Trim();
        return OnlineInterfaces().Any(network =>
            IsVpnInterface(network)
            && (expected is null
                || Matches(network.Name, expected)
                || Matches(network.Description, expected)));
    }

    private static IEnumerable<NetworkInterface> OnlineInterfaces()
    {
        return NetworkInterface.GetAllNetworkInterfaces()
            .Where(network => network.OperationalStatus == OperationalStatus.Up);
    }

    private static bool Matches(string actual, string expected)
    {
        return actual.Equals(expected, StringComparison.OrdinalIgnoreCase)
            || actual.Contains(expected, StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsVpnInterface(NetworkInterface network)
    {
        return network.NetworkInterfaceType == NetworkInterfaceType.Ppp
            || network.Name.Contains("vpn", StringComparison.OrdinalIgnoreCase)
            || network.Description.Contains("vpn", StringComparison.OrdinalIgnoreCase);
    }

    private static IReadOnlyList<string> GetWifiSsids()
    {
        try
        {
            using var process = Process.Start(new ProcessStartInfo("netsh", "wlan show interfaces")
            {
                UseShellExecute = false,
                RedirectStandardOutput = true,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden
            });
            if (process is null)
            {
                return [];
            }

            var output = process.StandardOutput.ReadToEnd();
            process.WaitForExit(2000);
            return output
                .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries)
                .Select(static line => line.Trim())
                .Where(static line => line.StartsWith("SSID", StringComparison.OrdinalIgnoreCase)
                    && !line.StartsWith("BSSID", StringComparison.OrdinalIgnoreCase))
                .Select(static line => line[(line.IndexOf(':') + 1)..].Trim())
                .Where(static value => value.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
        catch
        {
            return [];
        }
    }
}
