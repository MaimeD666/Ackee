using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Threading;
using EvaClikr.Models;

namespace EvaClikr
{
    public class ClickerCore
    {
        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll")]
        private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, UIntPtr dwExtraInfo);

        private const uint MOUSEEVENTF_LEFTDOWN = 0x02;
        private const uint MOUSEEVENTF_LEFTUP = 0x04;
        private const uint MOUSEEVENTF_RIGHTDOWN = 0x08;
        private const uint MOUSEEVENTF_RIGHTUP = 0x10;
        
        private const int VK_LBUTTON = 0x01;
        private const int VK_RBUTTON = 0x02;

        private Settings _settings;
        private Random _random;
        private DispatcherTimer _checkTimer;
        private bool _isActive;
        
        private bool _leftButtonWasPressed;
        private bool _rightButtonWasPressed;
        private DateTime _lastLeftClick = DateTime.MinValue;
        private DateTime _lastRightClick = DateTime.MinValue;

        public event Action<bool>? StatusChanged;

        public ClickerCore(Settings settings)
        {
            _settings = settings;
            _random = new Random();
            
            // Основной таймер проверки состояния кнопок
            _checkTimer = new DispatcherTimer();
            _checkTimer.Interval = TimeSpan.FromMilliseconds(1); // Проверяем каждую миллисекунду
            _checkTimer.Tick += CheckTimer_Tick;
        }

        public void UpdateSettings(Settings settings)
        {
            _settings = settings;
        }

        public void Start()
        {
            if (_isActive) return;
            
            _isActive = true;
            _checkTimer.Start();
            
            StatusChanged?.Invoke(true);
        }

        public void Stop()
        {
            if (!_isActive) return;
            
            _isActive = false;
            _checkTimer.Stop();
            
            _leftButtonWasPressed = false;
            _rightButtonWasPressed = false;
            
            StatusChanged?.Invoke(false);
        }

        public void Toggle()
        {
            if (_isActive)
                Stop();
            else
                Start();
        }

        public void ToggleLeftClick()
        {
            _settings.LeftClickEnabled = !_settings.LeftClickEnabled;
        }

        public void ToggleRightClick()
        {
            _settings.RightClickEnabled = !_settings.RightClickEnabled;
        }

        private void CheckTimer_Tick(object? sender, EventArgs e)
        {
            if (!_isActive) return;

            // Проверяем состояние кнопок мыши
            bool leftPressed = (GetAsyncKeyState(VK_LBUTTON) & 0x8000) != 0;
            bool rightPressed = (GetAsyncKeyState(VK_RBUTTON) & 0x8000) != 0;

            // Обработка левой кнопки мыши
            if (_settings.LeftClickEnabled && _isActive)
            {
                if (leftPressed && !_leftButtonWasPressed)
                {
                    // Кнопка только что была нажата - сбрасываем таймер
                    _lastLeftClick = DateTime.Now;
                }
                else if (leftPressed && _leftButtonWasPressed)
                {
                    // Кнопка продолжает быть нажатой - проверяем интервал
                    var now = DateTime.Now;
                    var intervalMs = CalculateLeftIntervalMs();
                    
                    if (now.Subtract(_lastLeftClick).TotalMilliseconds >= intervalMs)
                    {
                        if (ShouldClick())
                        {
                            PerformLeftClick();
                            _lastLeftClick = now;
                        }
                        else
                        {
                            // Даже если не кликаем, обновляем время для следующей попытки
                            _lastLeftClick = now;
                        }
                    }
                }
            }

            // Обработка правой кнопки мыши
            if (_settings.RightClickEnabled && _isActive)
            {
                if (rightPressed && !_rightButtonWasPressed)
                {
                    // Кнопка только что была нажата - сбрасываем таймер
                    _lastRightClick = DateTime.Now;
                }
                else if (rightPressed && _rightButtonWasPressed)
                {
                    // Кнопка продолжает быть нажатой - проверяем интервал
                    var now = DateTime.Now;
                    var intervalMs = CalculateRightIntervalMs();
                    
                    if (now.Subtract(_lastRightClick).TotalMilliseconds >= intervalMs)
                    {
                        if (ShouldClick())
                        {
                            PerformRightClick();
                            _lastRightClick = now;
                        }
                        else
                        {
                            // Даже если не кликаем, обновляем время для следующей попытки
                            _lastRightClick = now;
                        }
                    }
                }
            }

            _leftButtonWasPressed = leftPressed;
            _rightButtonWasPressed = rightPressed;
        }

        private double CalculateLeftIntervalMs()
        {
            double baseInterval = 1000.0 / _settings.LeftClickCPS;
            int randomDelay = 0;
            if (_settings.MaxDelayMs > _settings.MinDelayMs)
                randomDelay = _random.Next(_settings.MinDelayMs, _settings.MaxDelayMs + 1);
            else
                randomDelay = _settings.MinDelayMs;
            return Math.Max(1, baseInterval + randomDelay); // Минимум 1мс
        }
        
        private double CalculateRightIntervalMs()
        {
            double baseInterval = 1000.0 / _settings.RightClickCPS;
            int randomDelay = 0;
            if (_settings.MaxDelayMs > _settings.MinDelayMs)
                randomDelay = _random.Next(_settings.MinDelayMs, _settings.MaxDelayMs + 1);
            else
                randomDelay = _settings.MinDelayMs;
            return Math.Max(1, baseInterval + randomDelay); // Минимум 1мс
        }

        private bool ShouldClick()
        {
            return _random.NextDouble() * 100 < _settings.ClickProbability;
        }

        private void PerformLeftClick()
        {
            // Простой способ - только UP событие, так как кнопка уже нажата пользователем
            mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, UIntPtr.Zero);
            mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, UIntPtr.Zero);
        }

        private void PerformRightClick()
        {
            // Простой способ - только UP событие, так как кнопка уже нажата пользователем
            mouse_event(MOUSEEVENTF_RIGHTUP, 0, 0, 0, UIntPtr.Zero);
            mouse_event(MOUSEEVENTF_RIGHTDOWN, 0, 0, 0, UIntPtr.Zero);
        }
    }
}