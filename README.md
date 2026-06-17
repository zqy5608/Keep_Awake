# Keep Awake

Windows desktop app inspired by Amphetamine for macOS. It keeps Windows awake by using the native `SetThreadExecutionState` API.

## Current Features

- Keep the system awake indefinitely.
- Keep the system awake for a fixed number of minutes.
- Keep the system awake until a chosen clock time.
- Keep the system awake while a selected process name is running.
- Optional display wake lock, so the screen can stay on as well.
- Tray icon with quick open, start, stop, and exit actions.
- Low-battery protection, battery-power auto-stop, screen saver control, idle lock, optional mouse movement, saved preferences, settings import/export, session history, a minimal Trigger v1 panel, hotkey toggle, launch-at-login, Drive Alive, directory activity monitoring, and a debug view.

## Product Plan

The Windows feature mapping and roadmap live in [docs/windows-feature-list.md](docs/windows-feature-list.md).

## Run

```powershell
dotnet run --project .\KeepAwake.csproj
```

## Publish

```powershell
dotnet publish .\KeepAwake.csproj -c Release -r win-x64 --self-contained false
```

The first version intentionally keeps the implementation small and auditable. Future Amphetamine-aligned features can include saved rules, global shortcuts, launch-at-login, battery-aware defaults, and richer trigger combinations.
