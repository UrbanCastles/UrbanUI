using System;
using System.Windows;
using System.Windows.Media;
using static UrbanUI.WPF.Win32.Interop.Structs.InteropStructs;
namespace UrbanUI.WPF.Win32
{
   /// <summary>
   /// Pure geometry helpers used by <see cref="UrbanUI.WPF.Controls.UrbanWindow"/> and its native hook.
   /// </summary>
   internal static class WindowGeometry
   {
      /// <summary>Whether a point in window coordinates lies on the top, left or right resize border that Windows keeps for sizing.</summary>
      internal static bool IsInResizeBorder(Point point, Size windowSize, Thickness border, bool canResize)
      {
         return canResize && (point.Y < border.Top || point.X < border.Left || point.X >= windowSize.Width - border.Right);
      }

      /// <summary>
      /// Decodes the signed 16-bit screen coordinates packed into the lParam of WM_NCHITTEST and WM_NCLBUTTONDOWN.
      /// Works for 32-bit and 64-bit pointers.
      /// </summary>
      internal static Point DecodeScreenPoint(IntPtr lParam)
      {
         long v = lParam.ToInt64();
         return new Point((short)(v & 0xFFFF), (short)((v >> 16) & 0xFFFF));
      }

      /// <summary>
      /// Returns the device-pixel rectangle of an element, or <see cref="Rect.Empty"/> when the element is null,
      /// not visible, or not connected to a presentation source.
      /// </summary>
      internal static Rect GetDeviceRect(FrameworkElement element)
      {
         if (element == null || !element.IsVisible || PresentationSource.FromVisual(element) == null)
         {
            return Rect.Empty;
         }
         Point topLeft = element.PointToScreen(new Point(0, 0));
         Point bottomRight = element.PointToScreen(new Point(element.ActualWidth, element.ActualHeight));
         return new Rect(topLeft, bottomRight);
      }

      /// <summary>
      /// Computes, per edge, how far the window rectangle extends beyond the monitor work area, in device-independent units.
      /// </summary>
      internal static Thickness ComputeMaximizedPadding(RECT windowRect, RECT workArea, DpiScale dpi)
      {
         double scaleX = dpi.DpiScaleX > 0 ? dpi.DpiScaleX : 1.0;
         double scaleY = dpi.DpiScaleY > 0 ? dpi.DpiScaleY : 1.0;
         double left = Math.Max(0, (long)workArea.Left - windowRect.Left) / scaleX;
         double top = Math.Max(0, (long)workArea.Top - windowRect.Top) / scaleY;
         double right = Math.Max(0, (long)windowRect.Right - workArea.Right) / scaleX;
         double bottom = Math.Max(0, (long)windowRect.Bottom - workArea.Bottom) / scaleY;
         return new Thickness(left, top, right, bottom);
      }

      /// <summary>
      /// Computes the device-pixel top-left corner for drag-to-restore. The cursor keeps its horizontal fraction of the
      /// restored width and its vertical offset inside the title bar.
      /// </summary>
      internal static POINT ComputeRestorePosition(POINT cursorDevice, Point cursorInWindowDip, double maximizedWidthDip, Size restoreSizeDip, DpiScale dpi)
      {
         double fraction = maximizedWidthDip <= 0 ? 0.5 : Math.Min(1.0, Math.Max(0.0, cursorInWindowDip.X / maximizedWidthDip));
         int x = cursorDevice.X - (int)Math.Round(restoreSizeDip.Width * dpi.DpiScaleX * fraction);
         int y = cursorDevice.Y - (int)Math.Round(cursorInWindowDip.Y * dpi.DpiScaleY);
         return new POINT(x, y);
      }
   }
}
