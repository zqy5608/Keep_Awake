# Keep Awake

Windows desktop app inspired by Amphetamine for macOS. It keeps Windows awake by using the native `SetThreadExecutionState` API.

The desktop UI keeps the full WinForms feature surface while adopting `animal-island-ui` inspired fonts, colors, rounded cards, and soft island controls.

## Current Features

- Keep the system awake indefinitely.
- Keep the system awake for a fixed number of minutes.
- Keep the system awake until a chosen clock time.
- Keep the system awake while a selected process name is running.
- Optional display wake lock, so the screen can stay on as well.
- Tray icon with quick open, start, stop, and exit actions.
- Low-battery protection, battery-power auto-stop, charging and energy-saver detection, screen saver control, idle lock, optional mouse movement, lid policy diagnostics, saved preferences, default session duration, tray remaining-time text, Chinese/English language selection, Windows Toast notifications with tray fallback, custom tray icon and notification sound, startup-to-tray, manual session restore, independent Trigger startup, system theme following, 12/24-hour status text, settings import/export, session history with CSV/JSON export, Trigger hit counts, Trigger priorities and manual-session conflict policies, a multi-rule Trigger panel with process, foreground process, window-title, command-line, service, power, Wi-Fi/VPN/network, display mode, storage, file-state, time/idle, CPU/GPU activity, device, audio-output, and camera/microphone usage conditions, hotkeys for session and display wake, launch-at-login, Drive Alive, directory activity monitoring, and a debug view.
- Local named-pipe control plus a scriptable CLI for status, start, stop, and toggle commands.
- PowerShell module wrapper in `powershell\KeepAwake` for `Get-KeepAwakeStatus`, `Start-KeepAwake`, `Stop-KeepAwake`, and `Switch-KeepAwake`.

## Product Plan

The Windows feature mapping and roadmap live in [docs/windows-feature-list.md](docs/windows-feature-list.md).

## Run

```powershell
dotnet run --project .\KeepAwake.csproj
```

## CLI

The desktop app must be running first. The CLI talks to it through a local named pipe, so it is also usable from PowerShell scripts.

```powershell
dotnet build .\cli\KeepAwake.Cli\KeepAwake.Cli.csproj
.\cli\KeepAwake.Cli\bin\Debug\net9.0-windows\KeepAwake.Cli.exe status
.\cli\KeepAwake.Cli\bin\Debug\net9.0-windows\KeepAwake.Cli.exe start --duration 30m
.\cli\KeepAwake.Cli\bin\Debug\net9.0-windows\KeepAwake.Cli.exe start --until 23:00
.\cli\KeepAwake.Cli\bin\Debug\net9.0-windows\KeepAwake.Cli.exe start --while-process ffmpeg
.\cli\KeepAwake.Cli\bin\Debug\net9.0-windows\KeepAwake.Cli.exe stop
```

## Publish

```powershell
dotnet publish .\KeepAwake.csproj -c Release -r win-x64 --self-contained false
```

The first version intentionally keeps the implementation small and auditable. Future Amphetamine-aligned features can include richer device triggers, Windows Toast notifications, and deeper customization.
