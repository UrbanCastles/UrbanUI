using System.Windows;

namespace UrbanUI.WPF.Themes
{
   /// <summary>
   /// Implemented by the original controls to receive a legacy <see cref="Theme"/>. New code themes through tokens and
   /// <see cref="ThemeManager"/>.
   /// </summary>
   public interface ITheme
   {
      void SetThemeUI(Theme theme, bool UpdateContentThemes = false);
      Theme GetTheme();
   }

   /// <summary>Pushes a legacy <see cref="Theme"/> to the original controls. Token themes do not need it.</summary>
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
