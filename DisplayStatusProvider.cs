namespace KeepAwake;

internal interface IDisplayStatusProvider
{
    bool HasExternalDisplay();
}

internal sealed class WindowsDisplayStatusProvider : IDisplayStatusProvider
{
    public bool HasExternalDisplay()
    {
        return Screen.AllScreens.Length > 1;
    }
}
