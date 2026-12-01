using System.Windows.Media;
using UrbanUI.WPF.Themes;

namespace UrbanUI.Weather.Helpers
{
    public static class WmoCodeMapper
    {
        public static string GetCondition(int code)
        {
            return code switch
            {
                0 => "Clear",
                1 or 2 or 3 => "Cloudy",
                45 or 48 => "Fog",
                51 or 53 or 55 or 56 or 57 or 61 or 63 or 65 or 66 or 67 or 80 or 81 or 82 => "Rain",
                71 or 73 or 75 or 77 or 85 or 86 => "Snow",
                95 or 96 or 99 => "Storm",
                _ => "Clear"
            };
        }

        public static Geometry GetIcon(int code, bool isDay)
        {
            return code switch
            {
                0 => isDay ? WeatherIcons.WeatherSun : WeatherIcons.WeatherMoon,
                1 or 2 => isDay ? WeatherIcons.WeatherCloudSun : WeatherIcons.WeatherCloudMoon,
                3 => WeatherIcons.WeatherCloud,
                45 or 48 => WeatherIcons.WeatherFog,
                51 or 53 or 55 or 56 or 57 or 61 or 63 or 65 or 66 or 67 or 80 or 81 or 82 => WeatherIcons.WeatherRain,
                71 or 73 or 75 or 77 or 85 or 86 => WeatherIcons.WeatherSnow,
                95 or 96 or 99 => WeatherIcons.WeatherStorm,
                _ => isDay ? WeatherIcons.WeatherSun : WeatherIcons.WeatherMoon
            };
        }

        public static string GetIconName(int code, bool isDay)
        {
            return code switch
            {
                0 => isDay ? "WeatherSun" : "WeatherMoon",
                1 or 2 => isDay ? "WeatherCloudSun" : "WeatherCloudMoon",
                3 => "WeatherCloud",
                45 or 48 => "WeatherFog",
                51 or 53 or 55 or 56 or 57 or 61 or 63 or 65 or 66 or 67 or 80 or 81 or 82 => "WeatherRain",
                71 or 73 or 75 or 77 or 85 or 86 => "WeatherSnow",
                95 or 96 or 99 => "WeatherStorm",
                _ => isDay ? "WeatherSun" : "WeatherMoon"
            };
        }
    }
}
