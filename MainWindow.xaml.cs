using System;
using System.Windows;
using System.Windows.Input;
using EvaClikr.Models;

namespace EvaClikr
{
    public partial class MainWindow : Window
    {
        private Settings _settings = null!;
        private ClickerCore _clickerCore = null!;
        private GlobalHotkeys _globalHotkeys = null!;

        public MainWindow()
        {
            InitializeComponent();
            InitializeApplication();
        }

        private void InitializeApplication()
        {
            _settings = SettingsManager.LoadSettings();
            _clickerCore = new ClickerCore(_settings);
            _globalHotkeys = new GlobalHotkeys();
            
            _clickerCore.StatusChanged += OnStatusChanged;
            _globalHotkeys.ToggleRequested += OnToggleRequested;
            _globalHotkeys.LeftClickToggleRequested += OnLeftClickToggleRequested;
            _globalHotkeys.RightClickToggleRequested += OnRightClickToggleRequested;
            
            LoadSettingsToUI();
            
            Loaded += MainWindow_Loaded;
            Closing += MainWindow_Closing;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                var toggleKey = (Key)Enum.Parse(typeof(Key), _settings.ToggleHotkey);
                var leftKey = (Key)Enum.Parse(typeof(Key), _settings.LeftClickHotkey);
                var rightKey = (Key)Enum.Parse(typeof(Key), _settings.RightClickHotkey);
                
                _globalHotkeys.RegisterHotkeys(this, toggleKey, leftKey, rightKey);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка регистрации горячих клавиш: {ex.Message}", "Ошибка", 
                               MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            _clickerCore.Stop();
            _globalHotkeys.UnregisterHotkeys();
            SettingsManager.SaveSettings(_settings);
        }

        private void LoadSettingsToUI()
        {
            LeftClickEnabled.IsChecked = _settings.LeftClickEnabled;
            RightClickEnabled.IsChecked = _settings.RightClickEnabled;
            LeftClickCPS.Value = _settings.LeftClickCPS;
            RightClickCPS.Value = _settings.RightClickCPS;
            ClickProbability.Value = _settings.ClickProbability;
            MinDelay.Value = _settings.MinDelayMs;
            MaxDelay.Value = _settings.MaxDelayMs;
            
            // Загрузка горячих клавиш
            ToggleHotkeyButton.Content = _settings.ToggleHotkey;
            LeftHotkeyButton.Content = _settings.LeftClickHotkey;
            RightHotkeyButton.Content = _settings.RightClickHotkey;
            
            UpdateUIValues();
            UpdateHotkeysInfo();
        }

        private void UpdateUIValues()
        {
            LeftCPSValue.Text = $"{LeftClickCPS.Value:F1} CPS";
            RightCPSValue.Text = $"{RightClickCPS.Value:F1} CPS";
            ProbabilityValue.Text = $"{ClickProbability.Value:F0}%";
            DelayValue.Text = $"{MinDelay.Value:F0} - {MaxDelay.Value:F0} мс";
        }

        private void OnStatusChanged(bool isActive)
        {
            Dispatcher.Invoke(() =>
            {
                if (isActive)
                {
                    StatusText.Text = "СИСТЕМА АКТИВНА";
                    ToggleButton.Content = "ДЕАКТИВИРОВАТЬ";
                }
                else
                {
                    StatusText.Text = "СИСТЕМА ОТКЛЮЧЕНА";
                    ToggleButton.Content = "АКТИВИРОВАТЬ";
                }
            });
        }

        private void OnToggleRequested()
        {
            Dispatcher.Invoke(() =>
            {
                _clickerCore.Toggle();
            });
        }

        private void OnLeftClickToggleRequested()
        {
            Dispatcher.Invoke(() =>
            {
                _clickerCore.ToggleLeftClick();
                LeftClickEnabled.IsChecked = _settings.LeftClickEnabled;
            });
        }

        private void OnRightClickToggleRequested()
        {
            Dispatcher.Invoke(() =>
            {
                _clickerCore.ToggleRightClick();
                RightClickEnabled.IsChecked = _settings.RightClickEnabled;
            });
        }

        private void ToggleButton_Click(object sender, RoutedEventArgs e)
        {
            _clickerCore.Toggle();
        }

        private void LeftClickEnabled_Changed(object sender, RoutedEventArgs e)
        {
            if (_settings != null && _clickerCore != null)
            {
                _settings.LeftClickEnabled = LeftClickEnabled.IsChecked ?? false;
                _clickerCore.UpdateSettings(_settings);
            }
        }

