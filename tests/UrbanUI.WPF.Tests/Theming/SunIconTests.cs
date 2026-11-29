using System.Windows;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Tests.Theming
{
   [TestClass]
   public class SunIconTests
   {
      [TestMethod]
      public void SunIsAFilledCircleWithEightRays()
      {
         WpfTestHost.Run(() =>
         {
            PathGeometry sun = PathGeometry.CreateFromGeometry(UrbanIcons.Sun);
            Assert.AreEqual(9, sun.Figures.Count, "one circle and eight rays");
            Rect bounds = sun.Bounds;
            Assert.AreEqual(8.0, bounds.Left + bounds.Width / 2, 0.05);
            Assert.AreEqual(8.0, bounds.Top + bounds.Height / 2, 0.05);
            Assert.IsTrue(bounds.Width >= 13.5 && bounds.Width <= 16, "uses the 16 px grid like the moon");
            Assert.AreEqual(bounds.Width, bounds.Height, 0.05);
            foreach (PathFigure figure in sun.Figures)
            {
               Assert.IsTrue(figure.IsClosed && figure.IsFilled, "every part is a closed shape, so a filled Path draws it");
            }
            double circle = new PathGeometry(new[] { sun.Figures[0] }).GetArea();
            Assert.IsTrue(sun.GetArea() > circle * 1.25, "the rays add visible area");
         });
      }
   }
}
