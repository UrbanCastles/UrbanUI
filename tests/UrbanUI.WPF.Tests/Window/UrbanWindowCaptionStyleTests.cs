using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.Windowing
{
   [TestClass]
   [TestCategory("Hwnd")]
   public class UrbanWindowCaptionStyleTests
   {
      private const int GWL_STYLE = -16;
      private const int WS_SYSMENU = 0x00080000;

      [DllImport("user32.dll")]
      private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

      private static bool HasSystemMenuStyle(IntPtr hwnd) => (GetWindowLong(hwnd, GWL_STYLE) & WS_SYSMENU) != 0;

      [TestMethod]
      [DataRow(WindowBackdropType.None)]
      [DataRow(WindowBackdropType.Mica)]
      [DataRow(WindowBackdropType.Acrylic)]
      [DataRow(WindowBackdropType.AcrylicBlur)]
      [DataRow(WindowBackdropType.Blur)]
      [DataRow(WindowBackdropType.Transparent)]
      public void NativeCaptionButtonsAreSuppressed(WindowBackdropType backdrop)
      {
         WpfTestHost.Run(() =>
         {
            var window = new UrbanWindow { Backdrop = backdrop };
            try
            {
               window.ApplyTemplate();
               IntPtr hwnd = new WindowInteropHelper(window).EnsureHandle();
               Assert.IsFalse(HasSystemMenuStyle(hwnd));
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }

      [TestMethod]
      public void SystemMenuStyleStaysOffWhenWindowPropertiesChange()
      {
         WpfTestHost.Run(() =>
         {
            var window = new UrbanWindow { Backdrop = WindowBackdropType.Acrylic };
            try
            {
               window.ApplyTemplate();
               IntPtr hwnd = new WindowInteropHelper(window).EnsureHandle();
               window.ResizeMode = ResizeMode.CanMinimize;
               window.ResizeMode = ResizeMode.CanResize;
               window.WindowStyle = WindowStyle.ToolWindow;
               window.WindowStyle = WindowStyle.SingleBorderWindow;
               window.BackdropTintOpacity = 0.0;
               Assert.IsFalse(HasSystemMenuStyle(hwnd));
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
   }
}
