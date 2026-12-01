using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using System.Windows.Resources;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Tools
{
   /// <summary>
   /// Reads the JSON theme list used by the original controls.
   /// </summary>
   /// <remarks>
   /// Deprecated. Theme the application with token themes and <see cref="ThemeDefinition"/> files through
   /// <see cref="ThemeManager"/> instead. The type keeps working until 1.0.
   /// </remarks>
   [Obsolete("ThemesTool and the JSON theme format are deprecated and are removed in 1.0. Use ThemeDefinition and ThemeManager.ApplyTheme(ThemeDefinition); see docs/migration-0.10.md.")]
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

         var root = MiniJson.Parse(json) as Dictionary<string, object>;
         var themes = new List<Theme>();
         bool skipped = false;
         List<object> items = MiniJson.GetList(root, "themes");
         if (items != null)
         {
            foreach (object item in items)
            {
               Theme theme = ReadTheme(item as Dictionary<string, object>);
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
      private static Theme ReadTheme(Dictionary<string, object> source)
      {
         if (source == null)
         {
            return null;
         }
         var theme = new Theme
         {
            Key = MiniJson.GetString(source, "Key"),
            Name = MiniJson.GetString(source, "Name"),
            Details = MiniJson.GetString(source, "Details"),
            IsDarkTheme = MiniJson.GetBool(source, "IsDarkTheme")
         };
         var converter = new BrushConverter();
         foreach (PropertyInfo property in typeof(Theme).GetProperties(BindingFlags.Public | BindingFlags.Instance))
         {
            if (property.PropertyType != typeof(Brush))
            {
               continue;
            }
            string text = MiniJson.GetString(source, property.Name);
            if (string.IsNullOrWhiteSpace(text))
            {
               continue;
            }
            try
            {
               property.SetValue(theme, (Brush)converter.ConvertFromInvariantString(text), null);
            }
            catch (Exception ex) when (ex is FormatException || ex is NotSupportedException || ex is ArgumentException)
            {
               throw new FormatException("Property '" + property.Name + "' is not a valid color: " + text, ex);
            }
         }
         return theme;
      }
      #endregion Load Themes
   }


}
