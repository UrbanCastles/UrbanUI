using UrbanUI.WPF.Controls;
namespace UrbanUI.Showcase.Pages
{
   /// <summary>
   /// A window combining the Immersive title bar style with the GlassWindow style and AcrylicBlur backdrop.
   /// Opened from the Window Styles page to demonstrate that content runs under a transparent title row over see-through glass.
   /// </summary>
   public partial class ImmersiveGlassSampleWindow : UrbanWindow
   {
      /// <summary>Creates the window.</summary>
      public ImmersiveGlassSampleWindow()
      {
         InitializeComponent();
      }
   }
}
