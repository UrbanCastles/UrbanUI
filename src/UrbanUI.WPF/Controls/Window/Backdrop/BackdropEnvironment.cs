using System;
using System.Windows;
using UrbanUI.WPF.Win32.Helper;
namespace UrbanUI.WPF.Controls.Window
{
   /// <summary>
   /// The system and window conditions that decide which backdrop material can be used.
   /// </summary>
   internal readonly struct BackdropEnvironment
   {
      public BackdropEnvironment(Version os, bool transparencyEnabled, bool highContrast, bool allowsTransparency)
      {
         OsVersion = os ?? new Version(0, 0);
         TransparencyEnabled = transparencyEnabled;
         HighContrast = highContrast;
         AllowsTransparency = allowsTransparency;
      }

      public Version OsVersion { get; }

      public bool TransparencyEnabled { get; }

      public bool HighContrast { get; }

      public bool AllowsTransparency { get; }

      /// <summary>Reads the current operating system, personalization and window state.</summary>
      internal static BackdropEnvironment Capture(System.Windows.Window window)
      {
         return new BackdropEnvironment(
            OSVersionHelper.OSVersion,
            PersonalizationSettings.TransparencyEnabled,
            SystemParameters.HighContrast,
            window != null && window.AllowsTransparency);
      }
   }
}