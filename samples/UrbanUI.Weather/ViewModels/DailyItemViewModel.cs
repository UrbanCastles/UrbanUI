using System.Windows.Media;

namespace UrbanUI.Weather.ViewModels
{
    public class DailyItemViewModel
    {
        public string Day { get; set; } = string.Empty;
        public double High { get; set; }
        public double Low { get; set; }
        public string HighText { get; set; } = string.Empty;
        public string LowText { get; set; } = string.Empty;
        public Geometry? IconPath { get; set; }
        public string Condition { get; set; } = string.Empty;
    }
}
