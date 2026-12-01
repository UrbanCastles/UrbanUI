using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Win32;

namespace UrbanUI.WPF.Tests.Windowing
{
   /// <summary>Title bar text picking, color conversion and the resize border geometry. No window needed.</summary>
   [TestClass]
   public class TitleBarColorsTests
   {
      private static Color Hex(uint argb)
      {
         return Color.FromArgb((byte)(argb >> 24), (byte)(argb >> 16), (byte)(argb >> 8), (byte)argb);
      }

      private static LinearGradientBrush Gradient(uint from, uint to)
      {
         return new LinearGradientBrush(Hex(from), Hex(to), new Point(0, 0), new Point(1, 1));
      }

      [TestMethod]
      public void DarkBackgroundsGetLightText()
      {
         Assert.AreEqual(TitleBarColors.LightText, TitleBarColors.PickForeground(new SolidColorBrush(Hex(0xFF0E3B43))));
         Assert.AreEqual(TitleBarColors.LightText, TitleBarColors.PickForeground(Gradient(0xFF0E3B43, 0xFF05080A)));
      }

      [TestMethod]
      public void LightBackgroundsGetDarkText()
      {
         Assert.AreEqual(TitleBarColors.DarkText, TitleBarColors.PickForeground(new SolidColorBrush(Hex(0xFFF3F3F3))));
         Assert.AreEqual(TitleBarColors.DarkText, TitleBarColors.PickForeground(Gradient(0xFFCFEFF0, 0xFFF7FAFA)));
      }

      [TestMethod]
      public void MixedGradientPicksTheBetterWorstCase()
      {
         Assert.AreEqual(TitleBarColors.DarkText, TitleBarColors.PickForeground(Gradient(0xFFFFFFFF, 0xFF000000)));
      }

      [TestMethod]
      public void BrushesWithoutAColorGiveNoPick()
      {
         var hidden = new SolidColorBrush(Colors.Black) { Opacity = 0 };
         Assert.IsNull(TitleBarColors.PickForeground(null));
         Assert.IsNull(TitleBarColors.PickForeground(new ImageBrush(new WriteableBitmap(2, 2, 96, 96, PixelFormats.Bgra32, null))));
         Assert.IsNull(TitleBarColors.PickForeground(new DrawingBrush()));
         Assert.IsNull(TitleBarColors.PickForeground(Brushes.Transparent));
         Assert.IsNull(TitleBarColors.PickForeground(hidden));
      }

      [TestMethod]
      public void ColorRefIsRedGreenBlueFromLowByte()
      {
         Assert.AreEqual(0x00563412, TitleBarColors.ToColorRef(Hex(0xFF123456)));
      }

      [TestMethod]
      public void OverlayKeepsTheColorAndSetsTheAlpha()
      {
         Assert.AreEqual(Hex(0x33FFFFFF), TitleBarColors.Overlay(Colors.White, TitleBarColors.HoverAlpha));
         Assert.AreEqual(Hex(0x261B1B1B), TitleBarColors.Overlay(TitleBarColors.DarkText, TitleBarColors.PressedAlpha));
      }

      [TestMethod]
      public void TopLeftAndRightEdgesAreResizeBorder()
      {
         var size = new Size(800, 600);
         var border = new Thickness(8);
         Assert.IsTrue(WindowGeometry.IsInResizeBorder(new Point(400, 4), size, border, true));
         Assert.IsTrue(WindowGeometry.IsInResizeBorder(new Point(4, 20), size, border, true));
         Assert.IsTrue(WindowGeometry.IsInResizeBorder(new Point(796, 20), size, border, true));
         Assert.IsFalse(WindowGeometry.IsInResizeBorder(new Point(400, 20), size, border, true));
      }

      [TestMethod]
      public void NoResizeBorderWhenTheWindowCannotResize()
      {
         var size = new Size(800, 600);
         var border = new Thickness(8);
         Assert.IsFalse(WindowGeometry.IsInResizeBorder(new Point(400, 4), size, border, false));
         Assert.IsFalse(WindowGeometry.IsInResizeBorder(new Point(4, 20), size, border, false));
         Assert.IsFalse(WindowGeometry.IsInResizeBorder(new Point(796, 20), size, border, false));
      }
   }
}
