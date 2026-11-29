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

      // UI tests run headed: the shared host in this file shows its window. Every other pattern, ShowDialog included, still applies to it.
      private const string HeadedHostFile = "TestWindow.cs";
      private static readonly string[] HeadedHostPatterns = { @"\bWindow\.Show\b", @"\.Show\(\)" };

      // Screen capture, display affinity, global hooks, input injection and UI automation clients. None belongs in the product.
      private static readonly string[] CapturePatterns =
      {
         @"\bBitBlt\b",
         @"\bCopyFromScreen\b",
         @"Windows\.Graphics\.Capture",
         @"\bGraphicsCaptureItem\b",
         @"\bIDXGIOutputDuplication\b",
         @"\bDuplicateOutput\b",
         @"\bSetWindowDisplayAffinity\b",
         @"\bWDA_EXCLUDEFROMCAPTURE\b",
         @"\bPrintWindow\b",
         @"\bGetDesktopWindow\b",
         @"\bSetWindowsHookEx\b",
         @"\bSendInput\b",
         @"\bmouse_event\b",
         @"\bkeybd_event\b",
         @"\bFlaUI\b",
         @"\bWinAppDriver\b",
         @"\bAppium\b"
      };

      // Per-frame or timed work. LiquidGlass only reacts to layout and property changes.
      private static readonly string[] FrameLoopPatterns =
      {
         @"CompositionTarget\.Rendering",
         @"\bDispatcherTimer\b",
         @"System\.Threading\.Timer\b",
         @"\bRenderTargetBitmap\b"
      };

      private static string TestsFolder([CallerFilePath] string path = "")
      {
         return Path.GetDirectoryName(Path.GetDirectoryName(path));
      }

      private static string RepositoryRoot()
      {
         return Path.GetDirectoryName(Path.GetDirectoryName(TestsFolder()));
      }

      private static List<string> Scan(string folder, string[] patterns)
      {
         var regexes = new List<Regex>();
         foreach (string pattern in patterns)
         {
            regexes.Add(new Regex(pattern));
         }
         string separator = Path.DirectorySeparatorChar.ToString();
         var hits = new List<string>();
         foreach (string file in Directory.GetFiles(folder, "*.cs", SearchOption.AllDirectories))
         {
            if (file.Contains(separator + "obj" + separator) || file.Contains(separator + "bin" + separator))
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
         return hits;
      }

      [TestMethod]
      public void ProductSourcesUseNoCaptureOrHookApis()
      {
         string root = RepositoryRoot();
         var hits = new List<string>();
         int scanned = 0;
         foreach (string name in new[] { "src", "samples", "tools" })
         {
            string folder = Path.Combine(root, name);
            if (!Directory.Exists(folder))
            {
               continue;
            }
            scanned++;
            hits.AddRange(Scan(folder, CapturePatterns));
         }
         Assert.IsTrue(scanned > 0, "No product folder was found under " + root);
         Assert.AreEqual(0, hits.Count, "Capture, hook or input APIs found:" + Environment.NewLine + string.Join(Environment.NewLine, hits));
      }

      [TestMethod]
      public void LiquidGlassHasNoFrameLoops()
      {
         string folder = Path.Combine(RepositoryRoot(), "src", "UrbanUI.WPF", "Controls", "LiquidGlass");
         Assert.IsTrue(Directory.Exists(folder), "Missing " + folder);
         List<string> hits = Scan(folder, FrameLoopPatterns);
         Assert.AreEqual(0, hits.Count, "Frame loops or timers found in LiquidGlass:" + Environment.NewLine + string.Join(Environment.NewLine, hits));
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
                  if (name == HeadedHostFile && Array.IndexOf(HeadedHostPatterns, regex.ToString()) >= 0)
                  {
                     continue;
                  }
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
