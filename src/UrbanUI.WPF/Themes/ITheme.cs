using System.Windows;

namespace UrbanUI.WPF.Themes
{
   public interface ITheme
   {
      void SetThemeUI(Theme theme, bool UpdateContentThemes = false);
      Theme GetTheme();
   }

   public static class ThemeChanger
   {
      public static void ChangeThemeOfPages(Theme theme)
      {
         Application app = Application.Current;
         if (app == null)
         {
            return;
         }
         var windows = new System.Collections.Generic.List<System.Windows.Window>();
         foreach (System.Windows.Window window in app.Windows)
         {
            windows.Add(window);
         }
         foreach (System.Windows.Window window in windows)
         {
            ThemeManager.SetTheme(window, theme);
         }
      }
   }
}
