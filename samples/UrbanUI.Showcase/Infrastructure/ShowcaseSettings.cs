using System;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Media;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Themes;
namespace UrbanUI.Showcase.Infrastructure
{
   /// <summary>The persisted preferences of the showcase.</summary>
   public sealed class ShowcaseSettings
   {
      /// <summary>The default accent color as a hex string.</summary>
      public const string DefaultAccent = "#1AA84E";
      private static readonly JsonSerializerOptions _options = CreateOptions();
      /// <summary>Gets or sets the settings in use by the running app.</summary>
      public static ShowcaseSettings Current { get; set; } = new ShowcaseSettings();
      /// <summary>Gets or sets the theme mode.</summary>
      public UrbanThemeMode ThemeMode { get; set; } = UrbanThemeMode.Dark;
      /// <summary>Gets or sets the accent color as a hex string.</summary>
      public string Accent { get; set; } = DefaultAccent;
      /// <summary>Gets or sets the default window backdrop.</summary>
      public WindowBackdropType Backdrop { get; set; } = WindowBackdropType.AcrylicBlur;
      /// <summary>Gets or sets the backdrop tint opacity. Null keeps the automatic value.</summary>
      public double? BackdropTintOpacity { get; set; }
      /// <summary>Gets or sets whether animations run.</summary>
      public bool AnimationsEnabled { get; set; } = SystemParameters.ClientAreaAnimation;
      /// <summary>Gets the default settings file path under the local application data folder.</summary>
      public static string DefaultPath
      {
         get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "UrbanUI.Showcase", "settings.json"); }
      }
      private static JsonSerializerOptions CreateOptions()
      {
         var options = new JsonSerializerOptions { WriteIndented = true };
         options.Converters.Add(new JsonStringEnumConverter());
         return options;
      }
      /// <summary>Reads the settings. A missing or unreadable file yields the defaults.</summary>
      public static ShowcaseSettings Load(string path = null)
      {
         string file = path ?? DefaultPath;
         try
         {
            if (!File.Exists(file))
            {
               return new ShowcaseSettings();
            }
            ShowcaseSettings loaded = JsonSerializer.Deserialize<ShowcaseSettings>(File.ReadAllText(file), _options);
            return loaded == null ? new ShowcaseSettings() : loaded.Sanitized();
         }
         catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is JsonException)
         {
            Trace.TraceWarning("UrbanUI.Showcase: settings could not be read: " + ex.Message);
            return new ShowcaseSettings();
         }
      }
      /// <summary>Writes the settings. Returns false when the file could not be written.</summary>
      public bool Save(string path = null)
      {
         string file = path ?? DefaultPath;
         try
         {
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            File.WriteAllText(file, JsonSerializer.Serialize(this, _options));
            return true;
         }
         catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
         {
            Trace.TraceWarning("UrbanUI.Showcase: settings could not be saved: " + ex.Message);
            return false;
         }
      }
      /// <summary>Gets the accent as a color. An invalid value yields the default accent.</summary>
      public Color GetAccentColor()
      {
         return TryParseColor(Accent, out Color color) ? color : (Color)ColorConverter.ConvertFromString(DefaultAccent);
      }
      /// <summary>Parses a hex color string.</summary>
      public static bool TryParseColor(string text, out Color color)
      {
         color = default;
         if (string.IsNullOrWhiteSpace(text))
         {
            return false;
         }
         try
         {
            color = (Color)ColorConverter.ConvertFromString(text.Trim());
            return true;
         }
         catch (FormatException)
         {
            return false;
         }
      }
      private ShowcaseSettings Sanitized()
      {
         if (!Enum.IsDefined(typeof(UrbanThemeMode), ThemeMode))
         {
            ThemeMode = UrbanThemeMode.Dark;
         }
         if (!Enum.IsDefined(typeof(WindowBackdropType), Backdrop))
         {
            Backdrop = WindowBackdropType.AcrylicBlur;
         }
         if (BackdropTintOpacity.HasValue && (double.IsNaN(BackdropTintOpacity.Value) || BackdropTintOpacity.Value < 0 || BackdropTintOpacity.Value > 1))
         {
            BackdropTintOpacity = null;
         }
         return this;
      }
   }
}


