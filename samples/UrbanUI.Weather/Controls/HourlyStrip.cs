#nullable disable
using System.Windows;
using System.Windows.Controls;

namespace UrbanUI.Weather.Controls
{
   /// <summary>A horizontal scrollable strip of hourly weather items.</summary>
   public class HourlyStrip : ItemsControl
   {
      static HourlyStrip()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(HourlyStrip), new FrameworkPropertyMetadata(typeof(HourlyStrip)));
      }

      #region DP: ItemWidth
      public static readonly DependencyProperty ItemWidthProperty =
         DependencyProperty.Register(nameof(ItemWidth), typeof(double), typeof(HourlyStrip),
            new PropertyMetadata(56.0));

      /// <summary>Gets or sets the width of each hour item.</summary>
      public double ItemWidth
      {
         get => (double)GetValue(ItemWidthProperty);
         set => SetValue(ItemWidthProperty, value);
      }
      #endregion

      #region DP: ItemSpacing
      public static readonly DependencyProperty ItemSpacingProperty =
         DependencyProperty.Register(nameof(ItemSpacing), typeof(double), typeof(HourlyStrip),
            new PropertyMetadata(4.0));

      /// <summary>Gets or sets the gap between items.</summary>
      public double ItemSpacing
      {
         get => (double)GetValue(ItemSpacingProperty);
         set => SetValue(ItemSpacingProperty, value);
      }
      #endregion

      #region DP: SelectedIndex
      public static readonly DependencyProperty SelectedIndexProperty =
         DependencyProperty.Register(nameof(SelectedIndex), typeof(int), typeof(HourlyStrip),
            new PropertyMetadata(-1));

      /// <summary>Gets or sets the currently highlighted hour.</summary>
      public int SelectedIndex
      {
         get => (int)GetValue(SelectedIndexProperty);
         set => SetValue(SelectedIndexProperty, value);
      }
      #endregion
   }
}
