using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shell;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tests.Theming;
using UrbanUI.WPF.Themes;
using UrbanUI.WPF.Win32.Helper;
namespace UrbanUI.WPF.Tests.Windowing
{
   /// <summary>
   /// The Glass theme and the AcrylicBlur backdrop issue the same native calls whatever theme the window came from, and
   /// leaving the accent materials releases the accent state before the system material is set.
   /// </summary>
   [TestClass]
   [TestCategory("Hwnd")]
   public class UrbanWindowGlassPreservationTests
   {
      private const string Win11_22H2 = "10.0.22621";
      private const string Win10_22H2 = "10.0.19045";
      private const string GlassWindowStyle = "UrbanUI.Style.GlassWindow";
      private const string SystemBackdropAttribute = "attr:38=";
      [TestCleanup]
      public void Cleanup()
      {
         ThemeTestSupport.Reset();
      }
      private static BackdropEnvironment FakeEnvironment(string os)
      {
         return new BackdropEnvironment(Version.Parse(os), true, false, false);
      }
      private static IntPtr Show(UrbanWindow window, RecordingDwmApi api, string os)
      {
         if (window.Content == null)
         {
            window.Content = new System.Windows.Controls.Grid();
         }
         BackdropEnvironment environment = FakeEnvironment(os);
         window.DwmApi = api;
         window.EnvironmentReader = w => environment;
         window.ApplyTemplate();
         return TestWindow.ShowWindow(window);
      }
      private static UrbanWindow CreateGlassWindow()
      {
         var window = new UrbanWindow { Content = new System.Windows.Controls.Grid(), Backdrop = WindowBackdropType.AcrylicBlur };
         window.SetResourceReference(FrameworkElement.StyleProperty, GlassWindowStyle);
         return window;
      }
      private static Thickness Frame(UrbanWindow window)
      {
         return WindowChrome.GetWindowChrome(window).GlassFrameThickness;
      }
      private static void AssertAcrylicBlurState(UrbanWindow window, IntPtr hwnd, RecordingDwmApi api, string step)
      {
         TestWindow.Pump();
         CollectionAssert.Contains(api.AccentCalls, (4, 0, 0x01000000u), step + ": the acrylic accent policy");
         Assert.AreEqual(true, api.BlurBehindCalls.Last(), step + ": the blur-behind opt-in is on");
         Assert.AreEqual(WindowChromeHelper.AccentGlassFrame, Frame(window), step + ": the frame stays out of the client area");
         Assert.AreEqual((byte)0, HwndSource.FromHwnd(hwnd).CompositionTarget.BackgroundColor.A, step + ": the composition target is transparent");
         Assert.AreEqual(WindowBackdropType.AcrylicBlur, window.ActualBackdrop, step);
         Assert.IsTrue(window.IsBackdropActive, step);
      }
      private static int IndexOfFirst(List<string> log, Predicate<string> predicate)
      {
         return log.FindIndex(predicate);
      }
      private static bool IsSystemMaterial(string entry)
      {
         return entry.StartsWith(SystemBackdropAttribute, StringComparison.Ordinal) && entry != SystemBackdropAttribute + "1";
      }

