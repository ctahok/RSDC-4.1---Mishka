# Mishka Release Notes

## Version 1.3.11 (2026-12-09)

### 🐛 Bug Fixes
- **Screensaver & Screen Lock Prevention**: Replaced `SetCursorPos` with Win32 `SendInput` (`MOUSEEVENTF_MOVE`) in `MouseSimulator.cs` so Windows resets the session idle timer in both Physical Mode (`±5px`) and Zen Mode (`0,0` relative move). Also enabled `SetThreadExecutionState` in both modes.
- **Visible Physical Jiggle**: Physical Mode now moves the cursor `±5px` with a `50ms` pause so movement is visible.
- **Self-Input Filtering**: Updated `UserActivityMonitorLoop()` to distinguish Mishka's own `SendInput` calls from real user input so auto-pause doesn't trigger on itself.
- **Live Zen Mode Toggle**: Added `MouseSimulator.SetZenMode()` and wired it into `MainWindow` so toggling Zen Mode while running takes effect immediately.

### 🔧 Technical Improvements
- Bumped `Mishka.csproj` version metadata (`Version`, `AssemblyVersion`, `FileVersion`, `InformationalVersion`) to `1.3.11`.

---

## Version 1.3.10 (2026-12-08)

### 🐛 Bug Fixes
- Fixed `AboutWindow` clipping the bottom copyright line (`©Copyright "iliko" 2026`) by using `SizeToContent="Height"` and explicit spacer row height (`15px`).

### 🔧 Technical Improvements
- Updated `artifacts/Mishka/build.ps1` to stop any running `Mishka.exe` instance before publishing so `artifacts/output/Mishka.exe` always updates cleanly.
- Bumped `Mishka.csproj` version metadata (`Version`, `AssemblyVersion`, `FileVersion`, `InformationalVersion`) to `1.3.10`.

---

## Version 1.3.9 (2026-12-08)

### 🎯 What's New
- **Resizable Settings Window**: Settings dialog now supports resizing (`CanResize` with `460×400` minimum size) and defaults to `500×520`.
- **Wrapped Setting Labels**: `"Stop jiggling when user touches mouse/keyboard"` wraps cleanly and fits without clipping.
- **Live Settings Updates**: Changes to jiggle interval, user-activity pause, and inactivity timeout apply immediately while jiggling is running.

### 🐛 Bug Fixes
- Fixed `MouseSimulator.JiggleLoop()` ignoring `isPausedByUserActivity`, which caused mouse jiggling to continue even when user activity was detected.
- Fixed `GetLastInputInfo` P/Invoke call by initializing `LASTINPUTINFO.cbSize` (`Marshal.SizeOf<LASTINPUTINFO>()`) so Windows input idle detection works reliably.
- Fixed `MainWindow.ShowSettings()` not propagating updated jiggle settings to an already-running `MouseSimulator`.

### 🔧 Technical Improvements
- **Build Quality**: Clean Release build and publish with 0 errors and 0 warnings (`artifacts/output/Mishka.exe`).
- **Versioning**: `Mishka.csproj` (`Version`, `AssemblyVersion`, `FileVersion`, `InformationalVersion`) set to `1.3.9`.

---

## Version 1.3.6 (2026-11-23)

- Fixed About window version text layout and .NET SDK 11 publish (`PublishSingleFile=false`).
- Added assembly version metadata and fixed P/Invoke and nullable compiler warnings.

---

## Version 1.1.1 (2026-02-17)

### 🎯 What's New
- **Minimal Mouse Movement**: Reduced physical mode movement from 5 pixels to 1 pixel (barely noticeable)
- **Dynamic Version Display**: About window now shows version automatically from assembly metadata
- **Faster Response**: Movement delay reduced to 10ms for near-instant return to original position

### 🐛 Bug Fixes
- Fixed screen lock prevention using official Windows `SetThreadExecutionState` API
- Fixed single-file publish compatibility with `Environment.ProcessPath` (replaced `Assembly.Location`)
- Fixed all C# nullable reference type warnings (CS8618, CS8600, CS8602)
- Fixed IL3000 warning for single-file app compatibility
- Fixed namespace ambiguity errors (CS0104) in MessageBox and Timer references

### 🔧 Technical Improvements
- **Build Quality**: Clean build with 0 errors and 0 warnings
- **Modern C# Support**: Full .NET 8 nullable reference types compliance
- **Reliable Prevention**: Uses `ES_CONTINUOUS | ES_DISPLAY_REQUIRED | ES_SYSTEM_REQUIRED` flags
- **Executable Size**: 286 KB (framework-dependent)

### 📦 Distribution
- **Framework-Dependent**: Requires .NET 8 Runtime on target machine
- **Single-File**: Published as single executable
- **Platform**: Windows 10/11 (x64)

### 🎮 Usage
- **Physical Mode** (default): 1-pixel cursor jiggle every second
  - Movement is barely visible but prevents screen lock
  - SetThreadExecutionState keeps system awake
  
- **Zen Mode** (enable both checkboxes): No cursor movement at all
  - Pure execution state API usage
  - Completely invisible to user
  - Still prevents screen lock and sleep

### 🔄 Migration from 1.1.0
- Simply replace the executable
- No settings changes required
- Movement is now much more subtle

---

## Version 1.1.0 (2026-02-13)

### Initial Features
- Mouse jiggling to prevent screen saver
- System tray integration with 🖱️ icon
- Global hotkey support (Ctrl+Shift+J)
- Schedule automation (Mon-Fri 9-5)
- Settings persistence
- Auto-startup with Windows
- Dark theme UI with high contrast

---

## Installation

### Requirements
- Windows 10/11 (64-bit)
- .NET 8 Runtime ([Download](https://dotnet.microsoft.com/download/dotnet/8.0))

### Quick Start
1. Download `Mishka.exe` from releases
2. Run the executable
3. Check "Enable jiggle?" to start
4. Optionally enable "Zen jiggle?" for invisible mode

### Building from Source
```bash
cd artifacts/Mishka
dotnet publish -c Release -o ../output
```

Output: `output/Mishka.exe`

---

**Copyright © "iliko" 2026**  
**License**: MIT  
**GitHub**: https://github.com/ctahok/RSDC-4.1---Mishka
