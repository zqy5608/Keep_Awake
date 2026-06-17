using System.Runtime.InteropServices;

namespace KeepAwake;

internal sealed class ScreenSaverService : IDisposable
{
    private bool? _originalState;

    public void Apply(bool allowScreenSaver)
    {
        if (allowScreenSaver)
        {
            Restore();
            return;
        }

        if (_originalState is null)
        {
            _originalState = GetActive();
        }

        SetActive(false);
    }

    public void Restore()
    {
        if (_originalState is not { } original)
        {
            return;
        }

        SetActive(original);
        _originalState = null;
    }

    public void Dispose()
    {
        Restore();
    }

    private static bool GetActive()
    {
        var active = false;
        SystemParametersInfoGet(0x0010, 0, ref active, 0);
        return active;
    }

    private static void SetActive(bool active)
    {
        SystemParametersInfoSet(0x0011, active ? 1u : 0u, IntPtr.Zero, 0);
    }

    [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", SetLastError = true)]
    private static extern bool SystemParametersInfoGet(uint action, uint param, ref bool value, uint flags);

    [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", SetLastError = true)]
    private static extern bool SystemParametersInfoSet(uint action, uint param, IntPtr value, uint flags);
}
