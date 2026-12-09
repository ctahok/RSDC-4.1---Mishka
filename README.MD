# Mishka: Advanced Mouse Jiggler Suite 🖱️ v1.3.11

Mishka is a professional-grade Windows utility designed to keep your system active and prevent screensaver activation, screen lock, or sleep. It offers both a polished WPF GUI application and a PowerShell CLI script/module for automation.

## 🌟 Key Features

- **Reliable Idle Prevention**: Uses Win32 `SendInput` (`MOUSEEVENTF_MOVE`) plus `SetThreadExecutionState` to prevent screensavers, screen lock, and sleep in both Physical and Zen modes.
- **Intuitive GUI**: Modern, high-visibility Fluent 2-inspired interface with a resizable Settings window.
- **PowerShell CLI**: Scriptable control via [MouseJiggle.ps1](./MouseJiggle.ps1) and the PowerShell module.
- **Intelligent Scheduling**: Automate jiggling based on your working hours and days.
- **Global Accessibility**: Use customizable hotkeys (with conflict detection) to show/hide the app instantly.
- **Dual Jiggle Modes**:
  - **Physical Mode**: Visible `±5px` cursor movement via `SendInput`.
  - **Zen Mode**: `0,0` relative `SendInput` that resets the Windows idle timer without moving the cursor.
- **Smart Activity Detection**: Automatically pauses jiggling when you touch the mouse or keyboard and resumes after configurable inactivity.

## 📂 Project Organization

- **[Mishka GUI App](./artifacts/Mishka)**: Core WPF application with full feature set.
- **[PowerShell Script](./MouseJiggle.ps1)**: Standalone PowerShell jiggler script.
- **[Build Artifacts](./artifacts)**: Compiled binaries (`artifacts/output/Mishka.exe`) and project state documentation.
- **[Release Notes](./RELEASE_NOTES.md)**: Detailed changelog and version history.

## 🚀 Getting Started

### Run Pre-built Executable
1. Ensure [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) is installed.
2. Run `artifacts/output/Mishka.exe`.
3. Check **"Enable jiggle?"** to start (optionally enable **"Zen jiggle?"** for invisible mode).

### Build from Source
1. Navigate to the Mishka directory:
   ```powershell
   cd artifacts/Mishka
   ```
2. Run the build script:
   ```powershell
   .\build.ps1 -Run
   ```

For detailed usage, configuration, and building options, please see the **[Mishka README](./artifacts/Mishka/README.md)**.

## 📜 Requirements

- Windows 10/11 (x64)
- [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0)

---
*© 2026 iliko*
