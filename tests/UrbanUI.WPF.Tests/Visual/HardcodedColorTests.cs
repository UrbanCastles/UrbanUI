using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace UrbanUI.WPF.Tests.Visual
{
   /// <summary>Keeps colors in the theme tokens: library and showcase XAML may not carry color literals or named colors.</summary>
   [TestClass]
   public class HardcodedColorTests
   {
      private static readonly string[] TokenFiles = { "Tokens.xaml", "ShowcaseDark.xaml", "ShowcaseLight.xaml" };
      private static readonly Regex Hidden = new Regex(@"<!\[CDATA\[.*?\]\]>|<!--.*?-->", RegexOptions.Singleline);
      private static readonly Regex Literal = new Regex("([\\w.:]+)=\"(#[0-9A-Fa-f]{3,8}|" + NamedColors() + ")\"");
      private static string NamedColors()
      {
         return string.Join("|", typeof(Colors).GetProperties(BindingFlags.Public | BindingFlags.Static)
            .Select(property => property.Name)
            .Where(name => name != nameof(Colors.Transparent)));
      }
      private static string RepositoryRoot([CallerFilePath] string path = "")
      {
         return Path.GetFullPath(Path.Combine(Path.GetDirectoryName(path), "..", "..", ".."));
      }
      private static bool IsTokenFile(string file)
      {
         string separator = Path.DirectorySeparatorChar.ToString();
         return TokenFiles.Contains(Path.GetFileName(file)) || file.Contains(separator + "Themes" + separator + "Palettes" + separator);
      }
      [TestMethod]
      public void XamlUsesThemeTokensForColors()
      {
         string root = RepositoryRoot();
         string separator = Path.DirectorySeparatorChar.ToString();
         var hits = new List<string>();
         int scanned = 0;
         foreach (string folder in new[] { Path.Combine(root, "src", "UrbanUI.WPF"), Path.Combine(root, "samples", "UrbanUI.Showcase") })
         {
            foreach (string file in Directory.GetFiles(folder, "*.xaml", SearchOption.AllDirectories))
            {
               if (file.Contains(separator + "obj" + separator) || file.Contains(separator + "bin" + separator) || IsTokenFile(file))
               {
                  continue;
               }
               scanned++;
               string text = Hidden.Replace(File.ReadAllText(file), match => new string('\n', match.Value.Count(c => c == '\n')));
               string[] lines = text.Split('\n');
               for (int i = 0; i < lines.Length; i++)
               {
                  foreach (Match match in Literal.Matches(lines[i]))
                  {
                     hits.Add(file.Substring(root.Length + 1) + ":" + (i + 1) + " " + match.Value);
                  }
               }
            }
         }
         Assert.IsTrue(scanned > 40, "Only " + scanned + " XAML files were found under " + root);
         Assert.AreEqual(0, hits.Count, "Colors that bypass the theme tokens:" + Environment.NewLine + string.Join(Environment.NewLine, hits));
      }
   }
}
