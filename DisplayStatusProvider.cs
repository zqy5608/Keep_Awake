namespace KeepAwake;

internal interface IDisplayStatusProvider
{
    bool HasExternalDisplay();

    bool IsExtendedMode();

    bool IsMirroredMode();
}

internal sealed class WindowsDisplayStatusProvider : IDisplayStatusProvider
{
    public bool HasExternalDisplay()
    {
        return Screen.AllScreens.Length > 1;
    }

    public bool IsExtendedMode()
    {
        return Screen.AllScreens
            .Select(screen => screen.Bounds.Location)
            .Distinct()
            .Count() > 1;
    }

    public bool IsMirroredMode()
    {
        return HasExternalDisplay() && !IsExtendedMode();
    }
}
