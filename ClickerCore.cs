using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using EvaClikr.Models;

namespace EvaClikr
{
    public class ClickerCore
    {
        [DllImport("user32.dll")]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelMouseProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll")]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll")]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string? lpModuleName);

        [DllImport("user32.dll")]
        private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, UIntPtr dwExtraInfo);

        private delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);

        private const int WH_MOUSE_LL = 14;
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_LBUTTONUP = 0x0202;
        private const int WM_RBUTTONDOWN = 0x0204;
        private const int WM_RBUTTONUP = 0x0205;

        private const uint MOUSEEVENTF_LEFTDOWN = 0x02;
        private const uint MOUSEEVENTF_LEFTUP = 0x04;
        private const uint MOUSEEVENTF_RIGHTDOWN = 0x08;
        private const uint MOUSEEVENTF_RIGHTUP = 0x10;

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT { public int x; public int y; }

        [StructLayout(LayoutKind.Sequential)]
        private struct MSLLHOOKSTRUCT
        {
            public POINT pt;
            public uint mouseData;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        private const uint LLMHF_INJECTED = 0x00000001;
        private const uint LLMHF_LOWER_IL_INJECTED = 0x00000002;

        private Settings _settings;
        private readonly Random _rng = new Random();

        private volatile bool _physLDown;
        private volatile bool _physRDown;

        private volatile bool _isActive;
        private IntPtr _hook = IntPtr.Zero;
        private LowLevelMouseProc? _proc;

        private Thread? _leftThread;
        private Thread? _rightThread;
        private CancellationTokenSource? _cts;
        private readonly object _settingsLock = new object();

        private readonly Stopwatch _clock = Stopwatch.StartNew();

        public event Action<bool>? StatusChanged;

        public ClickerCore(Settings settings)
        {
            _settings = settings;
        }

        public void UpdateSettings(Settings settings)
        {
            lock (_settingsLock) _settings = settings;
        }

        public void Start()
        {
            if (_isActive) return;
            _isActive = true;
            _cts = new CancellationTokenSource();
            InstallHook();
            _leftThread = new Thread(() => ClickLoop(true, _cts.Token)) { IsBackground = true, Priority = ThreadPriority.AboveNormal };
            _rightThread = new Thread(() => ClickLoop(false, _cts.Token)) { IsBackground = true, Priority = ThreadPriority.AboveNormal };
            _leftThread.Start();
            _rightThread.Start();
            StatusChanged?.Invoke(true);
        }

        public void Stop()
        {
            if (!_isActive) return;
            _isActive = false;
            _cts?.Cancel();
            _leftThread?.Join();
            _rightThread?.Join();
            _cts?.Dispose();
            _cts = null;
            UninstallHook();
            _physLDown = false;
            _physRDown = false;
            StatusChanged?.Invoke(false);
        }

        public void Toggle()
        {
            if (_isActive) Stop(); else Start();
        }

        public void ToggleLeftClick()
        {
            lock (_settingsLock) _settings.LeftClickEnabled = !_settings.LeftClickEnabled;
        }

        public void ToggleRightClick()
        {
            lock (_settingsLock) _settings.RightClickEnabled = !_settings.RightClickEnabled;
        }

        private void ClickLoop(bool left, CancellationToken token)
        {
            long nextDueMs = -1;
            while (!token.IsCancellationRequested)
            {
                Settings s;
                lock (_settingsLock) s = _settings;

                var buttonSettings = left ? s.LeftClick : s.RightClick;
                bool enabled = buttonSettings.Enabled;
                bool down = left ? _physLDown : _physRDown;

                if (!enabled || !down)
                {
                    nextDueMs = -1;
                    SleepShort(token, 2);
                    continue;
                }

                double cps = buttonSettings.CPS;
                if (cps <= 0) cps = 1;
                double periodMs = 1000.0 / cps;

                int minJ = Math.Max(0, buttonSettings.MinDelayMs);
                int maxJ = Math.Max(minJ, buttonSettings.MaxDelayMs);
                int jitter = (maxJ > minJ) ? _rng.Next(minJ, maxJ + 1) : minJ;

                double p = buttonSettings.ClickProbability;
                if (p < 0) p = 0;
                if (p > 100) p = 100;

                long now = _clock.ElapsedMilliseconds;

                if (nextDueMs < 0)
                    nextDueMs = now;

                long waitMs = nextDueMs - now;
                if (waitMs > 1)
                {
                    SleepPrecise(waitMs, token);
                    if (token.IsCancellationRequested) break;
                }

                now = _clock.ElapsedMilliseconds;
                if (!(left ? _physLDown : _physRDown))
                {
                    nextDueMs = -1;
                    continue;
                }

                if (_rng.NextDouble() * 100.0 < p)
                {
                    if (left) PerformLeftClick(); else PerformRightClick();
                }

                double nextStep = periodMs + jitter;
                if (nextStep < 1) nextStep = 1;
                nextDueMs += (long)nextStep;

                long lag = now - nextDueMs;
                if (lag > periodMs)
                    nextDueMs = now;
            }
        }

        private static void SleepShort(CancellationToken token, int ms)
        {
            if (ms <= 0) return;
            var end = Environment.TickCount64 + ms;
            while (Environment.TickCount64 < end && !token.IsCancellationRequested)
            {
                Thread.Sleep(1);
            }
        }

        private static void SleepPrecise(long ms, CancellationToken token)
        {
            if (ms <= 0) return;
            long target = Environment.TickCount64 + ms;
            long remain;
            while ((remain = target - Environment.TickCount64) > 2 && !token.IsCancellationRequested)
            {
                Thread.Sleep(1);
            }
            while (Environment.TickCount64 < target && !token.IsCancellationRequested)
            {
                Thread.SpinWait(75);
            }
        }

        private void PerformLeftClick()
        {
            mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, UIntPtr.Zero);
            mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, UIntPtr.Zero);
        }

        private void PerformRightClick()
        {
            mouse_event(MOUSEEVENTF_RIGHTDOWN, 0, 0, 0, UIntPtr.Zero);
            mouse_event(MOUSEEVENTF_RIGHTUP, 0, 0, 0, UIntPtr.Zero);
        }

        private void InstallHook()
        {
            if (_hook != IntPtr.Zero) return;
            _proc = HookProc;
            _hook = SetWindowsHookEx(WH_MOUSE_LL, _proc, GetModuleHandle(null), 0);
        }

        private void UninstallHook()
        {
            if (_hook == IntPtr.Zero) return;
            UnhookWindowsHookEx(_hook);
            _hook = IntPtr.Zero;
            _proc = null;
        }

        private IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                var data = Marshal.PtrToStructure<MSLLHOOKSTRUCT>(lParam);
                bool injected = (data.flags & (LLMHF_INJECTED | LLMHF_LOWER_IL_INJECTED)) != 0;
                if (!injected)
                {
                    int msg = wParam.ToInt32();
                    if (msg == WM_LBUTTONDOWN) _physLDown = true;
                    else if (msg == WM_LBUTTONUP) _physLDown = false;
                    else if (msg == WM_RBUTTONDOWN) _physRDown = true;
                    else if (msg == WM_RBUTTONUP) _physRDown = false;
                }
            }
            return CallNextHookEx(_hook, nCode, wParam, lParam);
        }
    }
}
