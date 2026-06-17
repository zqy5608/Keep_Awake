namespace KeepAwake;

internal sealed partial class MainForm
{
    private void StartLocalControlServer()
    {
        _localControlServer.Start();
        _activityLog.Add("Local control server started");
    }

    private string HandleLocalControlCommand(string commandLine)
    {
        if (IsDisposed || Disposing)
        {
            return "ERR Keep Awake is closing.";
        }

        if (InvokeRequired)
        {
            var expired = 0;
            var completion = new TaskCompletionSource<string>();
            BeginInvoke(new Action(() =>
            {
                if (System.Threading.Interlocked.CompareExchange(ref expired, 0, 0) == 1)
                {
                    return;
                }

                try
                {
                    completion.TrySetResult(HandleLocalControlCommandOnUi(commandLine));
                }
                catch (Exception ex)
                {
                    completion.TrySetResult($"ERR {ex.Message}");
                }
            }));

            if (!completion.Task.Wait(TimeSpan.FromSeconds(3)))
            {
                System.Threading.Interlocked.Exchange(ref expired, 1);
                return "ERR UI thread did not respond.";
            }

            return completion.Task.GetAwaiter().GetResult();
        }

        return HandleLocalControlCommandOnUi(commandLine);
    }

    private string HandleLocalControlCommandOnUi(string commandLine)
    {
        if (!LocalControlCommandParser.TryParse(commandLine, out var command, out var error) || command is null)
        {
            return $"ERR {error}";
        }

        return command.Action switch
        {
            LocalControlAction.Status => BuildLocalControlStatus(),
            LocalControlAction.Stop => StopFromLocalControl(),
            LocalControlAction.Toggle => ToggleFromLocalControl(),
            LocalControlAction.StartIndefinite => StartFromLocalControl(
                AwakeSessionKind.Indefinite,
                null,
                null,
                "OK started indefinite session"),
            LocalControlAction.StartDuration => StartDurationFromLocalControl(command.DurationMinutes!.Value),
            LocalControlAction.StartUntil => StartUntilFromLocalControl(command.UntilTime!.Value),
            LocalControlAction.StartProcess => StartProcessFromLocalControl(command.ProcessName),
            _ => "ERR Unsupported command."
        };
    }

    private string BuildLocalControlStatus()
    {
        var session = _controller.CurrentSession;
        var mode = session?.Kind.ToString() ?? "None";
        var keepingAwake = _controller.IsKeepingAwake ? "true" : "false";
        return $"STATUS active={session is not null}; keepingAwake={keepingAwake}; mode={mode}; title={_controller.StatusTitle}; details={_controller.StatusDetails}";
    }

    private string StopFromLocalControl()
    {
        StopSession("Stopped by CLI.");
        return "OK stopped";
    }

    private string ToggleFromLocalControl()
    {
        if (_controller.CurrentSession is not null)
        {
            StopSession("Stopped by CLI toggle.");
            return "OK toggled stopped";
        }

        return StartFromLocalControl(
            AwakeSessionKind.Indefinite,
            null,
            null,
            "OK toggled started indefinite session");
    }

    private string StartDurationFromLocalControl(int minutes)
    {
        var clamped = Math.Clamp(minutes, (int)_durationMinutes.Minimum, (int)_durationMinutes.Maximum);
        _durationRadio.Checked = true;
        _durationMinutes.Value = clamped;
        return StartFromLocalControl(
            AwakeSessionKind.Duration,
            DateTimeOffset.Now.AddMinutes(clamped),
            null,
            $"OK started duration session for {clamped} minutes");
    }

    private string StartUntilFromLocalControl(TimeOnly untilTime)
    {
        var target = DateTime.Today.Add(untilTime.ToTimeSpan());
        if (target <= DateTime.Now)
        {
            target = target.AddDays(1);
        }

        _untilTimeRadio.Checked = true;
        _untilTimePicker.Value = target;
        return StartFromLocalControl(
            AwakeSessionKind.UntilTime,
            new DateTimeOffset(target),
            null,
            $"OK started until session for {target:HH:mm}");
    }

    private string StartProcessFromLocalControl(string? processName)
    {
        if (string.IsNullOrWhiteSpace(processName))
        {
            return "ERR Process name is required.";
        }

        _processRadio.Checked = true;
        _processComboBox.Text = processName;
        return StartFromLocalControl(
            AwakeSessionKind.WhileProcessRuns,
            null,
            processName,
            $"OK started process session for {processName}");
    }

    private string StartFromLocalControl(
        AwakeSessionKind kind,
        DateTimeOffset? endsAt,
        string? processName,
        string response)
    {
        if (!_preventSleepCheckBox.Checked && !_keepDisplayCheckBox.Checked)
        {
            return "ERR At least one wake option must be enabled.";
        }

        if (kind == AwakeSessionKind.Indefinite)
        {
            _indefiniteRadio.Checked = true;
        }

        StartSession(CreateSession(kind, endsAt, processName));
        return response;
    }
}
