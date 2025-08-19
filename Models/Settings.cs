namespace EvaClikr.Models
{
    public class Settings
    {
        public double LeftClickCPS { get; set; } = 10.0;
        public double RightClickCPS { get; set; } = 10.0;
        public double ClickProbability { get; set; } = 95.0;
        public int MinDelayMs { get; set; } = 5;
        public int MaxDelayMs { get; set; } = 15;
        public bool LeftClickEnabled { get; set; } = true;
        public bool RightClickEnabled { get; set; } = true;
        public string ToggleHotkey { get; set; } = "F1";
        public string LeftClickHotkey { get; set; } = "F2";
        public string RightClickHotkey { get; set; } = "F3";
        public bool IsActive { get; set; } = false;
        public bool LeftClickActive { get; set; } = false;
        public bool RightClickActive { get; set; } = false;
    }
}