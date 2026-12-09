using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace Mishka
{
    public static class MouseSimulator
    {
        [DllImport("user32.dll", SetLastError = true)]
        static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        [DllImport("user32.dll")]
        static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll")]
        static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);

        [DllImport("kernel32.dll")]
        static extern uint SetThreadExecutionState(uint esFlags);
        
        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct LASTINPUTINFO
        {
            public uint cbSize;
            public uint dwTime;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct INPUT
        {
            public uint type;
            public InputUnion u;
        }

        [StructLayout(LayoutKind.Explicit)]
        struct InputUnion
        {
            [FieldOffset(0)] public MOUSEINPUT mi;
            [FieldOffset(0)] public KEYBDINPUT ki;
            [FieldOffset(0)] public HARDWAREINPUT hi;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct HARDWAREINPUT
        {
            public uint uMsg;
            public ushort wParamL;
            public ushort wParamH;
        }

        const uint INPUT_MOUSE = 0;
        const uint MOUSEEVENTF_MOVE = 0x0001;
        
        // Execution State flags to prevent screen saver and sleep
        const uint ES_CONTINUOUS = 0x80000000;
        const uint ES_DISPLAY_REQUIRED = 0x00000002;
        const uint ES_SYSTEM_REQUIRED = 0x00000001;
        
        private static Thread? jiggleThread;
        private static Thread? userActivityMonitorThread;
        private static volatile bool isRunning = false;
        private static volatile bool isPausedByUserActivity = false;
        private static volatile bool zenMode = false;
        private static volatile bool stopOnUserActivity = true;
        private static volatile int intervalMs = 1000;
        private static volatile int userInactivityTimeoutSeconds = 30;
        private static volatile bool userActivityMonitorRunning = false;
        private static uint lastSimulatedInputTick = 0;
        private static POINT lastSimulatedCursorPos = new POINT();
        private static readonly object simLock = new object();
        
        public static event EventHandler? StatusChanged;
        
        public static void Start(bool virtualMode = false, int interval = 1000, bool stopOnUserActivity = true, int userInactivityTimeoutSeconds = 30)
        {
            if (isRunning) return;

            zenMode = virtualMode;
            intervalMs = interval;
            MouseSimulator.stopOnUserActivity = stopOnUserActivity;
            MouseSimulator.userInactivityTimeoutSeconds = userInactivityTimeoutSeconds;
            isRunning = true;
            isPausedByUserActivity = false;

            SetThreadExecutionState(ES_CONTINUOUS | ES_DISPLAY_REQUIRED | ES_SYSTEM_REQUIRED);
            
            jiggleThread = new Thread(JiggleLoop);
            jiggleThread.IsBackground = true;
            jiggleThread.Start();

            StartUserActivityMonitor();

            StatusChanged?.Invoke(null, EventArgs.Empty);
        }
        
        public static void Stop()
        {
            isRunning = false;
            isPausedByUserActivity = false;
            StopUserActivityMonitor();
            jiggleThread?.Join(100);
            
            // Restore normal power management
            SetThreadExecutionState(ES_CONTINUOUS);
            
            StatusChanged?.Invoke(null, EventArgs.Empty);
        }
        
        public static void SetZenMode(bool virtualMode)
        {
            zenMode = virtualMode;
            StatusChanged?.Invoke(null, EventArgs.Empty);
        }

        public static void UpdateSettings(int interval, bool stopOnUserActivity, int userInactivityTimeoutSeconds)
        {
            intervalMs = interval;
            MouseSimulator.stopOnUserActivity = stopOnUserActivity;
            MouseSimulator.userInactivityTimeoutSeconds = userInactivityTimeoutSeconds;

            if (!stopOnUserActivity && isPausedByUserActivity)
            {
                Resume();
            }
        }

        public static void Pause()
        {
            isPausedByUserActivity = true;
            StatusChanged?.Invoke(null, EventArgs.Empty);
        }

        public static void Resume()
        {
            isPausedByUserActivity = false;
            StatusChanged?.Invoke(null, EventArgs.Empty);
        }

        private static void StartUserActivityMonitor()
        {
            if (userActivityMonitorRunning) return;
            userActivityMonitorRunning = true;

            userActivityMonitorThread = new Thread(UserActivityMonitorLoop);
            userActivityMonitorThread.IsBackground = true;
            userActivityMonitorThread.Start();
        }

        private static void StopUserActivityMonitor()
        {
            userActivityMonitorRunning = false;
            userActivityMonitorThread?.Join(200);
            userActivityMonitorThread = null;
        }

        private static void UserActivityMonitorLoop()
        {
            while (userActivityMonitorRunning)
            {
                try
                {
                    var lastInputInfo = new LASTINPUTINFO
                    {
                        cbSize = (uint)Marshal.SizeOf<LASTINPUTINFO>()
                    };
                    if (GetLastInputInfo(ref lastInputInfo))
                    {
                        uint currentTicks = unchecked((uint)Environment.TickCount);
                        uint idleTicks = currentTicks - lastInputInfo.dwTime;
                        int idleSeconds = (int)(idleTicks / 1000);

                        bool isOwnSimulatedInput = false;
                        if (!isPausedByUserActivity)
                        {
                            uint simTick;
                            POINT simPos;
                            lock (simLock)
                            {
                                simTick = lastSimulatedInputTick;
                                simPos = lastSimulatedCursorPos;
                            }

                            int deltaFromSim = unchecked((int)(lastInputInfo.dwTime - simTick));
                            if (simTick != 0 && deltaFromSim >= -20 && deltaFromSim <= 60)
                            {
                                if (GetCursorPos(out POINT currentPos) &&
                                    Math.Abs(currentPos.X - simPos.X) <= 2 &&
                                    Math.Abs(currentPos.Y - simPos.Y) <= 2)
                                {
                                    isOwnSimulatedInput = true;
                                }
                            }
                        }

                        if (!isOwnSimulatedInput && idleSeconds < 2)
                        {
                            if (isRunning && !isPausedByUserActivity && stopOnUserActivity)
                            {
                                Pause();
                            }
                        }
                        else if (isPausedByUserActivity && idleSeconds >= userInactivityTimeoutSeconds)
                        {
                            Resume();
                        }
                    }
                }
                catch { }

                Thread.Sleep(500);
            }
        }

        public static bool IsRunning => isRunning;
        public static bool IsZenMode => zenMode;
        public static int Interval => intervalMs;
        public static bool IsPausedByUserActivity => isPausedByUserActivity;
        public static bool StopOnUserActivity => stopOnUserActivity;
        public static int UserInactivityTimeoutSeconds => userInactivityTimeoutSeconds;
        
        private static void SendMouseMove(int dx, int dy)
        {
            var inputs = new INPUT[]
            {
                new INPUT
                {
                    type = INPUT_MOUSE,
                    u = new InputUnion
                    {
                        mi = new MOUSEINPUT
                        {
                            dx = dx,
                            dy = dy,
                            mouseData = 0,
                            dwFlags = MOUSEEVENTF_MOVE,
                            time = 0,
                            dwExtraInfo = IntPtr.Zero
                        }
                    }
                }
            };

            lock (simLock)
            {
                lastSimulatedInputTick = unchecked((uint)Environment.TickCount);
                SendInput(1, inputs, Marshal.SizeOf<INPUT>());
                lastSimulatedInputTick = unchecked((uint)Environment.TickCount);
                GetCursorPos(out lastSimulatedCursorPos);
            }
        }

        private static void JiggleLoop()
        {
            while (isRunning)
            {
                if (!isPausedByUserActivity)
                {
                    try
                    {
                        // Keep system and display awake in both modes
                        SetThreadExecutionState(ES_CONTINUOUS | ES_DISPLAY_REQUIRED | ES_SYSTEM_REQUIRED);

                        if (zenMode)
                        {
                            // Zen mode: 0-pixel relative mouse input resets Windows idle timer
                            // (prevents screensaver and lock screen) without moving the cursor
                            SendMouseMove(0, 0);
                        }
                        else
                        {
                            // Physical mode: Visible cursor jiggle + resets Windows idle timer
                            SendMouseMove(5, 0);
                            Thread.Sleep(50);
                            SendMouseMove(-5, 0);
                        }
                    }
                    catch { }
                }
                
                Thread.Sleep(intervalMs);
            }
        }
    }
}
