using System;
using System.Windows.Media;

namespace UrbanUI.WPF.Themes
{
   /// <summary>
   /// Data for <see cref="ThemeManager.ThemeChanged"/>.
   /// </summary>
   public sealed class ThemeChangedEventArgs : EventArgs
   {
      internal ThemeChangedEventArgs(UrbanThemeMode mode, UrbanThemeMode actualMode, Color accent)
      {
         Mode = mode;
         ActualMode = actualMode;
         Accent = accent;
      }

      internal ThemeChangedEventArgs(UrbanThemeMode mode, UrbanThemeMode actualMode, Color accent, ThemeDefinition definition)
         : this(mode, actualMode, accent)
      {
         Definition = definition;
      }
      /// <summary>Gets the mode that was requested.</summary>
      public UrbanThemeMode Mode { get; }

      /// <summary>Gets the mode in effect: Dark, Light or HighContrast.</summary>
      public UrbanThemeMode ActualMode { get; }

      /// <summary>Gets the accent color in effect.</summary>
      public Color Accent { get; }
      /// <summary>Gets the theme definition that was applied, or null when a plain mode, accent or legacy theme was applied.</summary>
      public ThemeDefinition Definition { get; }
   }
}
