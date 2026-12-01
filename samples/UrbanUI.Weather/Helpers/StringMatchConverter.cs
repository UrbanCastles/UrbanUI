using System;
using System.Globalization;
using System.Windows.Data;

namespace UrbanUI.Weather.Helpers
{
    /// <summary>
    /// Converter for binding string values to RadioButton IsChecked.
    /// Returns true when the value equals the parameter.
    /// ConvertBack sets the value to the parameter when IsChecked becomes true.
    /// </summary>
    public class StringMatchConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var strValue = value as string;
            var strParam = parameter as string;
            return string.Equals(strValue, strParam, StringComparison.OrdinalIgnoreCase);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isChecked && isChecked)
                return parameter as string ?? string.Empty;
            return Binding.DoNothing;
        }
    }
}
