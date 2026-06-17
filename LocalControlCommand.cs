namespace KeepAwake;

internal enum LocalControlAction
{
    Status,
    Stop,
    Toggle,
    StartIndefinite,
    StartDuration,
    StartUntil,
    StartProcess
}

internal sealed record LocalControlCommand(
    LocalControlAction Action,
    int? DurationMinutes = null,
    TimeOnly? UntilTime = null,
    string? ProcessName = null);

internal static class LocalControlCommandParser
{
    public static bool TryParse(string? commandLine, out LocalControlCommand? command, out string error)
    {
        command = null;
        error = string.Empty;

        var tokens = Split(commandLine);
        if (tokens.Count == 0)
        {
            error = "Missing command.";
            return false;
        }

        var verb = tokens[0].ToLowerInvariant();
        if (verb == "status")
        {
            command = new LocalControlCommand(LocalControlAction.Status);
            return true;
        }

        if (verb == "stop")
        {
            command = new LocalControlCommand(LocalControlAction.Stop);
            return true;
        }

        if (verb == "toggle")
        {
            command = new LocalControlCommand(LocalControlAction.Toggle);
            return true;
        }

        if (verb != "start")
        {
            error = $"Unknown command '{tokens[0]}'.";
            return false;
        }

        return TryParseStart(tokens, out command, out error);
    }

    private static bool TryParseStart(IReadOnlyList<string> tokens, out LocalControlCommand? command, out string error)
    {
        command = null;
        error = string.Empty;

        if (tokens.Count == 1 || IsMode(tokens[1], "indefinite", "forever"))
        {
            command = new LocalControlCommand(LocalControlAction.StartIndefinite);
            return true;
        }

        if (IsMode(tokens[1], "duration", "--duration", "-d"))
        {
            if (tokens.Count < 3 || !TryParseDuration(tokens[2], out var minutes))
            {
                error = "Duration must be a positive minute value, such as 30, 30m, or 2h.";
                return false;
            }

            command = new LocalControlCommand(LocalControlAction.StartDuration, DurationMinutes: minutes);
            return true;
        }

        if (IsMode(tokens[1], "until", "--until", "-u"))
        {
            if (tokens.Count < 3 || !TimeOnly.TryParse(tokens[2], out var untilTime))
            {
                error = "Until time must use a valid clock time, such as 23:00.";
                return false;
            }

            command = new LocalControlCommand(LocalControlAction.StartUntil, UntilTime: untilTime);
            return true;
        }

        if (IsMode(tokens[1], "process", "--while-process", "-p"))
        {
            var processName = string.Join(' ', tokens.Skip(2)).Trim();
            if (string.IsNullOrWhiteSpace(processName))
            {
                error = "Process name is required.";
                return false;
            }

            command = new LocalControlCommand(LocalControlAction.StartProcess, ProcessName: processName);
            return true;
        }

        error = $"Unknown start mode '{tokens[1]}'.";
        return false;
    }

    private static bool TryParseDuration(string value, out int minutes)
    {
        minutes = 0;
        var normalized = value.Trim().ToLowerInvariant();
        var multiplier = 1;

        if (normalized.EndsWith("m", StringComparison.Ordinal))
        {
            normalized = normalized[..^1];
        }
        else if (normalized.EndsWith("h", StringComparison.Ordinal))
        {
            normalized = normalized[..^1];
            multiplier = 60;
        }

        if (!int.TryParse(normalized, out var amount) || amount <= 0)
        {
            return false;
        }

        try
        {
            minutes = checked(amount * multiplier);
        }
        catch (OverflowException)
        {
            return false;
        }

        return minutes > 0;
    }

    private static bool IsMode(string value, params string[] modes)
    {
        return modes.Any(mode => string.Equals(value, mode, StringComparison.OrdinalIgnoreCase));
    }

    private static List<string> Split(string? commandLine)
    {
        var tokens = new List<string>();
        if (string.IsNullOrWhiteSpace(commandLine))
        {
            return tokens;
        }

        commandLine = commandLine.TrimStart('\uFEFF');
        var current = new List<char>();
        var inQuotes = false;
        foreach (var ch in commandLine)
        {
            if (ch == '"')
            {
                inQuotes = !inQuotes;
                continue;
            }

            if (char.IsWhiteSpace(ch) && !inQuotes)
            {
                AddToken(tokens, current);
                continue;
            }

            current.Add(ch);
        }

        AddToken(tokens, current);
        return tokens;
    }

    private static void AddToken(List<string> tokens, List<char> current)
    {
        if (current.Count == 0)
        {
            return;
        }

        tokens.Add(new string(current.ToArray()));
        current.Clear();
    }
}
