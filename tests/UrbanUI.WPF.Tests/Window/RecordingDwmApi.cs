using System;
using System.Collections.Generic;
using UrbanUI.WPF.Controls.Window;

namespace UrbanUI.WPF.Tests.Windowing
{
   /// <summary>
   /// An <see cref="IDwmApi"/> that records every call and never touches the real window.
   /// </summary>
   internal sealed class RecordingDwmApi : IDwmApi
   {
      internal readonly List<(int State, int Flags, uint Color)> AccentCalls = new List<(int State, int Flags, uint Color)>();
      internal readonly List<(int Attribute, int Value)> AttributeCalls = new List<(int Attribute, int Value)>();
      internal readonly List<bool> BlurBehindCalls = new List<bool>();
      internal int FrameExtensions;
      internal int AttributeResult = 0;
      /// <summary>Per-attribute results that win over <see cref="AttributeResult"/>.</summary>
      internal readonly Dictionary<int, int> AttributeResults = new Dictionary<int, int>();
      internal bool AccentResult = true;
      internal int BlurBehindResult = 0;

      public int SetWindowAttribute(IntPtr hwnd, int attribute, int value)
      {
         AttributeCalls.Add((attribute, value));
         return AttributeResults.TryGetValue(attribute, out int hr) ? hr : AttributeResult;
      }

      public bool SetAccentPolicy(IntPtr hwnd, int accentState, int accentFlags, uint gradientColorAbgr)
      {
         AccentCalls.Add((accentState, accentFlags, gradientColorAbgr));
         return AccentResult;
      }

      public int ExtendFrameIntoClientArea(IntPtr hwnd, int left, int right, int top, int bottom)
      {
         FrameExtensions++;
         return 0;
      }

      public int EnableBlurBehind(IntPtr hwnd, bool enable)
      {
         BlurBehindCalls.Add(enable);
         return BlurBehindResult;
      }
   }
}
