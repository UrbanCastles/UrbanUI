using System;
using System.Globalization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   public class ArcGeometryBuilderTests
   {
      [TestMethod]
      public void ZeroGivesEmptyGeometry()
      {
         Assert.IsTrue(ArcGeometryBuilder.Build(32, 4, 0).IsEmpty());
         Assert.IsTrue(ArcGeometryBuilder.Build(32, 4, -2).IsEmpty());
         Assert.IsTrue(ArcGeometryBuilder.Build(32, 4, double.NaN).IsEmpty());
         Assert.IsTrue(ArcGeometryBuilder.Build(0, 4, 0.5).IsEmpty());
      }
      [TestMethod]
      public void FullGivesEllipseAndClamps()
      {
         var full = ArcGeometryBuilder.Build(32, 4, 1) as System.Windows.Media.EllipseGeometry;
         Assert.IsNotNull(full);
         Assert.AreEqual(14, full.RadiusX, 1e-9);
         Assert.AreEqual(16, full.Center.X, 1e-9);
         Assert.IsTrue(ArcGeometryBuilder.Build(32, 4, 7) is System.Windows.Media.EllipseGeometry);
      }
      [TestMethod]
      public void QuarterAndThreeQuartersEndAtExpectedPoints()
      {
         var quarter = (System.Windows.Media.PathGeometry)ArcGeometryBuilder.Build(32, 4, 0.25);
         var segment = (System.Windows.Media.ArcSegment)quarter.Figures[0].Segments[0];
         Assert.AreEqual(16, quarter.Figures[0].StartPoint.X, 1e-9);
         Assert.AreEqual(2, quarter.Figures[0].StartPoint.Y, 1e-9);
         Assert.AreEqual(30, segment.Point.X, 1e-9);
         Assert.AreEqual(16, segment.Point.Y, 1e-9);
         Assert.IsFalse(segment.IsLargeArc);
         var three = (System.Windows.Media.PathGeometry)ArcGeometryBuilder.Build(32, 4, 0.75);
         segment = (System.Windows.Media.ArcSegment)three.Figures[0].Segments[0];
         Assert.AreEqual(2, segment.Point.X, 1e-9);
         Assert.AreEqual(16, segment.Point.Y, 1e-9);
         Assert.IsTrue(segment.IsLargeArc);
      }
      [TestMethod]
      public void ResultIsFrozen()
      {
         Assert.IsTrue(ArcGeometryBuilder.Build(32, 4, 0.5).IsFrozen);
         Assert.IsTrue(ArcGeometryBuilder.Build(32, 4, 1).IsFrozen);
      }
   }
}
