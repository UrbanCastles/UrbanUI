using System;
using System.Windows;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Win32;
using static UrbanUI.WPF.Win32.Interop.Structs.InteropStructs;
namespace UrbanUI.WPF.Tests.Windowing
{
   [TestClass]
   public class WindowGeometryTests
   {
      private static RECT Rect4(int left, int top, int right, int bottom)
      {
         return new RECT { Left = left, Top = top, Right = right, Bottom = bottom };
      }

      [TestMethod]
      public void DecodeScreenPointReadsNegativeCoordinates()
      {
         Point p = WindowGeometry.DecodeScreenPoint(new IntPtr(unchecked((int)0xFFFFFF9C)));
         Assert.AreEqual(-100.0, p.X);
         Assert.AreEqual(-1.0, p.Y);
      }

      [TestMethod]
      public void DecodeScreenPointIgnoresHighBitsOf64BitValues()
      {
         long raw = unchecked((long)0x7FFF_1234_0064_0032);
         Point p = WindowGeometry.DecodeScreenPoint(new IntPtr(raw));
         Assert.AreEqual(0x32, p.X);
         Assert.AreEqual(0x64, p.Y);
      }

      [TestMethod]
      public void DecodeScreenPointHandlesLargeValuesWithoutThrowing()
      {
         Point p = WindowGeometry.DecodeScreenPoint(new IntPtr(long.MaxValue));
         Assert.AreEqual(-1.0, p.X);
         Assert.AreEqual(-1.0, p.Y);
      }

      [DataTestMethod]
      [DataRow(1.0)]
      [DataRow(1.5)]
      [DataRow(2.0)]
      public void PaddingForBottomTaskbar(double scale)
      {
         var dpi = new DpiScale(scale, scale);
         RECT work = Rect4(0, 0, 1920, 1040);
         RECT window = Rect4(-8, -8, 1928, 1048);
         Thickness t = WindowGeometry.ComputeMaximizedPadding(window, work, dpi);
         Assert.AreEqual(8 / scale, t.Left, 1e-9);
         Assert.AreEqual(8 / scale, t.Top, 1e-9);
         Assert.AreEqual(8 / scale, t.Right, 1e-9);
         Assert.AreEqual(8 / scale, t.Bottom, 1e-9);
      }

      [DataTestMethod]
      [DataRow(1.0)]
      [DataRow(1.5)]
      [DataRow(2.0)]
      public void PaddingForTaskbarOnEachEdge(double scale)
      {
         var dpi = new DpiScale(scale, scale);
         // Work area with the taskbar on the left, top, right and bottom; the window overflows it by 7 device pixels.
         RECT[] workAreas =
         {
            Rect4(48, 0, 1920, 1080),
            Rect4(0, 40, 1920, 1080),
            Rect4(0, 0, 1872, 1080),
            Rect4(0, 0, 1920, 1040)
         };
         foreach (RECT work in workAreas)
         {
            RECT window = Rect4(work.Left - 7, work.Top - 7, work.Right + 7, work.Bottom + 7);
            Thickness t = WindowGeometry.ComputeMaximizedPadding(window, work, dpi);
            Assert.AreEqual(7 / scale, t.Left, 1e-9);
            Assert.AreEqual(7 / scale, t.Top, 1e-9);
            Assert.AreEqual(7 / scale, t.Right, 1e-9);
            Assert.AreEqual(7 / scale, t.Bottom, 1e-9);
         }
      }

      [TestMethod]
      public void PaddingIsZeroWhenWindowFitsWorkArea()
      {
         RECT work = Rect4(0, 0, 1920, 1040);
         RECT window = Rect4(10, 10, 1900, 1000);
         Assert.AreEqual(new Thickness(0), WindowGeometry.ComputeMaximizedPadding(window, work, new DpiScale(1.0, 1.0)));
      }

      [TestMethod]
      public void PaddingIsPerEdge()
      {
         RECT work = Rect4(0, 0, 1000, 800);
         RECT window = Rect4(-3, 0, 1000, 806);
         Thickness t = WindowGeometry.ComputeMaximizedPadding(window, work, new DpiScale(1.0, 1.0));
         Assert.AreEqual(new Thickness(3, 0, 0, 6), t);
      }

      [TestMethod]
      public void PaddingDoesNotOverflowForExtremeRectangles()
      {
         RECT work = Rect4(int.MinValue, int.MinValue, int.MaxValue, int.MaxValue);
         RECT window = Rect4(int.MaxValue, int.MaxValue, int.MinValue, int.MinValue);
         Thickness t = WindowGeometry.ComputeMaximizedPadding(window, work, new DpiScale(1.0, 1.0));
         Assert.IsFalse(double.IsNaN(t.Left) || double.IsInfinity(t.Left));
         Assert.IsTrue(t.Left >= 0 && t.Top >= 0 && t.Right >= 0 && t.Bottom >= 0);
      }

      [TestMethod]
      public void RestorePositionKeepsHorizontalFraction()
      {
         var cursor = new POINT(1000, 20);
         POINT p = WindowGeometry.ComputeRestorePosition(cursor, new Point(500, 10), 1000, new Size(800, 600), new DpiScale(1.0, 1.0));
         Assert.AreEqual(1000 - 400, p.X);
         Assert.AreEqual(10, p.Y);
      }

      [TestMethod]
      public void RestorePositionScalesWithDpi()
      {
         var cursor = new POINT(2000, 100);
         POINT p = WindowGeometry.ComputeRestorePosition(cursor, new Point(250, 20), 1000, new Size(800, 600), new DpiScale(2.0, 2.0));
         Assert.AreEqual(2000 - (int)Math.Round(800 * 2.0 * 0.25), p.X);
         Assert.AreEqual(100 - 40, p.Y);
      }

      [TestMethod]
      public void RestorePositionClampsFraction()
      {
         var cursor = new POINT(500, 50);
         POINT left = WindowGeometry.ComputeRestorePosition(cursor, new Point(-40, 5), 1000, new Size(800, 600), new DpiScale(1.0, 1.0));
         POINT right = WindowGeometry.ComputeRestorePosition(cursor, new Point(2000, 5), 1000, new Size(800, 600), new DpiScale(1.0, 1.0));
         Assert.AreEqual(500, left.X);
         Assert.AreEqual(500 - 800, right.X);
      }

      [DataTestMethod]
      [DataRow(0.0)]
      [DataRow(-10.0)]
      public void RestorePositionUsesCenterWhenMaximizedWidthIsNotPositive(double maximizedWidth)
      {
         var cursor = new POINT(500, 50);
         POINT p = WindowGeometry.ComputeRestorePosition(cursor, new Point(300, 5), maximizedWidth, new Size(800, 600), new DpiScale(1.0, 1.0));
         Assert.AreEqual(500 - 400, p.X);
      }
   }
}
