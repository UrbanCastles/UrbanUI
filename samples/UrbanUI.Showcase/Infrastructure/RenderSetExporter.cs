using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using UrbanUI.WPF.Themes;
namespace UrbanUI.Showcase.Infrastructure
{
   /// <summary>
   /// Draws every catalog page in each theme to PNG files, so the pages can be reviewed without clicking through them.
   /// The app renders its own pages with <see cref="RenderTargetBitmap"/>; nothing outside the app is read. It runs only
   /// when the user asks for it (Ctrl+Shift+F12 or "Export page renders" in the command palette).
   /// </summary>
   internal static class RenderSetExporter
   {
      /// <summary>The width every page is laid out at, in DIP.</summary>
      internal const double PageWidth = 1280;
      /// <summary>The tallest render, in DIP. Longer pages are cut here.</summary>
      internal const double MaxPageHeight = 8000;
      /// <summary>
      /// Renders each catalog page in each mode at 96 DPI to <c>&lt;id&gt;-&lt;mode&gt;.png</c> in the folder, then restores the
      /// theme that was active before. Call on the UI thread.
      /// </summary>
      /// <returns>The folder.</returns>
      internal static string Export(string folder, IEnumerable<UrbanThemeMode> modes)
      {
         if (string.IsNullOrWhiteSpace(folder))
         {
            throw new ArgumentException("A folder is required.", nameof(folder));
         }
         if (modes == null)
         {
            throw new ArgumentNullException(nameof(modes));
         }
         Directory.CreateDirectory(folder);
         UrbanThemeMode previousMode = ThemeManager.Mode;
         Color previousAccent = ThemeManager.Accent;
         try
         {
            foreach (UrbanThemeMode mode in modes)
            {
               ThemeManager.ApplyTheme(mode, previousAccent);
               foreach (CatalogEntry entry in ControlCatalog.Entries)
               {
                  var page = (UserControl)Activator.CreateInstance(entry.PageType);
                  Save(Render(page), Path.Combine(folder, entry.Id + "-" + mode.ToString().ToLowerInvariant() + ".png"));
               }
            }
         }
         finally
         {
            ThemeManager.ApplyTheme(previousMode, previousAccent);
         }
         return folder;
      }
      private static BitmapSource Render(UIElement page)
      {
         var host = new Border { Child = page };
         host.SetResourceReference(Border.BackgroundProperty, UrbanResourceKeys.SurfaceWindowBrush);
         host.SetResourceReference(TextElement.ForegroundProperty, UrbanResourceKeys.TextPrimaryBrush);
         host.SetResourceReference(TextElement.FontFamilyProperty, UrbanResourceKeys.FontFamilyText);
         host.SetResourceReference(TextElement.FontSizeProperty, UrbanResourceKeys.FontSizeBody);
         host.Measure(new Size(PageWidth, double.PositiveInfinity));
         double height = Math.Max(1, Math.Min(host.DesiredSize.Height, MaxPageHeight));
         host.Arrange(new Rect(0, 0, PageWidth, height));
         host.UpdateLayout();
         var bitmap = new RenderTargetBitmap((int)PageWidth, (int)Math.Ceiling(height), 96, 96, PixelFormats.Pbgra32);
         bitmap.Render(host);
         bitmap.Freeze();
         host.Child = null;
         return bitmap;
      }
      private static void Save(BitmapSource bitmap, string path)
      {
         var encoder = new PngBitmapEncoder();
         encoder.Frames.Add(BitmapFrame.Create(bitmap));
         using (FileStream stream = File.Create(path))
         {
            encoder.Save(stream);
         }
      }
   }
}
