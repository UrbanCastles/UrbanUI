using System;
using System.Collections.Generic;
using UrbanUI.WPF.Controls.Window;

namespace UrbanUI.WPF.Tests.Windowing
{
   /// <summary>
   /// An <see cref="IDwmApi"/> that makes the real native calls and writes one line per call, with its result, to <see cref="Calls"/>.
   /// </summary>
   internal sealed class ForwardingDwmApi : IDwmApi
   {
      internal readonly List<string> Calls = new List<string>();

      public int SetWindowAttribute(IntPtr hwnd, int attribute, int value)
      {
         int hr = NativeDwmApi.Instance.SetWindowAttribute(hwnd, attribute, value);
         Calls.Add("attribute " + attribute + "=" + value + " -> " + Format(hr));
         return hr;
      }

      public bool SetAccentPolicy(IntPtr hwnd, int accentState, int accentFlags, uint gradientColorAbgr)
      {
         bool ok = NativeDwmApi.Instance.SetAccentPolicy(hwnd, accentState, accentFlags, gradientColorAbgr);
         Calls.Add("accent " + accentState + " flags " + accentFlags + " color 0x" + gradientColorAbgr.ToString("X8") + " -> " + ok);
         return ok;
      }

      public int ExtendFrameIntoClientArea(IntPtr hwnd, int left, int right, int top, int bottom)
      {
         int hr = NativeDwmApi.Instance.ExtendFrameIntoClientArea(hwnd, left, right, top, bottom);
         Calls.Add("extend " + left + "," + right + "," + top + "," + bottom + " -> " + Format(hr));
         return hr;
      }

      public int EnableBlurBehind(IntPtr hwnd, bool enable)
      {
         int hr = NativeDwmApi.Instance.EnableBlurBehind(hwnd, enable);
         Calls.Add("blurbehind " + enable + " -> " + Format(hr));
         return hr;
      }

      private static string Format(int hr)
      {
         return "0x" + hr.ToString("X8");
      }
   }
}
