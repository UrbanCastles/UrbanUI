using System;

namespace UrbanUI.Weather.Helpers
{
    public static class UnitConverter
    {
        public static double CelsiusToFahrenheit(double celsius) => celsius * 9 / 5 + 32;
        public static double FahrenheitToCelsius(double fahrenheit) => (fahrenheit - 32) * 5 / 9;

        public static double KmhToMph(double kmh) => kmh * 0.621371;
        public static double KmhToMs(double kmh) => kmh / 3.6;

        public static string FormatTemperature(double temp, string unit)
        {
            if (unit == "Fahrenheit")
                temp = CelsiusToFahrenheit(temp);
            return $"{Math.Round(temp)}°";
        }

        public static string FormatSpeed(double speed, string unit)
        {
            var value = unit switch
            {
                "mph" => KmhToMph(speed),
                "ms" => KmhToMs(speed),
                _ => speed
            };
            return $"{Math.Round(value)} {unit}";
        }

        public static string FormatTime(TimeSpan time, string format)
        {
            if (format == "12h")
            {
                var hour = time.Hours % 12;
                if (hour == 0) hour = 12;
                var period = time.Hours >= 12 ? "PM" : "AM";
                return $"{hour}:{time.Minutes:D2} {period}";
            }
            return $"{time.Hours:D2}:{time.Minutes:D2}";
        }
    }
}
