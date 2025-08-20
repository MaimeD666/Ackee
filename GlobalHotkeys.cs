using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Input;

namespace EvaClikr
{
    public class GlobalHotkeys
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;

        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

        private LowLevelKeyboardProc _proc = HookCallback;
        private static IntPtr _hookID = IntPtr.Zero;
        
        private int _toggleKey = 0x70; // F1
        private int _leftKey = 0x71;   // F2
        private int _rightKey = 0x72;  // F3

        public event Action? ToggleRequested;
        public event Action? LeftClickToggleRequested;
        public event Action? RightClickToggleRequested;

        public void RegisterHotkeys(System.Windows.Window window, Key toggleKey, Key leftKey, Key rightKey)
        {
            try
            {
                // Конвертируем WPF Key в виртуальные коды клавиш
                _toggleKey = ConvertToVirtualKey(toggleKey);
                _leftKey = ConvertToVirtualKey(leftKey);
                _rightKey = ConvertToVirtualKey(rightKey);

                System.Diagnostics.Debug.WriteLine($"Registering hotkeys: Toggle={_toggleKey:X}, Left={_leftKey:X}, Right={_rightKey:X}");

                _hookID = SetHook(_proc);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error registering hotkeys: {ex.Message}");
            }
        }

        public void UnregisterHotkeys()
        {
            try
            {
                if (_hookID != IntPtr.Zero)
                    UnhookWindowsHookEx(_hookID);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error unregistering hotkeys: {ex.Message}");
            }
        }

        private static IntPtr SetHook(LowLevelKeyboardProc proc)
        {
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule!)
            {
                return SetWindowsHookEx(WH_KEYBOARD_LL, proc,
                    GetModuleHandle(curModule.ModuleName ?? ""), 0);
            }
        }

        private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && wParam == (IntPtr)WM_KEYDOWN)
            {
                int vkCode = Marshal.ReadInt32(lParam);

                var instance = GetInstance();
                if (instance != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Key pressed: {vkCode:X}, Toggle: {instance._toggleKey:X}, Left: {instance._leftKey:X}, Right: {instance._rightKey:X}");
                    
                    if (vkCode == instance._toggleKey)
                    {
                        System.Diagnostics.Debug.WriteLine("Toggle key detected!");
                        instance.ToggleRequested?.Invoke();
                        // Блокируем передачу этой клавиши в систему
                        return (IntPtr)1;
                    }
                    else if (vkCode == instance._leftKey)
                    {
                        System.Diagnostics.Debug.WriteLine("Left key detected!");
                        instance.LeftClickToggleRequested?.Invoke();
                        // Блокируем передачу этой клавиши в систему
                        return (IntPtr)1;
                    }
                    else if (vkCode == instance._rightKey)
                    {
                        System.Diagnostics.Debug.WriteLine("Right key detected!");
                        instance.RightClickToggleRequested?.Invoke();
                        // Блокируем передачу этой клавиши в систему
                        return (IntPtr)1;
                    }
                }
            }

            // Для всех остальных клавиш передаем в систему
            return CallNextHookEx(_hookID, nCode, wParam, lParam);
        }

        private static GlobalHotkeys? _instance;
        
        public GlobalHotkeys()
        {
            _instance = this;
        }

        private static GlobalHotkeys? GetInstance()
        {
            return _instance;
        }

        private int ConvertToVirtualKey(Key wpfKey)
        {
            return wpfKey switch
            {
                Key.F1 => 0x70,
                Key.F2 => 0x71,
                Key.F3 => 0x72,
                Key.F4 => 0x73,
                Key.F5 => 0x74,
                Key.F6 => 0x75,
                Key.F7 => 0x76,
                Key.F8 => 0x77,
                Key.F9 => 0x78,
                Key.F10 => 0x79,
                Key.F11 => 0x7A,
                Key.F12 => 0x7B,
                Key.A => 0x41,
                Key.B => 0x42,
                Key.C => 0x43,
                Key.D => 0x44,
                Key.E => 0x45,
                Key.F => 0x46,
                Key.G => 0x47,
                Key.H => 0x48,
                Key.I => 0x49,
                Key.J => 0x4A,
                Key.K => 0x4B,
                Key.L => 0x4C,
                Key.M => 0x4D,
                Key.N => 0x4E,
                Key.O => 0x4F,
                Key.P => 0x50,
                Key.Q => 0x51,
                Key.R => 0x52,
                Key.S => 0x53,
                Key.T => 0x54,
                Key.U => 0x55,
                Key.V => 0x56,
                Key.W => 0x57,
                Key.X => 0x58,
                Key.Y => 0x59,
                Key.Z => 0x5A,
                Key.D0 => 0x30,
                Key.D1 => 0x31,
                Key.D2 => 0x32,
                Key.D3 => 0x33,
                Key.D4 => 0x34,
                Key.D5 => 0x35,
                Key.D6 => 0x36,
                Key.D7 => 0x37,
                Key.D8 => 0x38,
                Key.D9 => 0x39,
                Key.Space => 0x20,
                Key.Tab => 0x09,
                Key.Insert => 0x2D,
                Key.Delete => 0x2E,
                Key.Home => 0x24,
                Key.End => 0x23,
                Key.PageUp => 0x21,
                Key.PageDown => 0x22,
                _ => 0x70 // Default F1
            };
        }
    }
}