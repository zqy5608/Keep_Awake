# Keep Awake

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/download/dotnet/9.0)
[![Windows](https://img.shields.io/badge/Windows-10%2B%20x64-0078D6?logo=windows&logoColor=white)](https://github.com/zqy5608/Keep_Awake/releases)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![Build and release](https://github.com/zqy5608/Keep_Awake/actions/workflows/build.yml/badge.svg)](https://github.com/zqy5608/Keep_Awake/actions/workflows/build.yml)

Keep Awake is a Windows tray utility that holds a PC awake during a download, render, copy, or meeting. It is inspired by [Amphetamine](https://apps.apple.com/app/amphetamine/id937984704) on macOS. The app asks Windows to stay awake through `SetThreadExecutionState`. Mouse movement stays off unless you turn it on.

The window is a .NET 9 WinForms app with rounded cards, Nunito and ZCOOL KuaiLe, and a light or dark theme that follows Windows. Chinese is the default language. English is a setting.

## Screenshots

<!-- TODO(screenshots): the repository has no UI captures yet. Add real PNGs under docs/images/ and replace this list. Do not commit generated or placeholder images. -->

**TODO: capture these on Windows and commit them under `docs/images/`.**

1. Main window while idle, light theme, with the tray icon visible.
2. An active timed session, including the status card and the tray remaining-time text.
3. The Trigger editor with one saved rule.
4. The same main window after Windows is switched to dark mode.

## Features

**Sessions**

- Stay awake indefinitely, for a number of minutes, until a clock time, or while a chosen process is running.
- Keep the display on, or let the screen turn off while the system stays awake.
- Tray icon with open, start, stop, and exit. Closing the window returns to the tray.
- Remaining time on the tray icon. Quick durations from the tray menu.
- `Ctrl+Alt+K` starts or stops the default timed session. `Ctrl+Alt+D` toggles display wake.
- Startup to tray, launch at login, and optional restore of the last manual session.

**Protection**

- Low-battery protection stops a session under a threshold you set. It is on by default.
- Optional stop when the laptop switches to battery power.
- Windows energy-saver and charging state can start or block a Trigger.
- Screen saver can stay allowed or be paused for the session, then restored.
- Optional lock after the user has been idle.
- Mouse movement is off unless you enable it. It moves the pointer one pixel and puts it back.
- Lid-close behavior is read from the current power plan with `powercfg` and shown as a diagnostic. The app leaves that policy as Windows set it.
- The wake request is released when you stop, when the app exits, and when Windows suspends or ends the session.

**Triggers**

A Trigger starts a keep-awake session when its conditions match. Rules can require every condition or any one of them, and they have a priority and a policy for an already-running manual session. Hit counts are saved.

Conditions include:

- Process running, foreground process, window title, command line, and Windows service
- AC connected or disconnected, charging, battery above or below a percent, energy saver
- Local IP, DNS server, network interface, Wi-Fi SSID, and VPN
- External display, extended display, and mirrored display
- Mounted drive, file exists, file missing, and file changed recently
- CPU, GPU, disk throughput, and network throughput
- USB, Bluetooth, and audio device present
- Camera, microphone, or audio output in use
- System idle and a time window, including a window that crosses midnight

**Other tools**

- Drive Alive periodically touches a chosen drive so it is less likely to spin down.
- A directory watch can treat recent file writes as activity.
- Session history with CSV and JSON export, plus settings import and export.
- Toast notifications, with a tray balloon if toast is unavailable. Optional custom tray icon and notification sound.
- A debug view for the current session, power state, and Trigger hits.
- A local CLI and a PowerShell module. Both talk to the running app over a local named pipe.

## Install

Windows 10 or later, 64-bit.

1. Open the [Releases](https://github.com/zqy5608/Keep_Awake/releases) page.
2. Download `KeepAwake-win-x64.zip` from a `v*` tag, for example `v1.0.0`.
3. Unzip it and run `KeepAwake.exe`. The app sits in the tray.

The zip from that workflow is self-contained, so a separate .NET install is unnecessary. The executables are unsigned. Windows SmartScreen may ask you to confirm the file until a signed build exists.

A release appears after a `v*` tag is pushed. Before the first tag, build from source.

The zip also contains `KeepAwake.Cli.exe` and `powershell/KeepAwake/KeepAwake.psm1`.

```powershell
.\KeepAwake.Cli.exe status
.\KeepAwake.Cli.exe start --duration 30m
.\KeepAwake.Cli.exe start --until 23:00
.\KeepAwake.Cli.exe start --while-process ffmpeg
.\KeepAwake.Cli.exe stop

Import-Module .\powershell\KeepAwake\KeepAwake.psm1
Get-KeepAwakeStatus
Start-KeepAwake -Duration 30m
Stop-KeepAwake
```

The desktop app has to be running. The CLI sends one line over the local named pipe `KeepAwake.LocalControl`.

## Build from source

Install the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) on Windows. The projects target `net9.0-windows` and use Windows Forms, so they build on Windows.

```powershell
dotnet build .\KeepAwake.csproj -c Release
dotnet build .\cli\KeepAwake.Cli\KeepAwake.Cli.csproj -c Release
dotnet run --project .\KeepAwake.csproj
```

A framework-dependent publish, for a machine that already has the .NET 9 desktop runtime:

```powershell
dotnet publish .\KeepAwake.csproj -c Release -r win-x64 --self-contained false
```

## Tests

The test project is a small console runner. It covers the session controller, settings persistence, Trigger matching, history export, lid-policy parsing, and the local command parser.

```powershell
dotnet run --project .\tests\KeepAwake.Tests\KeepAwake.Tests.csproj -c Release
```

GitHub Actions runs that command, plus Release builds of the app and the CLI, on `windows-latest` for pull requests and pushes to `main`. Pushing a tag that starts with `v` also publishes `KeepAwake-win-x64.zip`, `KeepAwake.exe`, and `KeepAwake.Cli.exe` to a GitHub Release. See [`.github/workflows/build.yml`](.github/workflows/build.yml).

## How it works

Keep Awake calls [`SetThreadExecutionState`](https://learn.microsoft.com/windows/win32/api/winbase/nf-winbase-setthreadexecutionstate) in `kernel32`. An active session passes `ES_CONTINUOUS | ES_SYSTEM_REQUIRED`. Display wake adds `ES_DISPLAY_REQUIRED`. Stopping the session, exiting, suspending, or ending the Windows session calls the API again with `ES_CONTINUOUS` so Windows returns to its own idle policy.

Battery percent comes from `SystemInformation.PowerStatus`. Energy Saver comes from `GetSystemPowerStatus`. Low-battery protection refuses to hold the wake request when the machine is on battery and the charge is under the threshold. A desktop with no battery is treated as plugged in.

Lid-close action is a read of the current power scheme (`powercfg /query` for the lid setting). The values are shown so you can see whether closing the lid will sleep the machine. That read leaves the power plan unchanged.

Language, theme, Triggers, and the last manual session are stored under `%AppData%\KeepAwake`. Set `KEEPAWAKE_APPDATA` to point that folder somewhere else, which is also how isolated checks avoid the real profile. The saved language is applied when the process starts.

Trigger decisions run in the app on a one-second timer. Providers read process lists, foreground window, network, display, storage, and device state on the machine. Those readings stay on this PC.

## Roadmap

The feature map in [docs/windows-feature-list.md](docs/windows-feature-list.md) is implemented in this tree. Next work that is still open:

- Capture the screenshots listed above.
- Code-sign the Release executables, and add an installer, so SmartScreen is quieter.
- Let a Trigger carry its own low-battery, idle-lock, and screen-saver choices. Today those follow the app settings. A rule chooses sleep prevention and display wake.

Build history is in [docs/dev/implementation-log.md](docs/dev/implementation-log.md).

## Author

Qingyi Zhao (Daniel), a full-stack and AI product engineer. This repository is a portfolio project for software roles in the United States.

GitHub: [@zqy5608](https://github.com/zqy5608)

## License

Application code is [MIT](LICENSE), copyright 2026 Qingyi Zhao.

Nunito and ZCOOL KuaiLe are bundled under the SIL Open Font License 1.1. Details are in [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

## 简体中文

Keep Awake 是一个 Windows 托盘工具，在下载、渲染、拷贝或会议期间让电脑保持唤醒。它通过 `SetThreadExecutionState` 向系统申请保持唤醒。鼠标轻移需要在设置里单独打开。界面默认简体中文，可在设置中改为英文，保存后在下次启动时用于整个界面。

可以从 [Releases](https://github.com/zqy5608/Keep_Awake/releases) 下载 `KeepAwake-win-x64.zip`（需要先推送 `v*` 标签才会生成），解压后运行 `KeepAwake.exe`。从源码构建需要 Windows 上的 .NET 9 SDK，命令见上面的 Build from source。低电量保护默认开启。合盖行为只做电源计划诊断，不改系统策略。设置和会话历史写在本机的 `%AppData%\KeepAwake`。
