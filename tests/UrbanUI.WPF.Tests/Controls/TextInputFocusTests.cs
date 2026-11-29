using System.Windows;
using System.Windows.Controls;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   [TestCategory("Visual")]
   public class TextInputFocusTests
   {
      [TestMethod]
      public void TextInputsDrawNoRectangularFocusVisual()
      {
         WpfTestHost.Run(() =>
         {
            var field = new TextField();
            var number = new NumberBox();
            var suggest = new AutoSuggestBox();
            var panel = new StackPanel();
            panel.Children.Add(field);
            panel.Children.Add(number);
            panel.Children.Add(suggest);
            using (TestWindow host = TestWindow.Show(panel, 320, 240))
            {
               Assert.IsNull(field.FocusVisualStyle, "TextField");
               Assert.IsNull(number.FocusVisualStyle, "NumberBox");
               Assert.IsNull(suggest.FocusVisualStyle, "AutoSuggestBox");
            }
         });
      }
      [TestMethod]
      public void HeaderSitsAboveTheFrameWithTokenSpacing()
      {
         WpfTestHost.Run(() =>
         {
            var field = new TextField { Header = "Name", Width = 280 };
            using (TestWindow host = TestWindow.Show(field, 320, 120))
            {
               var header = (FrameworkElement)field.Template.FindName("HeaderHost", field);
               var frame = (FrameworkElement)field.Template.FindName("Frame", field);
               double gap = frame.TransformToAncestor(field).Transform(new Point(0, 0)).Y - (header.TransformToAncestor(field).Transform(new Point(0, 0)).Y + header.ActualHeight);
               var token = (Thickness)field.FindResource("UrbanUI.Thickness.FieldHeader");
               Assert.AreEqual(token.Bottom, gap, 0.5);
               Assert.IsTrue(gap >= 8);
            }
         });
      }
   }
}
