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
      /// <summary>Every call in the order it was made, such as <c>attr:38=2</c>, <c>accent:4</c> or <c>blur:False</c>.</summary>
      internal readonly List<string> Log = new List<string>();
      /// <summary>Invoked with the log entry before the call is recorded as handled.</summary>
      internal Action<string> OnCall;
      internal int BlurBehindResult = 0;

      private void Record(string entry)
      {
         Log.Add(entry);
         OnCall?.Invoke(entry);
      }

      public int SetWindowAttribute(IntPtr hwnd, int attribute, int value)
      {
         AttributeCalls.Add((attribute, value));
         Record("attr:" + attribute + "=" + value);
         return AttributeResults.TryGetValue(attribute, out int hr) ? hr : AttributeResult;
      }

      public bool SetAccentPolicy(IntPtr hwnd, int accentState, int accentFlags, uint gradientColorAbgr)
      {
         AccentCalls.Add((accentState, accentFlags, gradientColorAbgr));
         Record("accent:" + accentState);
         return AccentResult;
      }

      public int ExtendFrameIntoClientArea(IntPtr hwnd, int left, int right, int top, int bottom)
      {
         FrameExtensions++;
         Record("extend");
         return 0;
      }

      public int EnableBlurBehind(IntPtr hwnd, bool enable)
      {
         BlurBehindCalls.Add(enable);
         Record("blur:" + enable);
         return BlurBehindResult;
      }
   }
}
