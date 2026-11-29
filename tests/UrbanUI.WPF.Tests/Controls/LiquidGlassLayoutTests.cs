using System.Windows;
using System.Windows.Media.Media3D;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   public class LiquidGlassLayoutTests
   {
      [DataTestMethod]
      [DataRow(0.0, 2.0)]
      [DataRow(0.4, 3.0)]
      [DataRow(12.0, 14.0)]
      [DataRow(-5.0, 2.0)]
      public void PaddingCoversTheBlurPlusTwo(double blur, double expected)
      {
         Assert.AreEqual(expected, LiquidGlassLayout.Padding(blur), 1e-9);
      }
      [TestMethod]
      public void ClampShapeLimitsRadiiToHalfTheShorterSide()
      {
         LiquidGlassShape shape = LiquidGlassLayout.ClampShape(new Size(100, 40), new CornerRadius(4, 30, 50, -2), 16, 10);
         Assert.AreEqual(50, shape.HalfWidth, 1e-9);
         Assert.AreEqual(20, shape.HalfHeight, 1e-9);
         Assert.AreEqual(4, shape.TopLeft, 1e-9);
         Assert.AreEqual(20, shape.TopRight, 1e-9);
         Assert.AreEqual(20, shape.BottomRight, 1e-9);
         Assert.AreEqual(0, shape.BottomLeft, 1e-9);
      }
      [TestMethod]
      public void ClampShapeLimitsBezelAndDepthOnSmallSizes()
      {
         LiquidGlassShape small = LiquidGlassLayout.ClampShape(new Size(30, 12), new CornerRadius(0), 16, 10);
         Assert.AreEqual(6, small.Bezel, 1e-9);
         Assert.AreEqual(6, small.Depth, 1e-9);
         LiquidGlassShape thin = LiquidGlassLayout.ClampShape(new Size(200, 100), new CornerRadius(0), 0.1, 10);
         Assert.AreEqual(LiquidGlassLayout.MinBezel, thin.Bezel, 1e-9);
         Assert.AreEqual(10, thin.Depth, 1e-9);
      }
      [TestMethod]
      public void ZeroBezelTurnsRefractionOff()
      {
         LiquidGlassShape shape = LiquidGlassLayout.ClampShape(new Size(200, 100), new CornerRadius(16), 0, 10);
         Assert.AreEqual(0, shape.Depth, 1e-9);
         Assert.AreEqual(LiquidGlassLayout.MinBezel, shape.Bezel, 1e-9);
      }
      [TestMethod]
      public void NearlyEqualComparesEveryEdge()
      {
         var a = new Rect(10, 20, 30, 40);
         Assert.IsTrue(LiquidGlassLayout.NearlyEqual(a, new Rect(10.005, 19.995, 30.009, 40), 0.01));
         Assert.IsFalse(LiquidGlassLayout.NearlyEqual(a, new Rect(10.02, 20, 30, 40), 0.01));
         Assert.IsFalse(LiquidGlassLayout.NearlyEqual(a, new Rect(10, 20, 30, 40.5), 0.01));
         Assert.IsTrue(LiquidGlassLayout.NearlyEqual(Rect.Empty, Rect.Empty, 0.01));
         Assert.IsFalse(LiquidGlassLayout.NearlyEqual(a, Rect.Empty, 0.01));
      }
      [TestMethod]
      public void ConstantsArePackedInDips()
      {
         var size = new Size(200, 100);
         LiquidGlassShape shape = LiquidGlassLayout.ClampShape(size, new CornerRadius(1, 2, 3, 4), 24, 12);
         Assert.AreEqual(new Point4D(228, 128, 100, 50), LiquidGlassLayout.GeometryConstant(size, 14));
         Assert.AreEqual(new Point4D(1, 2, 3, 4), LiquidGlassLayout.RadiiConstant(shape));
         Point4D at96 = LiquidGlassLayout.ShapeConstant(shape, 1.0, 0.6);
         Assert.AreEqual(24, at96.X, 1e-9);
         Assert.AreEqual(12, at96.Y, 1e-9);
         Assert.AreEqual(1, at96.Z, 1e-9);
         Assert.AreEqual(0.6, at96.W, 1e-9);
         Point4D at144 = LiquidGlassLayout.ShapeConstant(shape, 1.5, 0.6);
         Assert.AreEqual(1 / 1.5, at144.Z, 1e-9);
         Assert.AreEqual(24, at144.X, 1e-9);
      }
   }
}
