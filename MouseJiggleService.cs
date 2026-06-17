namespace KeepAwake;

internal sealed class MouseJiggleService
{
    private DateTimeOffset _lastMove = DateTimeOffset.MinValue;

    public void Tick(bool enabled, TimeSpan minimumIdle, TimeSpan interval, UserIdleService idleService, DateTimeOffset now)
    {
        if (!enabled || idleService.GetIdleTime() < minimumIdle || now - _lastMove < interval)
        {
            return;
        }

        var original = Cursor.Position;
        Cursor.Position = new Point(original.X + 1, original.Y);
        Cursor.Position = original;
        _lastMove = now;
    }
}
