using System;
namespace UrbanUI.WPF.Controls.Window
{
   /// <summary>
   /// The native window-composition calls used by the backdrop pipeline. Abstracted so the pipeline can be tested without a window.
   /// </summary>
   internal interface IDwmApi
   {
      /// <summary>Sets a DWM window attribute. Returns the HRESULT; 0 means success.</summary>
      int SetWindowAttribute(IntPtr hwnd, int attribute, int value);

      /// <summary>Sets an accent policy through the window composition attribute. Returns false on failure or when the export is missing.</summary>
      bool SetAccentPolicy(IntPtr hwnd, int accentState, int accentFlags, uint gradientColorAbgr);

      /// <summary>Extends the window frame into the client area. Returns the HRESULT; 0 means success.</summary>
      int ExtendFrameIntoClientArea(IntPtr hwnd, int left, int right, int top, int bottom);

      /// <summary>
      /// Turns per-pixel alpha for the client area on or off. On, it registers a blur-behind region outside the client area,
      /// so nothing is blurred or darkened and DWM only starts using the alpha of the window's pixels. Returns the HRESULT; 0 means success.
      /// </summary>
      int EnableBlurBehind(IntPtr hwnd, bool enable);
   }
}