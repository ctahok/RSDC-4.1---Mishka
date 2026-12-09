# Mishka 🖱️ v1.3.11

Mishka (Russian for "Little Mouse") is a robust, high-visibility mouse jiggler application for Windows 11. It prevents screen saver activation and system sleep by simulating mouse activity with advanced features like scheduled automation, global hotkeys, and system tray integration.

## ✨ Features

- 🖱️ **System Tray Integration**: Minimize to tray to keep your taskbar clean. Double-click to restore.
- ⚙️ **Advanced Settings**: Configure jiggle intervals, start delay, user-activity auto-pause, inactivity timeout, startup behavior, and global hotkeys in a resizable settings window.
- ⌨️ **Global Hotkeys**: Show or hide the application from anywhere using a custom key combination (Default: `Ctrl+Shift+J`).
- 🛡️ **Conflict Detection**: Automatically detects if your chosen hotkey is already in use by another application and prevents saving problematic shortcuts.
- 📅 **Scheduled Automation**: Set specific days and times for Mishka to work automatically (e.g., Mon-Fri, 09:00 - 17:00).
- 🚀 **Auto-Startup**: Option to start automatically with Windows via the registry.
- 👻 **Tray-Only Mode**: "Start Minimized" option allows the app to launch directly to the system tray without showing a window.
- 🎯 **Dual Jiggle Modes**:
  - **Physical Mode**: Slightly moves the mouse cursor back and forth.
  - **Zen Mode**: Minimal, barely-visible cursor movement (1 pixel) that prevents screensaver activation and system sleep without being distracting.
- 🎨 **High-Visibility UI**: A clean, modern Fluent 2-inspired light theme with maximum contrast for better accessibility.
- 🔍 **Runtime Validation**: Automatically detects if the required .NET 8 Runtime is missing and provides a direct download link.
- 🛠️ **Robust Stability**: Thread-safe implementation with comprehensive error handling to prevent hangs and crashes.

## 🆕 What's New in v1.3.11

- **Fixed**: Screensaver & screen lock prevention now works reliably in both **Physical Mode** and **Zen Mode** by using Win32 `SendInput` (`MOUSEEVENTF_MOVE`) instead of `SetCursorPos` (which did not reset Windows' input idle timer)
- **Fixed**: Physical Mode now visibly jiggles the cursor (`±5px` via `SendInput`) while resetting the Windows idle timer; Zen Mode sends `0,0` relative `SendInput` to reset the idle timer without moving the cursor
- **Fixed**: User-activity auto-pause (`GetLastInputInfo`) now distinguishes Mishka's own `SendInput` events from real user mouse/keyboard input
- **Fixed**: Toggling **Zen jiggle?** while jiggling is already running now switches modes immediately via `MouseSimulator.SetZenMode()`
- **Updated**: Assembly version metadata (`AssemblyVersion`, `FileVersion`, `InformationalVersion`) bumped to `1.3.11`

### Previous (v1.3.10)

- **Fixed**: About window bottom copyright line was clipped — switched `AboutWindow.xaml` to `SizeToContent="Height"` with clean row spacing so all text is fully visible
- **Improved**: `build.ps1` now stops any running `Mishka.exe` process before publishing so `artifacts/output/Mishka.exe` always updates cleanly
- **Updated**: Assembly version metadata (`AssemblyVersion`, `FileVersion`, `InformationalVersion`) bumped to `1.3.10`

### Previous (v1.3.9)

- **Fixed**: "Stop jiggling when user touches mouse/keyboard" now properly pauses jiggling on user input (`GetLastInputInfo` `cbSize` initialization and pause check in `JiggleLoop`)
- **Fixed**: Updating jiggle settings in the Settings dialog now applies immediately while jiggling is running
- **Fixed**: Settings window is now resizable (`CanResize` with minimum dimensions) and the `"Stop jiggling when user touches mouse/keyboard"` label wraps cleanly without clipping
- **Updated**: Assembly version metadata (`AssemblyVersion`, `FileVersion`, `InformationalVersion`) bumped to `1.3.9`

## 📋 System Requirements

- **OS**: Windows 11 (Recommended) or Windows 10.
- **Runtime**: [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0).

## 🚀 Quick Start

1. **Build the app** using the provided `build.ps1` script (see below).
2. **Run `Mishka.exe`**.
3. Use the **Gear Icon (⚙️)** to access settings and configure your hotkey and schedule.
4. Check **"Enable jiggle?"** to start preventing system sleep.

## 🛠️ Building from Source

Mishka includes a comprehensive PowerShell build script with multiple options.

### Basic Build
```powershell
.\build.ps1
```

### Build and Run Immediately
```powershell
.\build.ps1 -Run
```

### Install PowerShell Module
Mishka can also install a companion PowerShell module for CLI control:
```powershell
.\build.ps1 -InstallPSModule
```

### Clean and Build (Self-Contained)
If you want to create a portable version that includes the .NET runtime (~150 MB):
```powershell
.\build.ps1 -Clean -SelfContained
```

## 📂 Project Structure

- `MainWindow.xaml`: Main user interface.
- `SettingsWindow.xaml`: Configuration dialog with conflict detection.
- `TrayIconManager.cs`: Handles system tray icon and context menu.
- `HotkeyManager.cs`: Manages global keyboard shortcuts.
- `MouseSimulator.cs`: Core logic for physical and virtual mouse movement.
- `ScheduleManager.cs`: Logic for automated time-based jiggling.
- `SettingsManager.cs`: Persists user preferences to `%APPDATA%\Mishka\settings.json`.
- `RuntimeDetector.cs`: Environment validation for .NET 8.
- `Styles.xaml`: High-visibility Fluent 2 styling.

## 📜 Technical Details

Mishka interacts with the Windows API (`user32.dll`) to simulate input at a low level, ensuring compatibility with most system policies. It uses `RegisterHotKey` for reliable global shortcut handling and the Windows Registry for auto-startup persistence.

---
*Created by iliko - 2026*
