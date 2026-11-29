using System;
using System.Globalization;
using UrbanUI.WPF.Diagnostics;
namespace UrbanUI.WPF.Controls
{
   internal static class NumberBoxMath
   {
      /// <summary>Adds <paramref name="delta"/> to a value and keeps it inside the range, optionally wrapping.</summary>
      internal static double Step(double value, double delta, double min, double max, bool wrap)
      {
         double start = double.IsNaN(value) ? Clamp(0, min, max) : value;
         double result = start + delta;
         if (result > max)
         {
            return wrap && IsFinite(min) && IsFinite(max) ? min : max;
         }
         if (result < min)
         {
            return wrap && IsFinite(min) && IsFinite(max) ? max : min;
         }
         return result;
      }
      /// <summary>Parses user text. Empty text gives NaN and succeeds; non-finite or malformed text fails.</summary>
      internal static bool TryParse(string text, CultureInfo culture, out double value)
      {
         if (string.IsNullOrWhiteSpace(text))
         {
            value = double.NaN;
            return true;
         }
         if (double.TryParse(text.Trim(), NumberStyles.Float | NumberStyles.AllowThousands, culture ?? CultureInfo.CurrentCulture, out value) && IsFinite(value))
         {
            return true;
         }
         value = double.NaN;
         return false;
      }
      /// <summary>Formats a value for display. NaN gives an empty string.</summary>
      internal static string Format(double value, string format, CultureInfo culture)
      {
         if (double.IsNaN(value))
         {
            return string.Empty;
         }
         try
         {
            return value.ToString(string.IsNullOrEmpty(format) ? "G" : format, culture ?? CultureInfo.CurrentCulture);
         }
         catch (FormatException ex)
         {
            UrbanTrace.Warn("NumberBox.Format", "Invalid NumberFormat '" + format + "': " + ex.Message);
            return value.ToString("G", culture ?? CultureInfo.CurrentCulture);
         }
      }
      internal static double Clamp(double value, double min, double max)
      {
         if (double.IsNaN(value))
         {
            return value;
         }
         return value < min ? min : (value > max ? max : value);
      }
      private static bool IsFinite(double value)
      {
         return !double.IsNaN(value) && !double.IsInfinity(value);
      }
   }
}
