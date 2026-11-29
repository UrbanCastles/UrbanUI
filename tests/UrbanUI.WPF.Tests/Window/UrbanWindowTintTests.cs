using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;

namespace UrbanUI.WPF.Tests.Windowing
{
   [TestClass]
   public class UrbanWindowTintTests
   {
      [TestMethod]
      public void ActualBackdropTintFollowsBackgroundBeforeTheHandleExists()
      {
         WpfTestHost.Run(() =>
         {
            var first = new SolidColorBrush(Colors.DarkRed);
            var second = new SolidColorBrush(Colors.DarkGreen);
            var window = new UrbanWindow { Background = first };
            try
            {
               Assert.AreSame(first, window.ActualBackdropTint);
               window.Background = second;
               Assert.AreSame(second, window.ActualBackdropTint);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }

      [TestMethod]
      public void BackdropTintIsIgnoredWhileNoBackdropIsActive()
      {
         WpfTestHost.Run(() =>
         {
            var background = new SolidColorBrush(Colors.DarkRed);
            var tint = new SolidColorBrush(Colors.MidnightBlue);
            var window = new UrbanWindow { Background = background, BackdropTint = tint };
            try
            {
               window.ApplyTemplate();
               Assert.IsFalse(window.IsBackdropActive);
               Assert.AreSame(tint, window.BackdropTint);
               Assert.AreSame(background, window.ActualBackdropTint);
               var part = (Border)window.Template.FindName("PART_BackdropTint", window);
               Assert.AreSame(background, part.Background);
               window.BackdropTint = null;
               Assert.AreSame(background, window.ActualBackdropTint);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
   }
}
