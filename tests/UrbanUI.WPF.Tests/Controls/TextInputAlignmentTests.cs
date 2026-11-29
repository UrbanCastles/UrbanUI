using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   [TestCategory("Visual")]
   public class TextInputAlignmentTests
   {
      private const double Tolerance = 0.5;
      private static T Part<T>(Control control, string name) where T : class
      {
         return (T)control.Template.FindName(name, control);
      }
      private static void Measure(TextBox box, TextBlock placeholder, System.Windows.Media.Visual root, out double textX, out double textBaseline, out double placeholderX, out double placeholderBaseline)
      {
         Rect rect = box.GetRectFromCharacterIndex(0);
         Point text = box.TransformToAncestor(root).Transform(rect.TopLeft);
         textX = text.X;
         textBaseline = text.Y + box.FontFamily.Baseline * box.FontSize;
         Point origin = placeholder.TransformToAncestor(root).Transform(new Point(0, placeholder.BaselineOffset));
         placeholderX = origin.X + placeholder.Padding.Left;
         placeholderBaseline = origin.Y;
      }
      private static void AssertAligned(string name, TextBox box, TextBlock placeholder, System.Windows.Media.Visual root, Action<string> setText)
      {
         setText(string.Empty);
         box.UpdateLayout();
         Assert.AreEqual(Visibility.Visible, placeholder.Visibility, name + ": placeholder is shown while empty");
         Measure(box, placeholder, root, out double emptyX, out double emptyBaseline, out double phX, out double phBaseline);
         Assert.AreEqual(phX, emptyX, Tolerance, name + ": caret x (empty) against placeholder x");
         Assert.AreEqual(phBaseline, emptyBaseline, Tolerance, name + ": caret baseline (empty) against placeholder baseline");
         setText("Hello");
         box.UpdateLayout();
         Measure(box, placeholder, root, out double filledX, out double filledBaseline, out double _, out double _);
         Assert.AreEqual(phX, filledX, Tolerance, name + ": first character x against placeholder x");
         Assert.AreEqual(phBaseline, filledBaseline, Tolerance, name + ": first character baseline against placeholder baseline");
      }
      [TestMethod]
      public void TextFieldPlaceholderAndTextShareOneOrigin()
      {
         WpfTestHost.Run(() =>
         {
            var field = new TextField { Header = "Name", PlaceholderText = "Type a name", Width = 280 };
            using (TestWindow host = TestWindow.Show(field, 320, 120))
            {
               var placeholder = Part<TextBlock>(field, "Placeholder");
               AssertAligned("TextField", field, placeholder, field, text => field.Text = text);
            }
         });
      }
      [TestMethod]
      public void NumberBoxPlaceholderAndTextShareOneOrigin()
      {
         WpfTestHost.Run(() =>
         {
            var box = new NumberBox { Header = "Count", PlaceholderText = "Enter a number", Width = 280 };
            using (TestWindow host = TestWindow.Show(box, 320, 120))
            {
               var inner = Part<TextBox>(box, "PART_TextBox");
               var placeholder = Part<TextBlock>(box, "Placeholder");
               AssertAligned("NumberBox", inner, placeholder, box, text => inner.Text = text);
            }
         });
      }
      [TestMethod]
      public void AutoSuggestBoxPlaceholderAndTextShareOneOrigin()
      {
         WpfTestHost.Run(() =>
         {
            var box = new AutoSuggestBox { Header = "Search", PlaceholderText = "Search controls", Width = 280 };
            using (TestWindow host = TestWindow.Show(box, 320, 120))
            {
               var inner = Part<TextBox>(box, "PART_TextBox");
               var placeholder = Part<TextBlock>(box, "Placeholder");
               AssertAligned("AutoSuggestBox", inner, placeholder, box, text => inner.Text = text);
            }
         });
      }
   }
}