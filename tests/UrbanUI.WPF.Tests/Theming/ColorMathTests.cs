using System;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Tests.Theming
{
   [TestClass]
   public class ColorMathTests
   {
      [TestMethod]
      public void LuminanceOfBlackAndWhite()
      {
         Assert.AreEqual(0.0, ColorMath.RelativeLuminance(Colors.Black), 1e-9);
         Assert.AreEqual(1.0, ColorMath.RelativeLuminance(Colors.White), 1e-9);
      }

      [TestMethod]
      public void ContrastMatchesWcagReferenceValues()
      {
         Assert.AreEqual(21.0, ColorMath.ContrastRatio(Colors.Black, Colors.White), 1e-9);
         Assert.AreEqual(1.0, ColorMath.ContrastRatio(Colors.Red, Colors.Red), 1e-9);
         Assert.AreEqual(4.54, ColorMath.ContrastRatio(Color.FromRgb(0x76, 0x76, 0x76), Colors.White), 0.01);
         Assert.AreEqual(ColorMath.ContrastRatio(Colors.Black, Colors.White), ColorMath.ContrastRatio(Colors.White, Colors.Black), 1e-9);
      }

      [TestMethod]
      public void HslOfPrimaryRed()
      {
         ColorMath.ToHsl(Colors.Red, out double h, out double s, out double l);
         Assert.AreEqual(0.0, h, 1e-9);
         Assert.AreEqual(1.0, s, 1e-9);
         Assert.AreEqual(0.5, l, 1e-9);
      }

      [TestMethod]
      public void HslRoundTripKeepsEveryColorWithinOneStep()
      {
         var random = new Random(42);
         for (int i = 0; i < 500; i++)
         {
            Color color = Color.FromRgb((byte)random.Next(256), (byte)random.Next(256), (byte)random.Next(256));
            ColorMath.ToHsl(color, out double h, out double s, out double l);
            Color back = ColorMath.FromHsl(h, s, l);
            Assert.IsTrue(Math.Abs(color.R - back.R) <= 1 && Math.Abs(color.G - back.G) <= 1 && Math.Abs(color.B - back.B) <= 1, color + " -> " + back);
         }
      }

      [TestMethod]
      public void TryGetColorReadsSolidAndGradientBrushes()
      {
         Assert.IsTrue(BrushColor.TryGetColor(new SolidColorBrush(Colors.Teal), out Color solid));
         Assert.AreEqual(Colors.Teal, solid);
         var gradient = new LinearGradientBrush(Colors.Navy, Colors.White, 0);
         Assert.IsTrue(BrushColor.TryGetColor(gradient, out Color first));
         Assert.AreEqual(Colors.Navy, first);
         Assert.IsFalse(BrushColor.TryGetColor(new ImageBrush(), out _));
         Assert.IsFalse(BrushColor.TryGetColor(null, out _));
      }
   }
}
