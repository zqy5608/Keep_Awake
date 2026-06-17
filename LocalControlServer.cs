using System.IO.Pipes;
using System.Text;

namespace KeepAwake;

internal sealed class LocalControlServer : IDisposable
{
    public const string PipeName = "KeepAwake.LocalControl";

    private readonly Func<string, string> _handleCommand;
    private readonly CancellationTokenSource _cancellation = new();
    private Task? _serverTask;

    public LocalControlServer(Func<string, string> handleCommand)
    {
        _handleCommand = handleCommand;
    }

    public void Start()
    {
        _serverTask ??= Task.Factory.StartNew(
            RunAsync,
            CancellationToken.None,
            TaskCreationOptions.LongRunning,
            TaskScheduler.Default).Unwrap();
    }

    public void Dispose()
    {
        if (!_cancellation.IsCancellationRequested)
        {
            _cancellation.Cancel();
        }
    }

    private async Task RunAsync()
    {
        while (!_cancellation.IsCancellationRequested)
        {
            NamedPipeServerStream? pipe = null;
            try
            {
                pipe = CreatePipe();
                await pipe.WaitForConnectionAsync(_cancellation.Token);
                var connectedPipe = pipe;
                pipe = null;
                _ = Task.Run(() => HandleConnectedPipeAsync(connectedPipe, _cancellation.Token));
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch
            {
                await Task.Delay(500, _cancellation.Token);
            }
            finally
            {
                pipe?.Dispose();
            }
        }
    }

    private static NamedPipeServerStream CreatePipe()
    {
        return new NamedPipeServerStream(
            PipeName,
            PipeDirection.InOut,
            NamedPipeServerStream.MaxAllowedServerInstances,
            PipeTransmissionMode.Byte,
            PipeOptions.Asynchronous);
    }

    private async Task HandleConnectedPipeAsync(NamedPipeServerStream pipe, CancellationToken cancellationToken)
    {
        await using (pipe)
        {
            try
            {
                var commandLine = await ReadCommandAsync(pipe, cancellationToken);
                if (commandLine is null)
                {
                    return;
                }

                var response = Execute(commandLine);
                var responseBytes = Encoding.UTF8.GetBytes(response + Environment.NewLine);
                await pipe.WriteAsync(responseBytes, cancellationToken);
                await pipe.FlushAsync(cancellationToken);
            }
            catch
            {
                // The client may disconnect while the command is being processed.
            }
        }
    }

    private static async Task<string?> ReadCommandAsync(PipeStream pipe, CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(3));

        var buffer = new byte[1024];
        var bytes = new List<byte>();
        while (!timeout.IsCancellationRequested && bytes.Count < 4096)
        {
            int read;
            try
            {
                read = await pipe.ReadAsync(buffer, timeout.Token);
            }
            catch (OperationCanceledException)
            {
                return null;
            }

            if (read == 0)
            {
                return bytes.Count == 0 ? null : Decode(bytes);
            }

            for (var index = 0; index < read; index++)
            {
                if (buffer[index] == (byte)'\n')
                {
                    return Decode(bytes);
                }

                bytes.Add(buffer[index]);
            }
        }

        return null;
    }

    private static string Decode(List<byte> bytes)
    {
        return Encoding.UTF8.GetString(bytes.ToArray()).TrimEnd('\r');
    }

    private string Execute(string commandLine)
    {
        try
        {
            return _handleCommand(commandLine);
        }
        catch (Exception ex)
        {
            return $"ERR {ex.Message}";
        }
    }
}
