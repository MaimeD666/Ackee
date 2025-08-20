namespace EvaClikr.Models
{
    public class ButtonSettings
    {
        public double CPS { get; set; } = 10.0;
        public double ClickProbability { get; set; } = 95.0;
        public int MinDelayMs { get; set; } = 5;
        public int MaxDelayMs { get; set; } = 15;
        public bool Enabled { get; set; } = true;
        public string Hotkey { get; set; } = "";
        public bool IsActive { get; set; } = false;
    }
}