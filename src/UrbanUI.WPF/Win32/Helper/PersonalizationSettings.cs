using System;
using Microsoft.Win32;
using UrbanUI.WPF.Diagnostics;

namespace UrbanUI.WPF.Win32.Helper
{
   internal static class PersonalizationSettings
   {
      private const string PersonalizeKey = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";

      /// <summary>
      /// Whether transparency effects are enabled. Missing values and read failures count as enabled.
      /// </summary>
      internal static bool TransparencyEnabled
      {
         get
         {
            int? value = ReadDword("EnableTransparency", out bool failed);
            return failed || value == null || value.Value != 0;
         }
      }

      /// <summary>
      /// Whether apps use the light theme. A missing value counts as light; a read failure returns null.
      /// </summary>
      internal static bool? AppsUseLightTheme
      {
         get
         {
            int? value = ReadDword("AppsUseLightTheme", out bool failed);
            if (failed)
            {
               return null;
            }
            return value == null || value.Value != 0;
         }
      }

      private static int? ReadDword(string name, out bool failed)
      {
         failed = false;
         try
         {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(PersonalizeKey, false))
            {
               if (key == null)
               {
                  return null;
               }
               object raw = key.GetValue(name);
               if (raw is int dword)
               {
                  return dword;
               }
               return null;
            }
         }
         catch (Exception ex) when (ex is System.Security.SecurityException || ex is UnauthorizedAccessException || ex is System.IO.IOException || ex is ObjectDisposedException)
         {
            failed = true;
            UrbanTrace.Verbose("Personalization", "Could not read " + name + ": " + ex.Message);
            return null;
         }
      }
   }
}
