using System;
using System.Windows.Media;

namespace UrbanUI.Weather.ViewModels
{
    public class DetailTileViewModel : ViewModelBase
    {
        private string _title = string.Empty;
        private string _value = string.Empty;
        private string _unit = string.Empty;
        private string _description = string.Empty;
        private Geometry? _iconPath;
        private double _gaugeValue;
        private double _gaugeMax = 100;
        private double _gaugeMin;
        private bool _showGauge;
        private TimeSpan _sunrise = new TimeSpan(6, 0, 0);
        private TimeSpan _sunset = new TimeSpan(18, 0, 0);
        private TimeSpan _currentTime = new TimeSpan(12, 0, 0);
        private bool _use24HourFormat = true;

        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        public string Value
        {
            get => _value;
            set => SetProperty(ref _value, value);
        }

        public string Unit
        {
            get => _unit;
            set => SetProperty(ref _unit, value);
        }

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public Geometry? IconPath
        {
            get => _iconPath;
            set => SetProperty(ref _iconPath, value);
        }

        public double GaugeValue
        {
            get => _gaugeValue;
            set => SetProperty(ref _gaugeValue, value);
        }

        public double GaugeMax
        {
            get => _gaugeMax;
            set => SetProperty(ref _gaugeMax, value);
        }

        public double GaugeMin
        {
            get => _gaugeMin;
            set => SetProperty(ref _gaugeMin, value);
        }

        public bool ShowGauge
        {
            get => _showGauge;
            set => SetProperty(ref _showGauge, value);
        }

        public TimeSpan Sunrise
        {
            get => _sunrise;
            set => SetProperty(ref _sunrise, value);
        }

        public TimeSpan Sunset
        {
            get => _sunset;
            set => SetProperty(ref _sunset, value);
        }

        public TimeSpan CurrentTime
        {
            get => _currentTime;
            set => SetProperty(ref _currentTime, value);
        }

        public bool Use24HourFormat
        {
            get => _use24HourFormat;
            set => SetProperty(ref _use24HourFormat, value);
        }
    }
}
