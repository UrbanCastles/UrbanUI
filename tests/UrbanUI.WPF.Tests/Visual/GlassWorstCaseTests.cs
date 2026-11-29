using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tests.Theming;
using UrbanUI.WPF.Themes;
namespace UrbanUI.WPF.Tests.Visual
{
   /// <summary>
   /// Text on a default-styled glass has to stay readable whatever is behind it. White and black stand in for the brightest and
   /// darkest backdrops, in every theme. The scene is shown in a real window (see <see cref="TestWindow"/>).
   /// </summary>
   [TestClass]
   public class GlassWorstCaseTests
   {
      private const double GlassWidth = 240;
      private const double GlassHeight = 120;
      private GlassReaders _readers;
      public TestContext TestContext { get; set; }
      [TestInitialize]
      public void Initialize()
      {
         WpfTestHost.Run(() => _readers = GlassReaders.Force());
      }
      [TestCleanup]
      public void Cleanup()
      {
         WpfTestHost.Run(() => _readers.Restore());
         ThemeTestSupport.Reset();
      }
      [DataTestMethod]
      [DataRow(UrbanThemeMode.Dark, "white")]
      [DataRow(UrbanThemeMode.Dark, "black")]
      [DataRow(UrbanThemeMode.Light, "white")]
      [DataRow(UrbanThemeMode.Light, "black")]
      [DataRow(UrbanThemeMode.HighContrast, "white")]
      [DataRow(UrbanThemeMode.HighContrast, "black")]
      public void PrimaryTextOnDefaultGlassPassesOverTheBackdrop(UrbanThemeMode mode, string backdrop)
      {
         List<Violation> found = WpfTestHost.Run(() =>
         {
            var violations = new List<Violation>();
            ThemeScope.Apply(mode, ThemeTestSupport.DefaultAccent, () =>
            {
               var source = new Rectangle { Fill = backdrop == "white" ? Brushes.White : Brushes.Black };
               var text = new TextBlock { Text = "Text on glass", HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
               text.SetResourceReference(TextBlock.ForegroundProperty, UrbanResourceKeys.TextPrimaryBrush);
               text.SetResourceReference(TextBlock.FontFamilyProperty, UrbanResourceKeys.FontFamilyText);
               text.SetResourceReference(TextBlock.FontSizeProperty, UrbanResourceKeys.FontSizeBody);
               var glass = new LiquidGlass { BackdropSource = source, Content = text };
               var root = new Grid { Width = GlassWidth, Height = GlassHeight };
               root.Children.Add(source);
               root.Children.Add(glass);
               using (TestWindow.Show(root, GlassWidth, GlassHeight))
               {
                  Assert.AreEqual(LiquidGlassRenderMode.Full, glass.ActualMode);
                  var context = new AuditContext("glass-worst-case", mode, "#1AA84E", GlassWidth, 96, backdrop);
                  string path = PageRenderer.SavePng(PageRenderer.Snapshot(root, null, 96), System.IO.Path.Combine(TestContext.TestResultsDirectory, "renders"), context.FileName);
                  TestContext.WriteLine("Render written: " + path);
                  violations.AddRange(ContrastAudit.Run(root, null, 96, context));
               }
            });
            return violations;
         });
         Assert.AreEqual(0, found.Count, string.Join(Environment.NewLine, found));
      }
   }
}
