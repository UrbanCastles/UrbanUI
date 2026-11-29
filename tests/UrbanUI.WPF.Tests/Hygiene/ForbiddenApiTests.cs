using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UrbanUI.WPF.Tests.Hygiene
{
   [TestClass]
   public class ForbiddenApiTests
   {
      private static readonly string[] Patterns =
      {
         @"\bWindow\.Show\b",
         @"\.Show\(\)",
         @"\bShowDialog\s*\(",
         @"\bSendInput\b",
         @"\bmouse_event\b",
         @"\bkeybd_event\b",
         @"\bAutomationElement\b",
         @"\bTreeWalker\b",
         @"UIAutomationClient",
         @"new\s+(KeyEventArgs|KeyboardEventArgs|MouseEventArgs|MouseButtonEventArgs|MouseWheelEventArgs|TextCompositionEventArgs)\b",
         @"Process\.Start"
      };

      private static string TestsFolder([CallerFilePath] string path = "")
      {
         return Path.GetDirectoryName(Path.GetDirectoryName(path));
      }

      [TestMethod]
      public void TestSourcesUseNoBannedApis()
      {
         string root = TestsFolder();
         var regexes = new List<Regex>();
         foreach (string pattern in Patterns)
         {
            regexes.Add(new Regex(pattern));
         }
         var hits = new List<string>();
         foreach (string file in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
         {
            string name = Path.GetFileName(file);
            string separator = Path.DirectorySeparatorChar.ToString();
            if (name == "ForbiddenApiTests.cs" || file.Contains(separator + "obj" + separator) || file.Contains(separator + "bin" + separator))
            {
               continue;
            }
            string[] lines = File.ReadAllLines(file);
            for (int i = 0; i < lines.Length; i++)
            {
               foreach (Regex regex in regexes)
               {
                  if (regex.IsMatch(lines[i]))
                  {
                     hits.Add(file + ":" + (i + 1) + " " + regex);
                  }
               }
            }
         }
         Assert.AreEqual(0, hits.Count, "Banned APIs found:" + Environment.NewLine + string.Join(Environment.NewLine, hits));
      }
   }
}
