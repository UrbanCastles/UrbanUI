using System.Windows;
using System.Windows.Controls;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.Windowing
{
   [TestClass]
   [TestCategory("Hwnd")]
   public class UrbanWindowTitleBarContentTests
   {
      [TestMethod]
      [DataRow(WindowState.Normal)]
      [DataRow(WindowState.Maximized)]
      public void TitleBarInputIsNotClipped(WindowState state)
      {
         if (TestWindow.IsHeadless)
         {
            Assert.Inconclusive("The title bar layout needs a shown window; it is skipped with " + TestWindow.HeadlessVariable + "=1.");
         }
         WpfTestHost.Run(() =>
         {
            var search = new AutoSuggestBox { Width = 360, Height = 30, PlaceholderText = "Search" };
            var host = new Grid();
            host.Children.Add(search);
            var window = new UrbanWindow { TitleBarContent = host, Width = 900, Height = 500 };
            try
            {
               window.ApplyTemplate();
               TestWindow.ShowWindow(window);
               if (state == WindowState.Maximized)
               {
                  window.WindowState = state;
                  TestWindow.Pump();
               }
               window.UpdateLayout();
               var presenter = (FrameworkElement)window.Template.FindName("PART_TitleBarContent", window);
               var frame = (Border)search.Template.FindName("Frame", search);
               Rect bounds = new Rect(presenter.TransformToAncestor(window).Transform(new Point(0, 0)), presenter.RenderSize);
               Rect box = new Rect(frame.TransformToAncestor(window).Transform(new Point(0, 0)), frame.RenderSize);
               Assert.IsTrue(frame.ActualHeight <= search.ActualHeight + 0.01, "the input frame fits inside the control");
               Assert.IsTrue(box.Top >= bounds.Top - 0.01 && box.Bottom <= bounds.Bottom + 0.01, "the input frame is inside the title bar content area");
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
   }
}