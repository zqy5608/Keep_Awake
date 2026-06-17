using System.Runtime.InteropServices;

namespace KeepAwake;

internal static class NativeHotKeyApi
{
    public const int DefaultHotKeyId = 0x4B41;
    public const int DisplayWakeHotKeyId = 0x4B42;
    public const int WmHotKey = 0x0312;
    private const uint ModAlt = 0x0001;
    private const uint ModControl = 0x0002;
    private const uint VkD = 0x44;
    private const uint VkK = 0x4B;

    public static bool RegisterDefault(IntPtr windowHandle)
    {
        return RegisterHotKey(windowHandle, DefaultHotKeyId, ModAlt | ModControl, VkK);
    }

    public static bool RegisterDisplayWake(IntPtr windowHandle)
    {
        return RegisterHotKey(windowHandle, DisplayWakeHotKeyId, ModAlt | ModControl, VkD);
    }

    public static void UnregisterDefault(IntPtr windowHandle)
    {
        UnregisterHotKey(windowHandle, DefaultHotKeyId);
    }

    public static void UnregisterDisplayWake(IntPtr windowHandle)
    {
        UnregisterHotKey(windowHandle, DisplayWakeHotKeyId);
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
}
