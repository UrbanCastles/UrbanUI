using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.Showcase;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tests.Theming;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Tests.Showcase
{
   [TestClass]
   public class PageLoadTests
   {
      [TestCleanup]
      public void Cleanup()
      {
         ThemeTestSupport.Reset();
      }
      [DataTestMethod]
      [DynamicData(nameof(Rows))]
      public void PageLoadsAndLaysOut(string id, UrbanThemeMode mode)
      {
         ShowcaseTestSupport.WithShowcaseResources(mode, () =>
         {
            UserControl page = ShowcaseTestSupport.CreatePage(id);
            WpfTestHost.Layout(page, 1280, 800);
            Assert.IsTrue(page.ActualWidth > 0 && page.ActualHeight > 0, id + " has no size.");
         });
      }
      [TestMethod]
      public void MainWindowConstructsWithoutShowing()
      {
         WpfTestHost.Run(() =>
         {
            var window = new MainWindow();
            try
            {
               Assert.IsFalse(window.IsVisible);
               Assert.IsNotNull(window.Content);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      private static IEnumerable<object[]> Rows => ShowcaseTestSupport.EntriesAndModes;
   }
}
