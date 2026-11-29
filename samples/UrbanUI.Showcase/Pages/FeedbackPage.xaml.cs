using System.Windows;
using System.Windows.Controls;
using UrbanUI.WPF.Controls;
namespace UrbanUI.Showcase.Pages
{
   /// <summary>Info bars, progress, badges, skeletons and snackbars.</summary>
   public partial class FeedbackPage : UserControl
   {
      /// <summary>Creates the page.</summary>
      public FeedbackPage()
      {
         InitializeComponent();
      }
      private void OnSnackInfo(object sender, RoutedEventArgs e)
      {
         SnackHost.Show("Heads up", "Snackbars queue when more than one is open.", InfoBarSeverity.Informational);
      }
      private void OnSnackSuccess(object sender, RoutedEventArgs e)
      {
         SnackHost.Show("Saved", "All changes were stored.", InfoBarSeverity.Success);
      }
      private void OnSnackError(object sender, RoutedEventArgs e)
      {
         SnackHost.Show("Sync failed", "Check your connection and try again.", InfoBarSeverity.Error);
      }
   }
}
