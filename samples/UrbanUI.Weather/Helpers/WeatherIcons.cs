using System.Windows.Media;

namespace UrbanUI.Weather.Helpers
{
   /// <summary>Weather glyphs for the sample, drawn on a 16 x 16 grid like the UrbanIcons set.</summary>
   public static class WeatherIcons
   {
         public static Geometry WeatherSun { get; } = Create("M8,4.5 A3.5,3.5 0 1 1 8,11.5 A3.5,3.5 0 1 1 8,4.5 Z M8,1 L8,2.5 M8,13.5 L8,15 M15,8 L13.5,8 M2.5,8 L1,8 M12.5,3.5 L11.4,4.6 M4.6,11.4 L3.5,12.5 M12.5,12.5 L11.4,11.4 M4.6,4.6 L3.5,3.5");
         public static Geometry WeatherMoon { get; } = Create("M11,10 A5,5 0 1 1 6,3 A4,4 0 0 0 11,10 Z");
         public static Geometry WeatherCloud { get; } = Create("M11.5,6 A2.5,2.5 0 0 1 11.5,11 L4.5,11 A2.5,2.5 0 0 1 4.5,6 A3,3 0 0 1 10.5,6 Z");
         public static Geometry WeatherCloudSun { get; } = Create("M5.5,2.5 A2.5,2.5 0 1 1 5.5,7.5 A2.5,2.5 0 1 1 5.5,2.5 Z M5.5,0.5 L5.5,1.5 M9.5,5.5 L8.5,5.5 M7.8,2.2 L7.1,2.9 M7.8,8.8 L7.1,8.1 M10,8 A2,2 0 0 1 10,12 L4.5,12 A2.5,2.5 0 0 1 4.5,7 A2.5,2.5 0 0 1 9,8 Z");
         public static Geometry WeatherCloudMoon { get; } = Create("M6.5,6.5 A3,3 0 1 1 3,2 A2.5,2.5 0 0 0 6.5,6.5 Z M10,8 A2,2 0 0 1 10,12 L4.5,12 A2.5,2.5 0 0 1 4.5,7 A2.5,2.5 0 0 1 9,8 Z");
         public static Geometry WeatherRain { get; } = Create("M11,5 A2,2 0 0 1 11,9 L5,9 A2,2 0 0 1 5,5 A2.5,2.5 0 0 1 10,5 Z M5,11 L5,13.5 M8,10.5 L8,14.5 M11,11 L11,13.5");
         public static Geometry WeatherSnow { get; } = Create("M11,5 A2,2 0 0 1 11,9 L5,9 A2,2 0 0 1 5,5 A2.5,2.5 0 0 1 10,5 Z M5,11 L5,13 M5,11.5 L4.5,12.5 M5,11.5 L5.5,12.5 M8,11 L8,13 M8,11.5 L7.5,12.5 M8,11.5 L8.5,12.5 M11,11 L11,13 M11,11.5 L10.5,12.5 M11,11.5 L11.5,12.5");
         public static Geometry WeatherStorm { get; } = Create("M11,5 A2,2 0 0 1 11,9 L5,9 A2,2 0 0 1 5,5 A2.5,2.5 0 0 1 10,5 Z M9,9 L7,11.5 L8.5,11.5 L6.5,15");
         public static Geometry WeatherFog { get; } = Create("M2,5 L14,5 M3,8 L13,8 M2,11 L14,11");
         public static Geometry WeatherWind { get; } = Create("M1,4 L10,4 A2,2 0 0 0 10,0 M1,8 L12,8 M1,12 L9,12 A2,2 0 0 1 9,16");
         public static Geometry Thermometer { get; } = Create("M6.5,2 L6.5,9 A2,2 0 1 0 9.5,9 L9.5,2 Z M6.5,8 L9.5,8");
         public static Geometry Humidity { get; } = Create("M8,2 C8,2 4.5,6 4.5,9 A3.5,3.5 0 0 0 11.5,9 C11.5,6 8,2 8,2 Z");
         public static Geometry Barometer { get; } = Create("M8,2 A6,6 0 0 1 14,8 L8,8 Z M8,8 L11,5");
         public static Geometry UvIndex { get; } = Create("M8,4 A2.5,2.5 0 1 1 8,9 A2.5,2.5 0 1 1 8,4 Z M8,1 L8,2 M8,11 L8,12 M15,6.5 L13.5,6.5 M2.5,6.5 L1,6.5 M12.5,2.5 L11.5,3.5 M4.5,10.5 L3.5,11.5 M12.5,10.5 L11.5,9.5 M4.5,3.5 L3.5,2.5 M5,13.5 L6.5,13.5 L6.5,15 L5,15 Z M9.5,13.5 L11,13.5 L11,15 L9.5,15 Z");
         public static Geometry Visibility { get; } = Create("M1,8 Q8,2 15,8 Q8,14 1,8 Z M8,6 A2,2 0 1 1 8,10 A2,2 0 1 1 8,6 Z");
         public static Geometry AirQuality { get; } = Create("M8,1.5 C8,1.5 2.5,4 2.5,8 A5.5,5.5 0 0 0 13.5,8 C13.5,4 8,1.5 8,1.5 Z M5.5,7.5 L10.5,7.5 M6,9.5 L10,9.5 M6.5,11.5 L9.5,11.5");

      private static Geometry Create(string data)
      {
         Geometry geometry = Geometry.Parse(data);
         geometry.Freeze();
         return geometry;
      }
   }
}
