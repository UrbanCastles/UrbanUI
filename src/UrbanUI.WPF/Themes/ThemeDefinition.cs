using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Media;
using UrbanUI.WPF.Tools;
namespace UrbanUI.WPF.Themes
{
   /// <summary>
   /// A theme described as data: a base mode, an optional accent and optional color token overrides. Definitions are read
   /// from small JSON files and applied with <see cref="ThemeManager.ApplyTheme(ThemeDefinition)"/>. A file is never loaded
   /// as XAML, so it is safe to accept from users.
   /// </summary>
   /// <remarks>
   /// Token names are the resource key without the <c>UrbanUI.Color.</c> prefix, for example <c>Surface.Window</c>.
   /// Values are hex colors (<c>#RGB</c>, <c>#RRGGBB</c> or <c>#AARRGGBB</c>). See docs/theming.md for the file format.
   /// </remarks>
   public sealed class ThemeDefinition
   {
      /// <summary>The largest theme file that is read, in bytes of text.</summary>
      internal const int MaxFileLength = 256 * 1024;
      internal const int MaxDepth = 32;
      internal const int MaxTokens = 200;
      internal const int MaxTextLength = 200;
      private const int FormatVersion = 1;
      private static readonly Regex KeyPattern = new Regex("^[A-Za-z0-9._-]{1,64}$", RegexOptions.CultureInvariant);
      private static readonly Regex TokenPattern = new Regex("^[A-Za-z0-9._]{1,100}$", RegexOptions.CultureInvariant);
      private readonly Dictionary<string, Color> _tokens;
      /// <summary>Creates a definition. Throws <see cref="ArgumentException"/> when a value is not allowed in a theme file.</summary>
      /// <param name="key">Unique key of 1 to 64 letters, digits, dots, dashes or underscores.</param>
      /// <param name="name">Display name. Uses the key when empty.</param>
      /// <param name="baseMode">Dark, Light or Glass.</param>
      /// <param name="accent">Accent color, or null to keep the current accent.</param>
      /// <param name="tokens">Color overrides by token name, or null.</param>
      /// <param name="details">Short description, or null.</param>
      public ThemeDefinition(string key, string name, UrbanThemeMode baseMode, Color? accent = null, IDictionary<string, Color> tokens = null, string details = null)
      {
         if (key == null || !KeyPattern.IsMatch(key))
         {
            throw new ArgumentException("The key must be 1 to 64 letters, digits, dots, dashes or underscores.", nameof(key));
         }
         if (baseMode != UrbanThemeMode.Dark && baseMode != UrbanThemeMode.Light && baseMode != UrbanThemeMode.Glass)
         {
            throw new ArgumentException("The base mode must be Dark, Light or Glass.", nameof(baseMode));
         }
         if ((name != null && name.Length > MaxTextLength) || (details != null && details.Length > MaxTextLength))
         {
            throw new ArgumentException("The name and details are limited to " + MaxTextLength + " characters.");
         }
         if (tokens != null && tokens.Count > MaxTokens)
         {
            throw new ArgumentException("A theme is limited to " + MaxTokens + " tokens.", nameof(tokens));
         }
         _tokens = new Dictionary<string, Color>(StringComparer.Ordinal);
         if (tokens != null)
         {
            foreach (KeyValuePair<string, Color> pair in tokens)
            {
               if (pair.Key == null || !TokenPattern.IsMatch(pair.Key))
               {
                  throw new ArgumentException("Invalid token name '" + pair.Key + "'.", nameof(tokens));
               }
               _tokens[pair.Key] = pair.Value;
            }
         }
         Key = key;
         Name = string.IsNullOrWhiteSpace(name) ? key : name;
         Details = details ?? string.Empty;
         BaseMode = baseMode;
         if (accent.HasValue)
         {
            Color forced = accent.Value;
            forced.A = 255;
            Accent = forced;
         }
      }
      /// <summary>Gets the unique key.</summary>
      public string Key { get; }
      /// <summary>Gets the display name.</summary>
      public string Name { get; }
      /// <summary>Gets the short description. Empty when the file has none.</summary>
      public string Details { get; }
      /// <summary>Gets the palette this theme starts from: Dark, Light or Glass.</summary>
      public UrbanThemeMode BaseMode { get; }
      /// <summary>Gets the accent color with alpha 255, or null to keep the current accent.</summary>
      public Color? Accent { get; }
      /// <summary>Gets the color overrides by token name.</summary>
      public IReadOnlyDictionary<string, Color> Tokens => _tokens;
      /// <summary>Reads a definition from JSON text. Throws <see cref="FormatException"/> when the text is not a valid theme file.</summary>
      public static ThemeDefinition Parse(string json)
      {
         if (json == null)
         {
            throw new ArgumentNullException(nameof(json));
         }
         if (json.Length > MaxFileLength)
         {
            throw new FormatException("The theme file is larger than " + (MaxFileLength / 1024) + " KB.");
         }
         var root = MiniJson.Parse(json, MaxDepth) as Dictionary<string, object>;
         if (root == null)
         {
            throw new FormatException("A theme file must contain a JSON object.");
         }
         if (MiniJson.TryGet(root, "format", out object format) && format != null && !(format is double number && number == FormatVersion))
         {
            throw new FormatException("Unsupported theme file format. Expected \"format\": " + FormatVersion + ".");
         }
         string key = MiniJson.GetString(root, "key");
         if (key == null || !KeyPattern.IsMatch(key))
         {
            throw new FormatException("\"key\" is required and must be 1 to 64 letters, digits, dots, dashes or underscores.");
         }
         string name = MiniJson.GetString(root, "name");
         string details = MiniJson.GetString(root, "details");
         if ((name != null && name.Length > MaxTextLength) || (details != null && details.Length > MaxTextLength))
         {
            throw new FormatException("\"name\" and \"details\" are limited to " + MaxTextLength + " characters.");
         }
         UrbanThemeMode baseMode = ParseBase(MiniJson.GetString(root, "base"));
         Color? accent = null;
         string accentText = MiniJson.GetString(root, "accent");
         if (!string.IsNullOrWhiteSpace(accentText))
         {
            accent = ParseColor(accentText, "accent");
         }
         var tokens = new Dictionary<string, Color>(StringComparer.Ordinal);
         Dictionary<string, object> tokenSource = MiniJson.GetObject(root, "tokens");
         if (tokenSource != null)
         {
            if (tokenSource.Count > MaxTokens)
            {
               throw new FormatException("A theme file is limited to " + MaxTokens + " tokens.");
            }
            foreach (KeyValuePair<string, object> pair in tokenSource)
            {
               if (!TokenPattern.IsMatch(pair.Key))
               {
                  throw new FormatException("Invalid token name '" + pair.Key + "'.");
               }
               tokens[pair.Key] = ParseColor(pair.Value as string, "tokens." + pair.Key);
            }
         }
         try
         {
            return new ThemeDefinition(key, name, baseMode, accent, tokens, details);
         }
         catch (ArgumentException ex)
         {
            throw new FormatException(ex.Message, ex);
         }
      }
      /// <summary>Reads a definition from JSON text and reports failure instead of throwing.</summary>
      public static bool TryParse(string json, out ThemeDefinition definition, out string error)
      {
         definition = null;
         error = null;
         try
         {
            definition = Parse(json);
            return true;
         }
         catch (Exception ex) when (ex is FormatException || ex is ArgumentException)
         {
            error = ex.Message;
            return false;
         }
      }
      /// <summary>Reads a definition from a UTF-8 file. Throws <see cref="FormatException"/> for invalid content and the usual IO exceptions for file problems.</summary>
      public static ThemeDefinition Load(string path)
      {
         if (path == null)
         {
            throw new ArgumentNullException(nameof(path));
         }
         if (new FileInfo(path).Length > MaxFileLength)
         {
            throw new FormatException("The theme file is larger than " + (MaxFileLength / 1024) + " KB.");
         }
         return Parse(File.ReadAllText(path, Encoding.UTF8));
      }
      /// <summary>Reads a definition from a file and reports failure instead of throwing.</summary>
      public static bool TryLoad(string path, out ThemeDefinition definition, out string error)
      {
         definition = null;
         error = null;
         try
         {
            definition = Load(path);
            return true;
         }
         catch (Exception ex) when (ex is FormatException || ex is ArgumentException || ex is IOException || ex is UnauthorizedAccessException || ex is SecurityException || ex is NotSupportedException)
         {
            error = ex.Message;
            return false;
         }
      }
      /// <summary>Writes the definition as theme file JSON.</summary>
      public string ToJson()
      {
         var sb = new StringBuilder();
         sb.Append("{\n");
         sb.Append("  \"format\": ").Append(FormatVersion).Append(",\n");
         sb.Append("  \"key\": ").Append(Quote(Key)).Append(",\n");
         sb.Append("  \"name\": ").Append(Quote(Name)).Append(",\n");
         if (Details.Length > 0)
         {
            sb.Append("  \"details\": ").Append(Quote(Details)).Append(",\n");
         }
         sb.Append("  \"base\": ").Append(Quote(BaseMode.ToString()));
         if (Accent.HasValue)
         {
            sb.Append(",\n  \"accent\": ").Append(Quote(ToHex(Accent.Value)));
         }
         if (_tokens.Count > 0)
         {
            var names = new List<string>(_tokens.Keys);
            names.Sort(StringComparer.Ordinal);
            sb.Append(",\n  \"tokens\": {\n");
            for (int i = 0; i < names.Count; i++)
            {
               sb.Append("    ").Append(Quote(names[i])).Append(": ").Append(Quote(ToHex(_tokens[names[i]])));
               sb.Append(i < names.Count - 1 ? ",\n" : "\n");
            }
            sb.Append("  }");
         }
         sb.Append("\n}\n");
         return sb.ToString();
      }
      internal static ThemeDefinition CreateBuiltIn(UrbanThemeMode mode)
      {
         string name = mode.ToString();
         return new ThemeDefinition(name.ToLowerInvariant(), name, mode, null, null, "Built-in " + name.ToLowerInvariant() + " palette");
      }
      private static UrbanThemeMode ParseBase(string text)
      {
         if (string.Equals(text, "Dark", StringComparison.OrdinalIgnoreCase))
         {
            return UrbanThemeMode.Dark;
         }
         if (string.Equals(text, "Light", StringComparison.OrdinalIgnoreCase))
         {
            return UrbanThemeMode.Light;
         }
         if (string.Equals(text, "Glass", StringComparison.OrdinalIgnoreCase))
         {
            return UrbanThemeMode.Glass;
         }
         if (string.Equals(text, "HighContrast", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "System", StringComparison.OrdinalIgnoreCase))
         {
            throw new FormatException("\"base\" cannot be " + text + ". High Contrast follows the Windows colors and System is a user choice. Use Dark, Light or Glass.");
         }
         throw new FormatException("\"base\" is required and must be Dark, Light or Glass.");
      }
      private static Color ParseColor(string text, string where)
      {
         if (text != null)
         {
            text = text.Trim();
         }
         if (string.IsNullOrEmpty(text) || text[0] != '#')
         {
            throw new FormatException("\"" + where + "\" must be a hex color such as #RRGGBB.");
         }
         string hex = text.Substring(1);
         for (int i = 0; i < hex.Length; i++)
         {
            if (!Uri.IsHexDigit(hex[i]))
            {
               throw new FormatException("\"" + where + "\" must be a hex color such as #RRGGBB.");
            }
         }
         switch (hex.Length)
         {
            case 3:
               return Color.FromRgb(Nibble(hex[0]), Nibble(hex[1]), Nibble(hex[2]));
            case 6:
               return Color.FromRgb(ReadByte(hex, 0), ReadByte(hex, 2), ReadByte(hex, 4));
            case 8:
               return Color.FromArgb(ReadByte(hex, 0), ReadByte(hex, 2), ReadByte(hex, 4), ReadByte(hex, 6));
            default:
               throw new FormatException("\"" + where + "\" must be #RGB, #RRGGBB or #AARRGGBB.");
         }
      }
      private static byte Nibble(char c)
      {
         byte value = Convert.ToByte(c.ToString(), 16);
         return (byte)(value * 17);
      }
      private static byte ReadByte(string hex, int start)
      {
         return byte.Parse(hex.Substring(start, 2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
      }
      private static string ToHex(Color color)
      {
         return color.A == 255
            ? string.Format(CultureInfo.InvariantCulture, "#{0:X2}{1:X2}{2:X2}", color.R, color.G, color.B)
            : string.Format(CultureInfo.InvariantCulture, "#{0:X2}{1:X2}{2:X2}{3:X2}", color.A, color.R, color.G, color.B);
      }
      private static string Quote(string text)
      {
         var sb = new StringBuilder("\"");
         foreach (char c in text)
         {
            switch (c)
            {
               case '"': sb.Append("\\\""); break;
               case '\\': sb.Append("\\\\"); break;
               case '\n': sb.Append("\\n"); break;
               case '\r': sb.Append("\\r"); break;
               case '\t': sb.Append("\\t"); break;
               default:
                  if (c < ' ')
                  {
                     sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                  }
                  else
                  {
                     sb.Append(c);
                  }
                  break;
            }
         }
         return sb.Append('"').ToString();
      }
   }
}