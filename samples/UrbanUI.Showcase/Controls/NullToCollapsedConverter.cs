using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
namespace UrbanUI.Showcase.Controls
{
   /// <summary>Maps null to <see cref="Visibility.Collapsed"/> and any other value to <see cref="Visibility.Visible"/>.</summary>
   public sealed class NullToCollapsedConverter : IValueConverter
   {
      /// <summary>The shared instance.</summary>
      public static readonly NullToCollapsedConverter Instance = new NullToCollapsedConverter();
      /// <inheritdoc />
      public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
      {
         return value == null ? Visibility.Collapsed : Visibility.Visible;
      }
      /// <inheritdoc />
      public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
      {
         throw new NotSupportedException();
      }
   }
}