      #region Glass and AcrylicBlur baseline
      [DataTestMethod]
      [DataRow(Win11_22H2)]
      [DataRow(Win10_22H2)]
      public void GlassWindowStyleWithAcrylicBlurIssuesTheAccentCalls(string os)
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.ApplyTheme(UrbanThemeMode.Glass, ThemeTestSupport.DefaultAccent);
            var api = new RecordingDwmApi();
            UrbanWindow window = CreateGlassWindow();
            try
            {
               IntPtr hwnd = Show(window, api, os);
               AssertAcrylicBlurState(window, hwnd, api, "glass window");
               CollectionAssert.AreEqual(new[] { true }, api.BlurBehindCalls);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [DataTestMethod]
      [DataRow(Win11_22H2)]
      [DataRow(Win10_22H2)]
      public void PlainWindowWithAcrylicBlurIssuesTheAccentCalls(string os)
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var window = new UrbanWindow { Backdrop = WindowBackdropType.AcrylicBlur };
            try
            {
               IntPtr hwnd = Show(window, api, os);
               AssertAcrylicBlurState(window, hwnd, api, "plain window");
               CollectionAssert.AreEqual(new[] { true }, api.BlurBehindCalls);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void DarkThenGlassThenAcrylicBlurEndsInTheGlassNativeState()
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.ApplyTheme(UrbanThemeMode.Dark, ThemeTestSupport.DefaultAccent);
            var api = new RecordingDwmApi();
            var window = new UrbanWindow { Backdrop = WindowBackdropType.Mica };
            try
            {
               IntPtr hwnd = Show(window, api, Win11_22H2);
               ThemeManager.ApplyTheme(UrbanThemeMode.Glass, ThemeTestSupport.DefaultAccent);
               window.Backdrop = WindowBackdropType.AcrylicBlur;
               AssertAcrylicBlurState(window, hwnd, api, "after Glass");
               Assert.AreEqual(UrbanThemeMode.Glass, ThemeManager.ActualMode);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void GlassThemeDefinitionAndPaletteStayAvailable()
      {
         WpfTestHost.Run(() =>
         {
            Assert.IsTrue(ThemeManager.AvailableThemes.Any(d => d.BaseMode == UrbanThemeMode.Glass), "the built-in Glass definition");
            ThemeManager.ApplyTheme(UrbanThemeMode.Glass, ThemeTestSupport.DefaultAccent);
            Assert.AreEqual(UrbanThemeMode.Glass, ThemeManager.ActualMode);
            Assert.IsNotNull(Application.Current.TryFindResource(UrbanResourceKeys.GlassTintEndBrush), "Glass.TintEnd");
            Assert.IsNotNull(Application.Current.TryFindResource(UrbanResourceKeys.GlassStrokeBrush), "Glass.Stroke");
            Assert.IsNotNull(Application.Current.TryFindResource(UrbanResourceKeys.GlassTintBrush), "Glass.Tint");
         });
      }
      [TestMethod]
      public void MicaToAcrylicBlurAndAcrylicBlurToBlurSequencesAreUnchanged()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var window = new UrbanWindow { Backdrop = WindowBackdropType.Mica };
            try
            {
               Show(window, api, Win11_22H2);
               int before = api.Log.Count;
               window.Backdrop = WindowBackdropType.AcrylicBlur;
               List<string> toAcrylic = api.Log.Skip(before).ToList();
               CollectionAssert.AreEqual(ExpectedMicaToAcrylicBlur, toAcrylic, string.Join(", ", toAcrylic));
               before = api.Log.Count;
               window.Backdrop = WindowBackdropType.Blur;
               List<string> toBlur = api.Log.Skip(before).ToList();
               CollectionAssert.AreEqual(ExpectedAcrylicBlurToBlur, toBlur, string.Join(", ", toBlur));
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      private static readonly string[] ExpectedMicaToAcrylicBlur = { "attr:38=1", "accent:4", "blur:True", "attr:35=-1", "attr:20=1" };
      private static readonly string[] ExpectedAcrylicBlurToBlur = { "accent:0", "accent:3", "blur:True", "attr:35=-1", "attr:20=1" };
      #endregion Glass and AcrylicBlur baseline

      #region Leaving the accent materials
      [TestMethod]
      public void AcrylicBlurToMicaReleasesTheAccentBeforeTheMaterial()
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var window = new UrbanWindow { Backdrop = WindowBackdropType.AcrylicBlur };
            try
            {
               IntPtr hwnd = Show(window, api, Win11_22H2);
               Thickness? frameAtMaterial = null;
               api.OnCall = entry =>
               {
                  if (frameAtMaterial == null && entry == SystemBackdropAttribute + "2")
                  {
                     frameAtMaterial = Frame(window);
                  }
               };
               int before = api.Log.Count;
               window.Backdrop = WindowBackdropType.Mica;
               TestWindow.Pump();
               List<string> log = api.Log.Skip(before).ToList();
               string text = string.Join(", ", log);
               int material = IndexOfFirst(log, e => e == SystemBackdropAttribute + "2");
               int accentOff = IndexOfFirst(log, e => e == "accent:0");
               int blurOff = IndexOfFirst(log, e => e == "blur:False");
               Assert.IsTrue(material >= 0, "Mica is set: " + text);
               Assert.IsTrue(accentOff >= 0 && accentOff < material, "the accent is disabled before the material: " + text);
               Assert.IsTrue(blurOff >= 0 && blurOff < material, "blur-behind is off before the material: " + text);
               Assert.AreEqual(WindowChromeHelper.SheetGlassFrame, frameAtMaterial, "the sheet frame is in place when the material is set");
               Assert.AreEqual(1, log.Count(e => e == "accent:0"), "the accent is disabled once: " + text);
               CollectionAssert.AreEqual(new[] { true, false }, api.BlurBehindCalls);
               Assert.AreEqual(WindowBackdropType.Mica, window.ActualBackdrop);
               Assert.IsTrue(window.IsBackdropActive);
               Assert.AreEqual(WindowChromeHelper.SheetGlassFrame, Frame(window));
               Assert.AreEqual((38, 2), api.AttributeCalls.Last(c => c.Attribute == 38));
               Assert.AreEqual((byte)0, HwndSource.FromHwnd(hwnd).CompositionTarget.BackgroundColor.A, "the material draws behind a transparent composition target");
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void GlassThenLightThenMicaReleasesTheAccentBeforeTheMaterial()
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.ApplyTheme(UrbanThemeMode.Glass, ThemeTestSupport.DefaultAccent);
            var api = new RecordingDwmApi();
            UrbanWindow window = CreateGlassWindow();
            try
            {
               Show(window, api, Win11_22H2);
               int before = api.Log.Count;
               ThemeManager.ApplyTheme(UrbanThemeMode.Light, ThemeTestSupport.DefaultAccent);
               window.ClearValue(FrameworkElement.StyleProperty);
               window.Backdrop = WindowBackdropType.Mica;
               TestWindow.Pump();
               List<string> log = api.Log.Skip(before).ToList();
               string text = string.Join(", ", log);
               int material = IndexOfFirst(log, e => e == SystemBackdropAttribute + "2");
               Assert.IsTrue(material >= 0, text);
               Assert.IsTrue(log.IndexOf("accent:0") >= 0 && log.IndexOf("accent:0") < material, text);
               Assert.IsTrue(log.IndexOf("blur:False") >= 0 && log.IndexOf("blur:False") < material, text);
               Assert.AreEqual(WindowBackdropType.Mica, window.ActualBackdrop);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [DataTestMethod]
      [DataRow(WindowBackdropType.Tabbed)]
      [DataRow(WindowBackdropType.Acrylic)]
      [DataRow(WindowBackdropType.None)]
      public void LeavingAcrylicBlurAlwaysReleasesTheAccentFirst(WindowBackdropType next)
      {
         WpfTestHost.Run(() =>
         {
            var api = new RecordingDwmApi();
            var window = new UrbanWindow { Backdrop = WindowBackdropType.AcrylicBlur };
            try
            {
               Show(window, api, Win11_22H2);
               int before = api.Log.Count;
               window.Backdrop = next;
               TestWindow.Pump();
               List<string> log = api.Log.Skip(before).ToList();
               string text = string.Join(", ", log);
               int material = IndexOfFirst(log, IsSystemMaterial);
               int accentOff = log.IndexOf("accent:0");
               int blurOff = log.IndexOf("blur:False");
               Assert.IsTrue(accentOff >= 0 && blurOff >= 0, text);
               if (material >= 0)
               {
                  Assert.IsTrue(accentOff < material && blurOff < material, text);
               }
               Assert.AreEqual(1, log.Count(e => e == "accent:0"), text);
               Assert.AreEqual(WindowChromeHelper.SheetGlassFrame, Frame(window));
               Assert.AreEqual(next, window.ActualBackdrop);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      [TestMethod]
      public void GlassToLightToGlassBringsTheAcrylicCallsBack()
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.ApplyTheme(UrbanThemeMode.Glass, ThemeTestSupport.DefaultAccent);
            var api = new RecordingDwmApi();
            UrbanWindow window = CreateGlassWindow();
            try
            {
               IntPtr hwnd = Show(window, api, Win11_22H2);
               AssertAcrylicBlurState(window, hwnd, api, "Glass");
               ThemeManager.ApplyTheme(UrbanThemeMode.Light, ThemeTestSupport.DefaultAccent);
               window.Backdrop = WindowBackdropType.Mica;
               Assert.AreEqual(WindowBackdropType.Mica, window.ActualBackdrop);
               int before = api.Log.Count;
               ThemeManager.ApplyTheme(UrbanThemeMode.Glass, ThemeTestSupport.DefaultAccent);
               window.Backdrop = WindowBackdropType.AcrylicBlur;
               AssertAcrylicBlurState(window, hwnd, api, "Glass again");
               CollectionAssert.Contains(api.Log.Skip(before).ToList(), "accent:4");
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
      #endregion Leaving the accent materials
   }
}
