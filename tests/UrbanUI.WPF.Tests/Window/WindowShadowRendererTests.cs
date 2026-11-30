using System.Linq;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls.Window;
using static UrbanUI.WPF.Win32.Interop.Structs.InteropStructs;
namespace UrbanUI.WPF.Tests.Windowing
{
   /// <summary>The layout and the pixels of the shadow a window draws itself, without any window.</summary>
   [TestClass]
   public class WindowShadowRendererTests
   {
      private static readonly RECT Window = new RECT { Left = 100, Top = 100, Right = 500, Bottom = 400 };
      private static int Alpha(int pixel) => (pixel >> 24) & 0xFF;
      private static int Red(int pixel) => (pixel >> 16) & 0xFF;
      private static int Green(int pixel) => (pixel >> 8) & 0xFF;
      private static int Blue(int pixel) => pixel & 0xFF;
      private static int[] Fill(RECT area, int extent, Color color, double opacity)
      {
         var pixels = new int[(area.Right - area.Left) * (area.Bottom - area.Top)];
         WindowShadowRenderer.Fill(pixels, area, Window, extent, color, opacity);
         return pixels;
      }
      private static int Width(RECT r) => r.Right - r.Left;
      [DataTestMethod]
      [DataRow(16.0, 1.0, 16)]
      [DataRow(16.0, 1.25, 20)]
      [DataRow(16.0, 1.5, 24)]
      [DataRow(16.0, 2.0, 32)]
      [DataRow(10.2, 1.0, 11)]
      [DataRow(0.0, 1.5, 0)]
      [DataRow(16.0, 0.0, 0)]
      public void ExtentFollowsTheScale(double blur, double scale, int expected)
      {
         Assert.AreEqual(expected, WindowShadowRenderer.Extent(blur, scale));
      }
      [TestMethod]
      public void EdgesSurroundTheWindowWithoutOverlap()
      {
         RECT[] edges = WindowShadowRenderer.Layout(Window, 20);
         Assert.AreEqual(WindowShadowRenderer.EdgeCount, edges.Length);
         AssertRect(80, 80, 520, 100, edges[WindowShadowRenderer.Top], "top");
         AssertRect(80, 400, 520, 420, edges[WindowShadowRenderer.Bottom], "bottom");
         AssertRect(80, 100, 100, 400, edges[WindowShadowRenderer.Left], "left");
         AssertRect(500, 100, 520, 400, edges[WindowShadowRenderer.Right], "right");
         long area = edges.Sum(e => (long)(e.Right - e.Left) * (e.Bottom - e.Top));
         Assert.AreEqual(440L * 340 - 400L * 300, area, "the edges tile the ring around the window exactly");
      }
      [TestMethod]
      public void ShadowIsDarkestAtTheEdgeAndFadesOut()
      {
         RECT top = WindowShadowRenderer.Layout(Window, 24)[WindowShadowRenderer.Top];
         int[] pixels = Fill(top, 24, Colors.Black, 0.5);
         int column = Width(top) / 2;
         int previous = -1;
         for (int y = 0; y < 24; y++)
         {
            int alpha = Alpha(pixels[y * Width(top) + column]);
            Assert.IsTrue(alpha >= previous, "row " + y + " is at least as dark as the row above it");
            previous = alpha;
         }
         Assert.IsTrue(previous > 0.45 * 255 && previous <= 0.5 * 255 + 1, "next to the edge the alpha is about the opacity: " + previous);
         Assert.AreEqual(0, Alpha(pixels[column]), "the outer row has faded out");
      }
      [TestMethod]
      public void CornersAreAboutHalfAsDarkAsTheEdges()
      {
         RECT top = WindowShadowRenderer.Layout(Window, 24)[WindowShadowRenderer.Top];
         int[] pixels = Fill(top, 24, Colors.Black, 1);
         int width = Width(top);
         int edge = Alpha(pixels[23 * width + width / 2]);
         int corner = Alpha(pixels[23 * width + 23]);
         double ratio = (double)corner / edge;
         Assert.IsTrue(ratio > 0.4 && ratio < 0.55, "corner " + corner + " against edge " + edge);
         Assert.AreEqual(corner, Alpha(pixels[23 * width + width - 24]), 1, "both corners match");
      }
      [TestMethod]
      public void SidesMeetTheCornersWithoutASeam()
      {
         RECT[] edges = WindowShadowRenderer.Layout(Window, 24);
         RECT top = edges[WindowShadowRenderer.Top];
         RECT left = edges[WindowShadowRenderer.Left];
         int[] topPixels = Fill(top, 24, Colors.Black, 0.6);
         int[] leftPixels = Fill(left, 24, Colors.Black, 0.6);
         for (int x = 0; x < 24; x++)
         {
            int above = Alpha(topPixels[23 * Width(top) + x]);
            int below = Alpha(leftPixels[x]);
            Assert.IsTrue(System.Math.Abs(above - below) <= System.Math.Max(2, above / 6), "column " + x + ": " + above + " above the seam, " + below + " below it");
         }
      }
      [TestMethod]
      public void PixelsArePremultiplied()
      {
         var color = Color.FromRgb(200, 100, 50);
         RECT right = WindowShadowRenderer.Layout(Window, 16)[WindowShadowRenderer.Right];
         foreach (int pixel in Fill(right, 16, color, 1))
         {
            int alpha = Alpha(pixel);
            Assert.AreEqual(alpha * 200 / 255.0, Red(pixel), 1);
            Assert.AreEqual(alpha * 100 / 255.0, Green(pixel), 1);
            Assert.AreEqual(alpha * 50 / 255.0, Blue(pixel), 1);
         }
      }
      [TestMethod]
      public void ColorAlphaScalesTheOpacity()
      {
         RECT bottom = WindowShadowRenderer.Layout(Window, 16)[WindowShadowRenderer.Bottom];
         int[] halfColor = Fill(bottom, 16, Color.FromArgb(128, 0, 0, 0), 1);
         int[] halfOpacity = Fill(bottom, 16, Colors.Black, 128 / 255.0);
         for (int i = 0; i < halfColor.Length; i++)
         {
            Assert.AreEqual(Alpha(halfOpacity[i]), Alpha(halfColor[i]), 1);
         }
      }
      [TestMethod]
      public void NothingIsDrawnWithoutOpacityOrBlur()
      {
         RECT top = WindowShadowRenderer.Layout(Window, 16)[WindowShadowRenderer.Top];
         Assert.IsTrue(Fill(top, 16, Colors.Black, 0).All(p => p == 0), "opacity 0");
         Assert.IsTrue(Fill(top, 16, Colors.Transparent, 1).All(p => p == 0), "a transparent color");
         Assert.IsTrue(Fill(top, 0, Colors.Black, 1).All(p => p == 0), "no blur");
      }
      private static void AssertRect(int left, int top, int right, int bottom, RECT actual, string name)
      {
         Assert.AreEqual(left + "," + top + "," + right + "," + bottom, actual.Left + "," + actual.Top + "," + actual.Right + "," + actual.Bottom, name);
      }
   }
}
