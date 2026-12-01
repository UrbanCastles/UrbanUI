using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using UrbanUI.WPF.Controls;
namespace UrbanUI.Showcase.Pages
{
   /// <summary>Cards, settings rows, avatars and containers.</summary>
   public partial class SurfacesPage : UserControl
   {
      private int _slide;
      /// <summary>Creates the page.</summary>
      public SurfacesPage()
      {
         InitializeComponent();
         ArrowBox.ItemsSource = Enum.GetValues(typeof(ExpanderArrowPosition));
         ArrowBox.SelectedItem = ExpanderArrowPosition.Right;
         DirectionBox.ItemsSource = Enum.GetValues(typeof(ExpandDirection));
         DirectionBox.SelectedItem = ExpandDirection.Down;
         ShowSlide();
      }
      private void OnAnimatedChanged(object sender, RoutedEventArgs e)
      {
         if (DemoExpander != null)
         {
            DemoExpander.IsAnimated = AnimatedSwitch.IsChecked == true;
         }
      }
      private void OnDurationChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
      {
         if (DemoExpander != null)
         {
            DemoExpander.AnimationDuration = new Duration(TimeSpan.FromMilliseconds(e.NewValue));
         }
      }
      private void OnArrowChanged(object sender, SelectionChangedEventArgs e)
      {
         if (DemoExpander != null && ArrowBox.SelectedItem is ExpanderArrowPosition position)
         {
            DemoExpander.ArrowPosition = position;
         }
      }
      private void OnDirectionChanged(object sender, SelectionChangedEventArgs e)
      {
         if (DemoExpander != null && DirectionBox.SelectedItem is ExpandDirection direction)
         {
            DemoExpander.ExpandDirection = direction;
         }
      }
      private void OnBlueColors(object sender, RoutedEventArgs e)
      {
         ApplyColors(Color.FromRgb(0, 122, 204));
      }
      private void OnGreenColors(object sender, RoutedEventArgs e)
      {
         ApplyColors(Color.FromRgb(16, 124, 16));
      }
      private void ApplyColors(Color color)
      {
         DemoExpander.HeaderBackground = Tinted(color, 0x33);
         DemoExpander.HeaderHoverBackground = Tinted(color, 0x55);
         DemoExpander.HeaderPressedBackground = Tinted(color, 0x77);
         DemoExpander.ArrowBrush = new SolidColorBrush(color);
         DemoExpander.ContentBackground = Tinted(color, 0x11);
      }
      private static Brush Tinted(Color color, byte alpha)
      {
         return new SolidColorBrush(Color.FromArgb(alpha, color.R, color.G, color.B));
      }
      private void OnResetColors(object sender, RoutedEventArgs e)
      {
         DemoExpander.ClearValue(UrbanUI.WPF.Controls.Expander.HeaderBackgroundProperty);
         DemoExpander.ClearValue(UrbanUI.WPF.Controls.Expander.HeaderHoverBackgroundProperty);
         DemoExpander.ClearValue(UrbanUI.WPF.Controls.Expander.HeaderPressedBackgroundProperty);
         DemoExpander.ClearValue(UrbanUI.WPF.Controls.Expander.ArrowBrushProperty);
         DemoExpander.ClearValue(UrbanUI.WPF.Controls.Expander.ContentBackgroundProperty);
      }
      private void OnNextSlide(object sender, RoutedEventArgs e)
      {
         _slide++;
         ShowSlide();
      }
      private void ShowSlide()
      {
         Slider.Content = new TextBlock { Text = "Page " + (_slide % 3 + 1), Margin = new Thickness(16), FontSize = 20 };
      }
   }
}
