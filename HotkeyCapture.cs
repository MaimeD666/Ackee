using System;
using System.Windows;
using System.Windows.Input;

namespace EvaClikr
{
    public class HotkeyCapture : Window
    {
        public Key CapturedKey { get; private set; } = Key.None;
        public bool WasCaptured { get; private set; } = false;

        public HotkeyCapture()
        {
            Title = "Нажмите клавишу...";
            Width = 300;
            Height = 150;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            WindowStyle = WindowStyle.ToolWindow;
            Background = System.Windows.Media.Brushes.DarkRed;
            Topmost = true;

            var textBlock = new System.Windows.Controls.TextBlock
            {
                Text = "Нажмите клавишу для назначения\nили Escape для отмены",
                Foreground = System.Windows.Media.Brushes.White,
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                TextAlignment = TextAlignment.Center
            };

            Content = textBlock;
            
            KeyDown += HotkeyCapture_KeyDown;
            Loaded += (s, e) => Focus();
        }

        private void HotkeyCapture_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                WasCaptured = false;
                Close();
                return;
            }

            // Разрешенные клавиши
            if (IsValidKey(e.Key))
            {
                CapturedKey = e.Key;
                WasCaptured = true;
                Close();
            }
        }

        private bool IsValidKey(Key key)
        {
            // Функциональные клавиши
            if (key >= Key.F1 && key <= Key.F12)
                return true;

            // Буквы и цифры
            if ((key >= Key.A && key <= Key.Z) || (key >= Key.D0 && key <= Key.D9))
                return true;

            // Дополнительные клавиши
            return key == Key.Space || key == Key.Tab || key == Key.Insert || 
                   key == Key.Delete || key == Key.Home || key == Key.End ||
                   key == Key.PageUp || key == Key.PageDown;
        }

        public static Key? ShowDialog(Window owner)
        {
            var capture = new HotkeyCapture
            {
                Owner = owner
            };

            capture.ShowDialog();

            return capture.WasCaptured ? capture.CapturedKey : null;
        }
    }
}