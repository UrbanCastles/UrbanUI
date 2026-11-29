using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Resources;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Tools
{
   public class ThemesTool
   {
      private List<Theme> availableThemes = new List<Theme>();

      public ThemesTool() { }

      public ThemesTool(Uri uriSourceJson)
      {
         LoadThemes(uriSourceJson);
      }

      public Theme GetTheme(string themeKey)
      {
         if (string.IsNullOrWhiteSpace(themeKey) || availableThemes == null)
            return null;

         return availableThemes.FirstOrDefault(x => x != null && x.Key != null && string.Equals(x.Key, themeKey, StringComparison.OrdinalIgnoreCase));
      }

      public List<Theme> GetThemes()
      {
         return availableThemes;
      }


      #region Load Themes
      public void LoadThemes(Uri UriSource)
      {

         var fileContent = string.Empty;
         StreamResourceInfo streamInfo = Application.GetContentStream(UriSource);

         if (streamInfo == null || streamInfo.Stream == null)
         {
            UrbanTrace.Verbose("ThemesTool", "No content stream for " + UriSource + "; no themes loaded.");
            availableThemes = new List<Theme>();
            return;
         }

         using (StreamReader reader = new StreamReader(streamInfo.Stream))
         {
            fileContent = reader.ReadToEnd();
         }

         LoadThemesFromJson(fileContent);
      }

      internal void LoadThemesFromJson(string json)
      {
         if (string.IsNullOrWhiteSpace(json))
         {
            availableThemes = new List<Theme>();
            return;
         }

         var result = JsonConvert.DeserializeObject<ThemeList>(json);
         var themes = new List<Theme>();
         bool skipped = false;
         if (result != null && result.themes != null)
         {
            foreach (var theme in result.themes)
            {
               if (theme == null || string.IsNullOrEmpty(theme.Key))
               {
                  skipped = true;
                  continue;
               }

               themes.Add(theme);
            }
         }

         if (skipped)
         {
            UrbanTrace.Warn("ThemesTool", "Themes without a Key were skipped.");
         }

         availableThemes = themes;
      }
      #endregion Load Themes
   }


}
