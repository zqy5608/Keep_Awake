using System.Net;
using System.Net.NetworkInformation;

namespace KeepAwake;

internal interface INetworkStatusProvider
{
    bool HasLocalIpAddress(string? address);

    bool HasDnsServer(string? address);

    bool IsInterfaceOnline(string? nameOrDescription);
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
}
