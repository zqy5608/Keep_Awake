using System.Diagnostics;
using System.Net.NetworkInformation;

namespace KeepAwake;

internal sealed record SystemActivitySnapshot(
    double CpuPercent,
    double GpuPercent,
    double DiskBytesPerSecond,
    double NetworkBytesPerSecond);

internal interface ISystemActivityProvider
{
    SystemActivitySnapshot GetCurrent();
}

internal sealed class WindowsSystemActivityProvider : ISystemActivityProvider
{
    private readonly PerformanceCounter? _cpuCounter = TryCreateCounter("Processor", "% Processor Time", "_Total");
    private readonly PerformanceCounter? _diskCounter = TryCreateCounter("PhysicalDisk", "Disk Bytes/sec", "_Total");
    private readonly PerformanceCounter[] _gpuCounters = TryCreateGpuCounters();
    private long? _lastNetworkBytes;
    private DateTimeOffset? _lastNetworkSampledAt;

    public SystemActivitySnapshot GetCurrent()
    {
        return new SystemActivitySnapshot(
            ReadCounter(_cpuCounter),
            ReadGpuCounters(_gpuCounters),
            ReadCounter(_diskCounter),
            ReadNetworkBytesPerSecond());
    }

    private double ReadNetworkBytesPerSecond()
    {
        var now = DateTimeOffset.Now;
        var currentBytes = NetworkInterface.GetAllNetworkInterfaces()
            .Where(network => network.OperationalStatus == OperationalStatus.Up)
            .Select(network => network.GetIPv4Statistics())
            .Sum(stats => stats.BytesReceived + stats.BytesSent);

        if (_lastNetworkBytes is null || _lastNetworkSampledAt is null)
        {
            _lastNetworkBytes = currentBytes;
            _lastNetworkSampledAt = now;
            return 0;
        }

        var seconds = Math.Max(0.001, (now - _lastNetworkSampledAt.Value).TotalSeconds);
        var bytesPerSecond = Math.Max(0, currentBytes - _lastNetworkBytes.Value) / seconds;
        _lastNetworkBytes = currentBytes;
        _lastNetworkSampledAt = now;
        return bytesPerSecond;
    }

    private static PerformanceCounter? TryCreateCounter(string category, string counter, string instance)
    {
        try
        {
            return new PerformanceCounter(category, counter, instance, readOnly: true);
        }
        catch
        {
            return null;
        }
    }

    private static PerformanceCounter[] TryCreateGpuCounters()
    {
        try
        {
            var category = new PerformanceCounterCategory("GPU Engine");
            return category.GetInstanceNames()
                .Where(static instance => instance.Contains("engtype_3D", StringComparison.OrdinalIgnoreCase))
                .Select(static instance => new PerformanceCounter("GPU Engine", "Utilization Percentage", instance, readOnly: true))
                .ToArray();
        }
        catch
        {
            return [];
        }
    }

    private static double ReadGpuCounters(IEnumerable<PerformanceCounter> counters)
    {
        return Math.Clamp(counters.Sum(ReadCounter), 0, 100);
    }

    private static double ReadCounter(PerformanceCounter? counter)
    {
        if (counter is null)
        {
            return 0;
        }

        try
        {
            return Math.Max(0, counter.NextValue());
        }
        catch
        {
            return 0;
        }
    }
}
