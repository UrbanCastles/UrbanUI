using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.Showcase;
using UrbanUI.Showcase.Infrastructure;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tests.Showcase;
using UrbanUI.WPF.Tests.Theming;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Tests.Visual
{
   /// <summary>
   /// Renders every showcase page and the shell in-process, each in a shown test window (see <see cref="PageRenderer.Host"/>),
   /// and checks contrast, icon size and overflow. Every render is written to <c>TestResults\...\renders</c> for review.
   /// </summary>
   [TestClass]
   [TestCategory("VisualAudit")]
   public class VisualAuditTests
   {
      private const double WideWidth = 1280;
      private const double NarrowWidth = 1024;
      private const double ShellHeight = 800;
      private const string DefaultAccent = "#1AA84E";
      private const string ShellPage = "shell";
      private static readonly string[] Accents = { DefaultAccent, "#FFB900" };
      private static readonly string[] Underlays = { "white", "black" };
      private static readonly double[] LowTints = { 0.5, 0.1 };
      public TestContext TestContext { get; set; }
      [TestCleanup]
      public void Cleanup()
      {
         ThemeTestSupport.Reset();
      }
      private static IEnumerable<object[]> ContrastRows
      {
         get
         {
            foreach (CatalogEntry entry in ControlCatalog.Entries)
            {
               foreach (UrbanThemeMode mode in new[] { UrbanThemeMode.Dark, UrbanThemeMode.Light })
               {
                  foreach (string accent in Accents)
                  {
                     yield return new object[] { entry.Id, mode, accent };
                  }
               }
               yield return new object[] { entry.Id, UrbanThemeMode.HighContrast, DefaultAccent };
            }
         }
      }
      private static IEnumerable<object[]> LayoutRows
      {
         get
         {
            foreach (CatalogEntry entry in ControlCatalog.Entries)
            {
               foreach (UrbanThemeMode mode in new[] { UrbanThemeMode.Dark, UrbanThemeMode.Light, UrbanThemeMode.HighContrast })
               {
                  yield return new object[] { entry.Id, mode, WideWidth };
                  yield return new object[] { entry.Id, mode, NarrowWidth };
               }
            }
         }
      }
      private static IEnumerable<object[]> PageRows => ShowcaseTestSupport.Entries;
      private static IEnumerable<object[]> ShellRows
      {
         get
         {
            foreach (UrbanThemeMode mode in new[] { UrbanThemeMode.Dark, UrbanThemeMode.Light, UrbanThemeMode.HighContrast })
            {
               foreach (string underlay in Underlays)
               {
                  yield return new object[] { mode, underlay };
               }
            }
         }
      }
      private static IEnumerable<object[]> LowTintModes
      {
         get
         {
            yield return new object[] { UrbanThemeMode.Dark };
            yield return new object[] { UrbanThemeMode.Light };
         }
      }
      [DataTestMethod]
      [DynamicData(nameof(ContrastRows))]
      public void PagePassesContrast(string id, UrbanThemeMode mode, string accent)
      {
         var context = new AuditContext(id, mode, accent, WideWidth, 96);
         Report(context, AuditPage(id, mode, accent, context, true, false));
      }
      [DataTestMethod]
      [DynamicData(nameof(LayoutRows))]
      public void PagePassesIconAndOverflow(string id, UrbanThemeMode mode, double width)
      {
         var context = new AuditContext(id, mode, DefaultAccent, width, 96);
         Report(context, AuditPage(id, mode, DefaultAccent, context, false, true));
      }
      [DataTestMethod]
      [DynamicData(nameof(PageRows))]
      public void PagePassesContrastAt150Percent(string id)
      {
         var context = new AuditContext(id, UrbanThemeMode.Dark, DefaultAccent, WideWidth, 144);
         Report(context, AuditPage(id, UrbanThemeMode.Dark, DefaultAccent, context, true, false));
      }
      [DataTestMethod]
      [DynamicData(nameof(ShellRows))]
      public void ShellPassesAtFullTint(UrbanThemeMode mode, string underlay)
      {
         var context = new AuditContext(ShellPage, mode, DefaultAccent, WideWidth, 96, underlay);
         Report(context, AuditShell(mode, underlay, 1.0, context));
      }
      [DataTestMethod]
      [DynamicData(nameof(LowTintModes))]
      public void ShellRendersAtLowTint(UrbanThemeMode mode)
      {
         foreach (double tint in LowTints)
         {
            foreach (string underlay in Underlays)
            {
               var context = new AuditContext(AuditExemptions.ShellLowTintPage, mode, DefaultAccent, WideWidth, 96, underlay + "-tint" + Math.Round(tint * 100));
               List<Violation> found = AuditShell(mode, underlay, tint, context);
               TestContext.WriteLine(context.FileName + ": " + found.Count + " violation(s), reported only.");
               foreach (Violation violation in found)
               {
                  AuditExemption exemption = AuditExemptions.Find(violation);
                  TestContext.WriteLine("Reported: " + violation + (exemption == null ? string.Empty : " | " + exemption.Reason));
               }
            }
         }
      }
      private List<Violation> AuditPage(string id, UrbanThemeMode mode, string accent, AuditContext context, bool contrast, bool layout)
      {
         return WpfTestHost.Run(() =>
         {
            var found = new List<Violation>();
            ThemeScope.Apply(mode, ParseColor(accent), () =>
            {
               Border host = ThemeScope.CreateHost(ShowcaseTestSupport.CreatePage(id));
               using (PageRenderer.Host(host, context.Width))
               {
                  Save(PageRenderer.Snapshot(host, null, context.Dpi), context);
                  if (contrast)
                  {
                     found.AddRange(ContrastAudit.Run(host, null, context.Dpi, context));
                  }
                  if (layout)
                  {
                     found.AddRange(IconSizeAudit.Run(host, context));
                     found.AddRange(OverflowAudit.Run(host, context));
                  }
               }
            });
            return found;
         });
      }
      private List<Violation> AuditShell(UrbanThemeMode mode, string underlayName, double tint, AuditContext context)
      {
         return WpfTestHost.Run(() =>
         {
            var found = new List<Violation>();
            ThemeScope.Apply(mode, ParseColor(DefaultAccent), () =>
            {
               var window = new MainWindow();
               Border host = null;
               try
               {
                  var content = (UIElement)window.Content;
                  window.Content = null;
                  host = ThemeScope.CreateHost(content, tint);
                  Brush underlay = underlayName == "white" ? Brushes.White : Brushes.Black;
                  using (PageRenderer.Host(host, WideWidth, ShellHeight))
                  {
                     Save(PageRenderer.Snapshot(host, underlay, context.Dpi), context);
                     found.AddRange(ContrastAudit.Run(host, underlay, context.Dpi, context));
                     found.AddRange(IconSizeAudit.Run(host, context));
                     found.AddRange(OverflowAudit.Run(host, context));
                  }
               }
               finally
               {
                  if (host != null)
                  {
                     host.Child = null;
                  }
                  WpfTestHost.CloseWindow(window);
               }
            });
            return found;
         });
      }
      private void Save(BitmapSource bitmap, AuditContext context)
      {
         string path = PageRenderer.SavePng(bitmap, Path.Combine(TestContext.TestResultsDirectory, "renders"), context.FileName);
         TestContext.WriteLine("Render written: " + path);
      }
      private void Report(AuditContext context, List<Violation> found)
      {
         var open = new List<Violation>();
         foreach (Violation violation in found)
         {
            AuditExemption exemption = AuditExemptions.Find(violation);
            if (exemption == null)
            {
               open.Add(violation);
               TestContext.WriteLine(violation.ToString());
            }
            else
            {
               TestContext.WriteLine("Exempt: " + violation + " | " + exemption.Reason);
            }
         }
         if (open.Count == 0)
         {
            return;
         }
         string message = context.FileName + ": " + open.Count + " visual audit violation(s)." + Environment.NewLine + string.Join(Environment.NewLine, open);
         if (IsEnforced())
         {
            Assert.Fail(message);
         }
         Assert.Inconclusive(message);
      }
      private static bool IsEnforced()
      {
         return AuditExemptions.Enforce;
      }
      private static Color ParseColor(string hex)
      {
         return (Color)ColorConverter.ConvertFromString(hex);
      }
   }
}
