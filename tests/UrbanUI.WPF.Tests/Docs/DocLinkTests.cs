using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace UrbanUI.WPF.Tests.Docs
{
   /// <summary>
   /// Checks every relative link and image in README.md, docs and the control READMEs: each must resolve to a file or folder in the
   /// repository. Images must be files of the repository; the only remote images allowed are status badges.
   /// </summary>
   [TestClass]
   [TestCategory("Docs")]
   public class DocLinkTests
   {
      private static readonly Regex MarkdownLink = new Regex(@"(?<image>!?)\[(?:[^\]\[]|\[[^\]]*\])*\]\((?<target>[^)\s]+)(?:\s+""[^""]*"")?\)");
      private static readonly Regex HtmlImage = new Regex("<img\\b[^>]*\\bsrc=\"(?<target>[^\"]+)\"", RegexOptions.IgnoreCase);
      private static readonly Regex HtmlLink = new Regex("<a\\b[^>]*\\bhref=\"(?<target>[^\"]+)\"", RegexOptions.IgnoreCase);
      private static readonly string[] BadgeHosts = { "img.shields.io" };
      private static IEnumerable<object[]> DocRows => DocMarkdown.AllDocs().Select(f => new object[] { f });
      [DataTestMethod]
      [DynamicData(nameof(DocRows))]
      public void LinksAndImagesResolve(string file)
      {
         string path = DocMarkdown.Absolute(file);
         string folder = Path.GetDirectoryName(path);
         string root = Path.GetFullPath(DocMarkdown.RepositoryRoot());
         var failures = new List<string>();
         int checkedLinks = 0;
         foreach (KeyValuePair<string, bool> link in Links(File.ReadAllText(path)))
         {
            string target = link.Key;
            bool image = link.Value;
            if (target.StartsWith("#", StringComparison.Ordinal) || target.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase))
            {
               continue;
            }
            if (Uri.TryCreate(target, UriKind.Absolute, out Uri remote) && (remote.Scheme == Uri.UriSchemeHttp || remote.Scheme == Uri.UriSchemeHttps))
            {
               if (image && !BadgeHosts.Contains(remote.Host) && !remote.AbsolutePath.EndsWith("/badge.svg", StringComparison.Ordinal))
               {
                  failures.Add(target + ": images must be files of the repository (only status badges may be remote).");
               }
               continue;
            }
            checkedLinks++;
            string relative = Uri.UnescapeDataString(target.Split('#', '?')[0]);
            string resolved = Path.GetFullPath(Path.Combine(folder, relative.Replace('/', Path.DirectorySeparatorChar)));
            if (!resolved.StartsWith(root, StringComparison.OrdinalIgnoreCase))
            {
               failures.Add(target + ": points outside the repository.");
            }
            else if (!File.Exists(resolved) && !(Directory.Exists(resolved) && !image))
            {
               failures.Add(target + (image ? ": image not found." : ": file not found."));
            }
         }
         Assert.AreEqual(0, failures.Count, file + ":" + Environment.NewLine + string.Join(Environment.NewLine, failures));
         Assert.IsTrue(checkedLinks > 0, file + " links to no other doc, image or source file.");
      }
      /// <summary>Gets each link target outside code blocks and whether it is an image.</summary>
      private static IEnumerable<KeyValuePair<string, bool>> Links(string text)
      {
         bool inCode = false;
         foreach (string line in DocMarkdown.SplitLines(text))
         {
            if (line.TrimStart().StartsWith("```", StringComparison.Ordinal))
            {
               inCode = !inCode;
               continue;
            }
            if (inCode)
            {
               continue;
            }
            string plain = Regex.Replace(line, "`[^`]*`", string.Empty);
            foreach (Match match in MarkdownLink.Matches(plain))
            {
               yield return new KeyValuePair<string, bool>(match.Groups["target"].Value, match.Groups["image"].Value == "!");
               // A badge link wraps an image: [![alt](image)](link). Report the inner image too.
               Match inner = MarkdownLink.Match(match.Value.Substring(1));
               if (match.Groups["image"].Value != "!" && inner.Success && inner.Groups["image"].Value == "!")
               {
                  yield return new KeyValuePair<string, bool>(inner.Groups["target"].Value, true);
               }
            }
            foreach (Match match in HtmlImage.Matches(plain))
            {
               yield return new KeyValuePair<string, bool>(match.Groups["target"].Value, true);
            }
            foreach (Match match in HtmlLink.Matches(plain))
            {
               yield return new KeyValuePair<string, bool>(match.Groups["target"].Value, false);
            }
         }
      }
   }
}