        private void RightClickEnabled_Changed(object sender, RoutedEventArgs e)
        {
            if (_settings != null && _clickerCore != null)
            {
                _settings.RightClickEnabled = RightClickEnabled.IsChecked ?? false;
                _clickerCore.UpdateSettings(_settings);
            }
        }

        private void LeftClickCPS_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_settings != null)
            {
                _settings.LeftClickCPS = e.NewValue;
                _clickerCore?.UpdateSettings(_settings);
                if (LeftCPSValue != null)
                    LeftCPSValue.Text = $"{e.NewValue:F1} CPS";
            }
        }

        private void RightClickCPS_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_settings != null)
            {
                _settings.RightClickCPS = e.NewValue;
                _clickerCore?.UpdateSettings(_settings);
                if (RightCPSValue != null)
                    RightCPSValue.Text = $"{e.NewValue:F1} CPS";
            }
        }

        private void ClickProbability_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_settings != null)
            {
                _settings.ClickProbability = e.NewValue;
                _clickerCore?.UpdateSettings(_settings);
                if (ProbabilityValue != null)
                    ProbabilityValue.Text = $"{e.NewValue:F0}%";
            }
        }

        private void MinDelay_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_settings != null)
            {
                _settings.MinDelayMs = (int)e.NewValue;
                // Убеждаемся что минимум не больше максимума
                if (_settings.MinDelayMs > _settings.MaxDelayMs)
                {
                    _settings.MaxDelayMs = _settings.MinDelayMs;
                    if (MaxDelay != null)
                        MaxDelay.Value = _settings.MaxDelayMs;
                }
                _clickerCore?.UpdateSettings(_settings);
                UpdateDelayDisplay();
            }
        }

        private void MaxDelay_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_settings != null)
            {
                _settings.MaxDelayMs = (int)e.NewValue;
                // Убеждаемся что максимум не меньше минимума
                if (_settings.MaxDelayMs < _settings.MinDelayMs)
                {
                    _settings.MinDelayMs = _settings.MaxDelayMs;
                    if (MinDelay != null)
                        MinDelay.Value = _settings.MinDelayMs;
                }
                _clickerCore?.UpdateSettings(_settings);
                UpdateDelayDisplay();
            }
        }

        private void UpdateDelayDisplay()
        {
            if (DelayValue != null && MinDelay != null && MaxDelay != null)
                DelayValue.Text = $"{MinDelay.Value:F0} - {MaxDelay.Value:F0} мс";
        }

        private void UpdateHotkeysInfo()
        {
            if (HotkeysInfo != null)
            {
                HotkeysInfo.Text = $"{_settings.ToggleHotkey} - Общий | {_settings.LeftClickHotkey} - ЛКМ | {_settings.RightClickHotkey} - ПКМ";
            }
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void ToggleHotkeyButton_Click(object sender, RoutedEventArgs e)
        {
            var newKey = HotkeyCapture.ShowDialog(this);
            if (newKey.HasValue)
            {
                _settings.ToggleHotkey = newKey.Value.ToString();
                ToggleHotkeyButton.Content = _settings.ToggleHotkey;
                UpdateHotkeysInfo();
                ReregisterHotkeys();
            }
        }

        private void LeftHotkeyButton_Click(object sender, RoutedEventArgs e)
        {
            var newKey = HotkeyCapture.ShowDialog(this);
            if (newKey.HasValue)
            {
                _settings.LeftClickHotkey = newKey.Value.ToString();
                LeftHotkeyButton.Content = _settings.LeftClickHotkey;
                UpdateHotkeysInfo();
                ReregisterHotkeys();
            }
        }

        private void RightHotkeyButton_Click(object sender, RoutedEventArgs e)
        {
            var newKey = HotkeyCapture.ShowDialog(this);
            if (newKey.HasValue)
            {
                _settings.RightClickHotkey = newKey.Value.ToString();
                RightHotkeyButton.Content = _settings.RightClickHotkey;
                UpdateHotkeysInfo();
                ReregisterHotkeys();
            }
        }

        private void ReregisterHotkeys()
        {
            try
            {
                _globalHotkeys.UnregisterHotkeys();
                
                var toggleKey = (Key)Enum.Parse(typeof(Key), _settings.ToggleHotkey);
                var leftKey = (Key)Enum.Parse(typeof(Key), _settings.LeftClickHotkey);
                var rightKey = (Key)Enum.Parse(typeof(Key), _settings.RightClickHotkey);
                
                _globalHotkeys.RegisterHotkeys(this, toggleKey, leftKey, rightKey);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка перерегистрации горячих клавиш: {ex.Message}", "Ошибка", 
                               MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}