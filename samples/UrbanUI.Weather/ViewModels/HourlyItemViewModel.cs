using System.Windows.Media;

namespace UrbanUI.Weather.ViewModels
{
    public class HourlyItemViewModel
    {
        public string Hour { get; set; } = string.Empty;
        public string Temperature { get; set; } = string.Empty;
        public Geometry? IconPath { get; set; }
        public bool IsNow { get; set; }
    }
}
