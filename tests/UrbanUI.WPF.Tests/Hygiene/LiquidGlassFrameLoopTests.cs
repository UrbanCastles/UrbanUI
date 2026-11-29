using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace UrbanUI.WPF.Tests.Hygiene
{
   [TestClass]
   public class LiquidGlassFrameLoopTests
   {
      // LiquidGlass only reacts to layout and property changes, so it should never run per-frame or timed work.
      private static readonly string[] FrameLoopPatterns =
      {
         @"CompositionTarget\.Rendering",
         @"\bDispatcherTimer\b",
         @"System\.Threading\.Timer\b",
         @"\bRenderTargetBitmap\b"
      };

      private static string RepositoryRoot([CallerFilePath] string path = "")
      {
         // tests\UrbanUI.WPF.Tests\Hygiene\this file -> repository root
         return Path.GetDirectoryName(Path.GetDirectoryName(Path.GetDirectoryName(Path.GetDirectoryName(path))));
      }

      [TestMethod]
      public void LiquidGlassHasNoFrameLoops()
      {
         string folder = Path.Combine(RepositoryRoot(), "src", "UrbanUI.WPF", "Controls", "LiquidGlass");
         Assert.IsTrue(Directory.Exists(folder), "Missing " + folder);
         var regexes = new List<Regex>();
         foreach (string pattern in FrameLoopPatterns)
         {
            regexes.Add(new Regex(pattern));
         }
         var hits = new List<string>();
         foreach (string file in Directory.GetFiles(folder, "*.cs", SearchOption.AllDirectories))
         {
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
         Assert.AreEqual(0, hits.Count, "Frame loops or timers found in LiquidGlass:" + Environment.NewLine + string.Join(Environment.NewLine, hits));
      }
   }
}
