namespace KeepAwake;

internal interface IAwakeStateService
{
    void Apply(bool preventSystemSleep, bool keepDisplayOn);

    void Release();
}

internal sealed class WindowsAwakeStateService : IAwakeStateService
{
    public void Apply(bool preventSystemSleep, bool keepDisplayOn)
    {
        NativeAwakeApi.Apply(preventSystemSleep, keepDisplayOn);
    }

    public void Release()
    {
        NativeAwakeApi.Release();
    }
}
