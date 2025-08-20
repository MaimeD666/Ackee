namespace EvaClikr.Models
{
    public class Settings
    {
        public ButtonSettings LeftClick { get; set; } = new ButtonSettings 
        { 
            CPS = 10.0, 
            ClickProbability = 95.0, 
            MinDelayMs = 5, 
            MaxDelayMs = 15, 
            Enabled = true, 
            Hotkey = "F2" 
        };
        
        public ButtonSettings RightClick { get; set; } = new ButtonSettings 
        { 
            CPS = 10.0, 
            ClickProbability = 95.0, 
            MinDelayMs = 5, 
            MaxDelayMs = 15, 
            Enabled = true, 
            Hotkey = "F3" 
        };
        
        public string ToggleHotkey { get; set; } = "F1";
        public bool IsActive { get; set; } = false;
        
        // Для обратной совместимости (временно)
        public double LeftClickCPS 
        { 
            get => LeftClick.CPS; 
            set => LeftClick.CPS = value; 
        }
        
        public double RightClickCPS 
        { 
            get => RightClick.CPS; 
            set => RightClick.CPS = value; 
        }
        
        public double ClickProbability 
        { 
            get => LeftClick.ClickProbability; 
            set { LeftClick.ClickProbability = value; RightClick.ClickProbability = value; } 
        }
        
        public int MinDelayMs 
        { 
            get => LeftClick.MinDelayMs; 
            set { LeftClick.MinDelayMs = value; RightClick.MinDelayMs = value; } 
        }
        
        public int MaxDelayMs 
        { 
            get => LeftClick.MaxDelayMs; 
            set { LeftClick.MaxDelayMs = value; RightClick.MaxDelayMs = value; } 
        }
        
        public bool LeftClickEnabled 
        { 
            get => LeftClick.Enabled; 
            set => LeftClick.Enabled = value; 
        }
        
        public bool RightClickEnabled 
        { 
            get => RightClick.Enabled; 
            set => RightClick.Enabled = value; 
        }
        
        public string LeftClickHotkey 
        { 
            get => LeftClick.Hotkey; 
            set => LeftClick.Hotkey = value; 
        }
        
        public string RightClickHotkey 
        { 
            get => RightClick.Hotkey; 
            set => RightClick.Hotkey = value; 
        }
        
        public bool LeftClickActive 
        { 
            get => LeftClick.IsActive; 
            set => LeftClick.IsActive = value; 
        }
        
        public bool RightClickActive 
        { 
            get => RightClick.IsActive; 
            set => RightClick.IsActive = value; 
        }
    }
}