using System.Linq;
using System.Windows;
using System.Windows.Markup;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;

namespace UrbanUI.WPF.Tests.Smoke
{
   [TestClass]
   public class SmokeTests
   {
      [TestMethod]
      public void ControlsDictionaryMergesIntoApplication()
      {
         WpfTestHost.Run(() =>
         {
            Assert.IsTrue(Application.Current.Resources.MergedDictionaries.OfType<ControlsDictionary>().Any());
            Assert.IsNotNull(Application.Current.TryFindResource("UrbanUI.Brush.Surface.Window"));
            Assert.IsNotNull(Application.Current.TryFindResource("UrbanUI.Style.FocusVisual"));
         });
      }

      [TestMethod]
      public void LegacyButtonAppliesItsTemplate()
      {
         WpfTestHost.Run(() =>
         {
            var button = new UrbanUI.WPF.Controls.Button { Content = "Go" };
            WpfTestHost.Layout(button, 200, 60);
            Assert.IsNotNull(button.Template);
            Assert.IsNotNull(button.Template.FindName("PART_mainBorder", button));
         });
      }

      [TestMethod]
      public void UrbanNamespaceParsesInXaml()
      {
         WpfTestHost.Run(() =>
         {
            const string xaml = "<Grid xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:urban=\"https://github.com/UrbanCastles/UrbanUI\"><urban:Card/></Grid>";
            var grid = (System.Windows.Controls.Grid)XamlReader.Parse(xaml);
            Assert.IsInstanceOfType(grid.Children[0], typeof(Card));
         });
      }

      [TestMethod]
      public void ClrNamespaceDictionaryStillParses()
      {
         WpfTestHost.Run(() =>
         {
            const string xaml = "<ResourceDictionary xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:urbanui=\"clr-namespace:UrbanUI.WPF.Controls;assembly=UrbanUI.WPF\"><ResourceDictionary.MergedDictionaries><urbanui:ControlsDictionary/></ResourceDictionary.MergedDictionaries></ResourceDictionary>";
            var dictionary = (ResourceDictionary)XamlReader.Parse(xaml);
            Assert.IsInstanceOfType(dictionary.MergedDictionaries[0], typeof(ControlsDictionary));
         });
      }
   }
}
