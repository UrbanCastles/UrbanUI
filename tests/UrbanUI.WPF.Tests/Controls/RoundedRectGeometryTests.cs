using System.Windows;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   public class RoundedRectGeometryTests
   {
      [TestMethod]
      public void BoundsEqualTheSize()
      {
         Rect bounds = RoundedRectGeometry.Create(new Size(120, 60), new CornerRadius(8)).Bounds;
         Assert.AreEqual(0, bounds.X, 1e-6);
         Assert.AreEqual(0, bounds.Y, 1e-6);
         Assert.AreEqual(120, bounds.Width, 1e-6);
         Assert.AreEqual(60, bounds.Height, 1e-6);
      }
      [TestMethod]
      public void CornerPointIsOutsideOnlyWhenRounded()
      {
         Assert.IsFalse(RoundedRectGeometry.Create(new Size(120, 60), new CornerRadius(8)).FillContains(new Point(1, 1)));
         Geometry square = RoundedRectGeometry.Create(new Size(120, 60), new CornerRadius(0));
         Assert.IsInstanceOfType(square, typeof(RectangleGeometry));
         Assert.IsTrue(square.FillContains(new Point(1, 1)));
      }
      [TestMethod]
      public void MixedRadiiRoundOnlyTheirCorners()
      {
         Geometry geometry = RoundedRectGeometry.Create(new Size(100, 80), new CornerRadius(0, 10, 20, 30));
         Assert.IsTrue(geometry.FillContains(new Point(1, 1)));
         Assert.IsFalse(geometry.FillContains(new Point(99, 1)));
         Assert.IsFalse(geometry.FillContains(new Point(98, 78)));
         Assert.IsFalse(geometry.FillContains(new Point(2, 78)));
         Assert.IsTrue(geometry.FillContains(new Point(50, 40)));
         Assert.IsTrue(geometry.FillContains(new Point(95, 40)));
      }
      [TestMethod]
      public void OversizedRadiiAreLimitedToAPill()
      {
         Geometry pill = RoundedRectGeometry.Create(new Size(100, 40), new CornerRadius(100));
         Assert.AreEqual(100, pill.Bounds.Width, 1e-6);
         Assert.AreEqual(40, pill.Bounds.Height, 1e-6);
         Assert.IsTrue(pill.FillContains(new Point(50, 1)));
         Assert.IsFalse(pill.FillContains(new Point(2, 2)));
      }
      [TestMethod]
      public void ResultIsFrozen()
      {
         Assert.IsTrue(RoundedRectGeometry.Create(new Size(10, 10), new CornerRadius(2)).IsFrozen);
         Assert.IsTrue(RoundedRectGeometry.Create(new Size(10, 10), new CornerRadius(0)).IsFrozen);
      }
   }
}
