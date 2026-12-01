using System.Windows;
using System.Windows.Media;
using UrbanUI.WPF.Controls;
namespace UrbanUI.Showcase.Pages
{
   /// <summary>
   /// A window whose gradient and map art run under the title bar, with only the title and caption buttons drawn over them.
   /// Opened from the Window Styles page.
   /// </summary>
   public partial class ImmersiveSampleWindow : UrbanWindow
   {
      /// <summary>Creates the window.</summary>
      public ImmersiveSampleWindow()
      {
         InitializeComponent();
      }

      /// <summary>Paints the map as the window background brush instead of an image in the content.</summary>
      public void UseImageBrushBackground()
      {
         var brush = new ImageBrush((ImageSource)FindResource("MapImage")) { Stretch = Stretch.UniformToFill };
         Background = brush;
         MapArt.Visibility = Visibility.Collapsed;
      }
   }
}
