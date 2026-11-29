using System.Windows;
using System.Windows.Controls;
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
         ShowSlide();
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
