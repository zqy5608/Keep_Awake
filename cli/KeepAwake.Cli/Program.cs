using System.IO.Pipes;
using System.Text;

const string pipeName = "KeepAwake.LocalControl";

if (args.Length == 0 || args[0] is "-h" or "--help" or "help")
{
    PrintUsage();
    return args.Length == 0 ? 1 : 0;
}

try
{
    var responseTask = Task.Run(() => Send(string.Join(' ', args)));
    if (!responseTask.Wait(TimeSpan.FromSeconds(4)))
    {
        Console.Error.WriteLine("ERR Keep Awake is not running or did not respond.");
        Environment.Exit(2);
        return 2;
    }

    var response = responseTask.GetAwaiter().GetResult();
    Console.WriteLine(response);
    return response.StartsWith("ERR ", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
}
catch (TimeoutException)
{
    Console.Error.WriteLine("ERR Keep Awake is not running or did not respond.");
    return 2;
}
catch (AggregateException ex) when (ex.InnerExceptions.Any(error => error is TimeoutException or IOException))
{
    Console.Error.WriteLine("ERR Keep Awake is not running or did not respond.");
    return 2;
}
catch (IOException ex)
{
    Console.Error.WriteLine($"ERR {ex.Message}");
    return 2;
}

static string Send(string commandLine)
{
    using var pipe = new NamedPipeClientStream(
        ".",
        pipeName,
        PipeDirection.InOut);

    pipe.Connect(3000);

    var utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
    using var reader = new StreamReader(pipe, utf8NoBom, leaveOpen: true);
    using var writer = new StreamWriter(pipe, utf8NoBom, leaveOpen: true)
    {
        AutoFlush = true
    };

    writer.WriteLine(commandLine);
    writer.Flush();
    return reader.ReadLine() ?? "ERR Empty response.";
}

static void PrintUsage()
{
    Console.WriteLine("""
    KeepAwake.Cli

    Usage:
      keep-awake status
      keep-awake stop
      keep-awake toggle
      keep-awake start indefinite
      keep-awake start --duration 30m
      keep-awake start --until 23:00
      keep-awake start --while-process ffmpeg

    The desktop app must be running because commands are sent over a local named pipe.
    """);
}
