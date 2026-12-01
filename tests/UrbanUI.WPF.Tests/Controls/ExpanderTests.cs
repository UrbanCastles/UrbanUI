using System;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tests.Theming;
using UrbanUI.WPF.Tests.Visual;
using UrbanUI.WPF.Themes;
using StockExpander = System.Windows.Controls.Expander;
using UrbanExpander = UrbanUI.WPF.Controls.Expander;
namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   public class ExpanderTests
   {
      private static readonly TimeSpan WaitLimit = TimeSpan.FromSeconds(10);
      private bool _animationsEnabled;
      [TestInitialize]
      public void Initialize()
      {
         WpfTestHost.Run(() => _animationsEnabled = ThemeManager.AnimationsEnabled);
      }
      [TestCleanup]
      public void Cleanup()
      {
         WpfTestHost.Run(() => ThemeManager.AnimationsEnabled = _animationsEnabled);
         ThemeTestSupport.Reset();
      }
      private static UrbanExpander Create()
      {
         var expander = new UrbanExpander { Header = "Header", Content = new TextBlock { Text = "Body", Height = 60 }, Width = 300 };
         PartAssert.Init(expander);
         WpfTestHost.Layout(expander, 300, 300);
         return expander;
      }
      private static T Part<T>(Control control, string name) where T : class
      {
         var part = control.Template.FindName(name, control) as T;
         Assert.IsNotNull(part, "missing " + name);
         return part;
      }
      private static ToggleButton Toggle(Control expander) => Part<ToggleButton>(expander, UrbanExpander.HeaderTogglePart);
      private static T Inner<T>(Control expander, string name) where T : class
      {
         ToggleButton toggle = Toggle(expander);
         toggle.ApplyTemplate();
         var part = toggle.Template.FindName(name, toggle) as T;
         Assert.IsNotNull(part, "missing " + name);
         return part;
      }
      private static T Resource<T>(string key) => (T)Application.Current.FindResource(key);
      /// <summary>Pumps the dispatcher until the condition holds. The timeout is only an upper bound.</summary>
      private static void WaitFor(Func<bool> condition, string what)
      {
         if (condition())
         {
            return;
         }
         var frame = new DispatcherFrame();
         bool timedOut = false;
         var timer = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(10) };
         DateTime limit = DateTime.UtcNow + WaitLimit;
         timer.Tick += (s, e) =>
         {
            if (condition())
            {
               frame.Continue = false;
            }
            else if (DateTime.UtcNow > limit)
            {
               timedOut = true;
               frame.Continue = false;
            }
         };
         timer.Start();
         try
         {
            Dispatcher.PushFrame(frame);
         }
         finally
         {
            timer.Stop();
         }
         Assert.IsFalse(timedOut, "Timed out waiting for " + what);
      }
      private static Window Show(UrbanExpander expander)
      {
         var window = new Window
         {
            Width = 400,
            Height = 400,
            ShowInTaskbar = false,
            ShowActivated = false,
            Content = new StackPanel { Children = { expander } }
         };
         window.Show();
         return window;
      }
      private static T Find<T>(DependencyObject root, Func<T, bool> match) where T : DependencyObject
      {
         int count = VisualTreeHelper.GetChildrenCount(root);
         for (int i = 0; i < count; i++)
         {
            DependencyObject child = VisualTreeHelper.GetChild(root, i);
            if (child is T found && match(found))
            {
               return found;
            }
            T deeper = Find(child, match);
            if (deeper != null)
            {
               return deeper;
            }
         }
         return null;
      }
      private static void AssertDefaults(UrbanThemeMode mode)
      {
         ThemeScope.Apply(mode, ThemeTestSupport.DefaultAccent, () =>
         {
            UrbanExpander expander = Create();
            Assert.AreSame(Resource<Brush>(UrbanResourceKeys.TextPrimaryBrush), expander.HeaderForeground, mode + " HeaderForeground");
            Assert.AreSame(Resource<Brush>(UrbanResourceKeys.ControlFillHoverBrush), expander.HeaderHoverBackground, mode + " HeaderHoverBackground");
            Assert.AreSame(Resource<Brush>(UrbanResourceKeys.ControlFillPressedBrush), expander.HeaderPressedBackground, mode + " HeaderPressedBackground");
            Assert.AreSame(Resource<Brush>(UrbanResourceKeys.TextSecondaryBrush), expander.ArrowBrush, mode + " ArrowBrush");
            Assert.AreSame(Resource<Brush>(UrbanResourceKeys.ControlStrokeBrush), expander.BorderBrush, mode + " BorderBrush");
            Assert.AreSame(Resource<Brush>(UrbanResourceKeys.SurfaceLayerBrush), expander.Background, mode + " Background");
            Assert.AreEqual(Resource<CornerRadius>(UrbanResourceKeys.CornerRadiusControl), expander.CornerRadius, mode + " CornerRadius");
            Assert.AreEqual(Resource<Duration>(UrbanResourceKeys.DurationNormal), expander.AnimationDuration, mode + " AnimationDuration");
            Assert.AreEqual(Colors.Transparent, ((SolidColorBrush)expander.HeaderBackground).Color);
            Assert.AreEqual(Colors.Transparent, ((SolidColorBrush)expander.ContentBackground).Color);
            Assert.AreEqual(ExpanderArrowPosition.Right, expander.ArrowPosition);
            Assert.IsTrue(expander.IsAnimated);
            Assert.AreEqual(new Thickness(12, 4, 12, 4), expander.HeaderPadding);
            Assert.AreEqual(new Thickness(12, 4, 12, 12), expander.ContentPadding);
            Assert.AreSame(expander.HeaderForeground, Inner<System.Windows.Controls.ContentPresenter>(expander, "HeaderSite").GetValue(TextElement.ForegroundProperty));
         });
      }
      [TestMethod]
      public void DefaultsResolveToTokensInDark() => WpfTestHost.Run(() => AssertDefaults(UrbanThemeMode.Dark));
      [TestMethod]
      public void DefaultsResolveToTokensInLight() => WpfTestHost.Run(() => AssertDefaults(UrbanThemeMode.Light));
      [TestMethod]
      public void DefaultsResolveToTokensInHighContrast() => WpfTestHost.Run(() => AssertDefaults(UrbanThemeMode.HighContrast));
      [TestMethod]
      public void DefaultsResolveToTokensInGlass() => WpfTestHost.Run(() => AssertDefaults(UrbanThemeMode.Glass));
      [TestMethod]
      public void CustomBrushesApplyAndClearBackToTokens()
      {
         WpfTestHost.Run(() =>
         {
            UrbanExpander expander = Create();
            Border frame = Inner<Border>(expander, "HeaderFill");
            Path chevron = Inner<Path>(expander, "Chevron");
            Border host = Part<Border>(expander, UrbanExpander.ExpandHostPart);
            var outer = (Border)VisualTreeHelper.GetChild(expander, 0);
            Brush header = Brushes.Crimson, arrow = Brushes.Gold, content = Brushes.Teal, border = Brushes.Purple;
            expander.HeaderBackground = header;
            expander.ArrowBrush = arrow;
            expander.ContentBackground = content;
            expander.BorderBrush = border;
            expander.CornerRadius = new CornerRadius(9);
            expander.HeaderPadding = new Thickness(3);
            expander.ContentPadding = new Thickness(5);
            Assert.AreSame(header, frame.Background);
            Assert.AreSame(arrow, chevron.Stroke);
            Assert.AreSame(content, host.Background);
            Assert.AreSame(border, outer.BorderBrush);
            Assert.AreEqual(new CornerRadius(9), outer.CornerRadius);
            Assert.AreEqual(new CornerRadius(9), frame.CornerRadius);
            Assert.AreEqual(new Thickness(3), Inner<Border>(expander, "Frame").Padding);
            Assert.AreEqual(new Thickness(5), host.Padding);
            expander.ClearValue(UrbanExpander.ArrowBrushProperty);
            expander.ClearValue(UrbanExpander.BorderBrushProperty);
            expander.ClearValue(UrbanExpander.HeaderBackgroundProperty);
            Assert.AreSame(Resource<Brush>(UrbanResourceKeys.TextSecondaryBrush), chevron.Stroke);
            Assert.AreSame(Resource<Brush>(UrbanResourceKeys.ControlStrokeBrush), outer.BorderBrush);
            Assert.AreEqual(Colors.Transparent, ((SolidColorBrush)frame.Background).Color);
         });
      }
      [TestMethod]
      public void ExpandAndCollapseRaiseEventsAndShowTheHost()
      {
         WpfTestHost.Run(() =>
         {
            UrbanExpander expander = Create();
            Border host = Part<Border>(expander, UrbanExpander.ExpandHostPart);
            int expanded = 0, collapsed = 0;
            expander.Expanded += (s, e) => expanded++;
            expander.Collapsed += (s, e) => collapsed++;
            Assert.IsFalse(expander.IsExpanded);
            Assert.AreEqual(Visibility.Collapsed, host.Visibility);
            expander.IsExpanded = true;
            Assert.AreEqual(Visibility.Visible, host.Visibility);
            Assert.AreEqual(1, expanded);
            Assert.AreEqual(0, collapsed);
            expander.IsExpanded = false;
            Assert.AreEqual(Visibility.Collapsed, host.Visibility);
            Assert.AreEqual(1, expanded);
            Assert.AreEqual(1, collapsed);
         });
      }
      [TestMethod]
      public void AnimationOffChangesStateAtOnce()
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.AnimationsEnabled = false;
            UrbanExpander expander = Create();
            Window window = Show(expander);
            try
            {
               WaitFor(() => expander.IsLoaded, "the expander to load");
               Border host = Part<Border>(expander, UrbanExpander.ExpandHostPart);
               expander.IsExpanded = true;
               AssertSettled(expander, host, Visibility.Visible);
               expander.IsExpanded = false;
               AssertSettled(expander, host, Visibility.Collapsed);
               ThemeManager.AnimationsEnabled = true;
               expander.IsAnimated = false;
               expander.IsExpanded = true;
               AssertSettled(expander, host, Visibility.Visible);
               expander.IsExpanded = false;
               AssertSettled(expander, host, Visibility.Collapsed);
            }
            finally
            {
               window.Close();
            }
         });
      }
      private static void AssertSettled(UrbanExpander expander, Border host, Visibility expected)
      {
         Assert.IsFalse(expander.IsAnimating);
         Assert.IsTrue(double.IsNaN(host.Height), "Height is not cleared");
         Assert.IsTrue(double.IsNaN(host.Width), "Width is not cleared");
         Assert.AreEqual(expected, host.Visibility);
      }
      [TestMethod]
      public void AnimationOnEndsWithAutoSizeAndMatchingVisibility()
      {
         WpfTestHost.Run(() =>
         {
            ThemeManager.AnimationsEnabled = true;
            UrbanExpander expander = Create();
            expander.AnimationDuration = new Duration(TimeSpan.FromMilliseconds(60));
            Window window = Show(expander);
            try
            {
               WaitFor(() => expander.IsLoaded, "the expander to load");
               Border host = Part<Border>(expander, UrbanExpander.ExpandHostPart);
               expander.IsExpanded = true;
               Assert.IsTrue(expander.IsAnimating, "the expand animation did not start");
               Assert.AreEqual(Visibility.Visible, host.Visibility);
               WaitFor(() => !expander.IsAnimating, "the expand animation");
               AssertSettled(expander, host, Visibility.Visible);
               Assert.IsTrue(host.ActualHeight >= 60, "expanded height " + host.ActualHeight);
               expander.IsExpanded = false;
               Assert.IsTrue(expander.IsAnimating, "the collapse animation did not start");
               Assert.AreEqual(Visibility.Visible, host.Visibility);
               WaitFor(() => !expander.IsAnimating, "the collapse animation");
               AssertSettled(expander, host, Visibility.Collapsed);
            }
            finally
            {
               window.Close();
            }
         });
      }
      [TestMethod]
      public void ToggleKeysAndAutomation()
      {
         WpfTestHost.Run(() =>
         {
            UrbanExpander expander = Create();
            ToggleButton toggle = Toggle(expander);
            Assert.IsTrue(toggle.Focusable);
            Assert.IsTrue(toggle.IsTabStop);
            AutomationPeer peer = UIElementAutomationPeer.CreatePeerForElement(expander);
            Assert.IsInstanceOfType(peer, typeof(ExpanderAutomationPeer));
            var provider = (IExpandCollapseProvider)peer.GetPattern(PatternInterface.ExpandCollapse);
            provider.Expand();
            Assert.IsTrue(expander.IsExpanded);
            provider.Collapse();
            Assert.IsFalse(expander.IsExpanded);
            toggle.IsChecked = true;
            Assert.IsTrue(expander.IsExpanded);
         });
      }
      [TestMethod]
      public void ExpandDirectionMovesHeaderAndRotatesTheArrow()
      {
         WpfTestHost.Run(() =>
         {
            UrbanExpander expander = Create();
            ToggleButton toggle = Toggle(expander);
            Path chevron = Inner<Path>(expander, "Chevron");
            var expected = new[]
            {
               new { Direction = ExpandDirection.Down, Dock = Dock.Top, Angle = 0.0 },
               new { Direction = ExpandDirection.Up, Dock = Dock.Bottom, Angle = 180.0 },
               new { Direction = ExpandDirection.Left, Dock = Dock.Right, Angle = 90.0 },
               new { Direction = ExpandDirection.Right, Dock = Dock.Left, Angle = -90.0 }
            };
            foreach (var row in expected)
            {
               expander.ExpandDirection = row.Direction;
               WpfTestHost.Layout(expander, 300, 300);
               Assert.AreEqual(row.Dock, DockPanel.GetDock(toggle), row.Direction + " dock");
               Assert.AreEqual(row.Angle, (chevron.RenderTransform is RotateTransform rotation ? rotation.Angle : 0.0), row.Direction + " angle");
            }
            expander.ExpandDirection = ExpandDirection.Down;
            Assert.AreEqual(Dock.Right, DockPanel.GetDock(chevron));
            expander.ArrowPosition = ExpanderArrowPosition.Left;
            Assert.AreEqual(Dock.Left, DockPanel.GetDock(chevron));
         });
      }
      [TestMethod]
      public void StockStyleMatchesTheUrbanExpander()
      {
         WpfTestHost.Run(() =>
         {
            ThemeScope.Apply(UrbanThemeMode.Dark, ThemeTestSupport.DefaultAccent, () =>
            {
               UrbanExpander urban = Create();
               var stock = new StockExpander { Header = "Header", Content = new TextBlock { Text = "Body" }, Style = Resource<Style>("UrbanUI.Style.Expander") };
               PartAssert.Init(stock);
               WpfTestHost.Layout(stock, 300, 300);
               var urbanBorder = (Border)VisualTreeHelper.GetChild(urban, 0);
               var stockBorder = (Border)VisualTreeHelper.GetChild(stock, 0);
               Assert.AreSame(urbanBorder.BorderBrush, stockBorder.BorderBrush);
               Assert.AreSame(urbanBorder.Background, stockBorder.Background);
               Assert.AreEqual(urbanBorder.CornerRadius, stockBorder.CornerRadius);
               Assert.AreEqual(urbanBorder.BorderThickness, stockBorder.BorderThickness);
               Assert.AreEqual(Inner<Border>(urban, "Frame").Padding, Inner<Border>(stock, "Frame").Padding);
               Assert.AreEqual(((SolidColorBrush)Inner<Border>(urban, "HeaderFill").Background).Color, ((SolidColorBrush)Inner<Border>(stock, "HeaderFill").Background).Color);
               ExpanderAssist.SetHeaderBackground(stock, Brushes.Crimson);
               ExpanderAssist.SetArrowPosition(stock, ExpanderArrowPosition.Left);
               Assert.AreSame(Brushes.Crimson, Inner<Border>(stock, "HeaderFill").Background);
               Assert.AreEqual(Dock.Left, DockPanel.GetDock(Inner<Path>(stock, "Chevron")));
            });
         });
      }
      [TestMethod]
      public void HeaderFollowsForegroundUntilHeaderForegroundIsSet()
      {
         WpfTestHost.Run(() =>
         {
            var stock = new StockExpander { Header = "Header", Content = new TextBlock { Text = "Body" }, Style = Resource<Style>("UrbanUI.Style.Expander"), Foreground = Brushes.Crimson };
            PartAssert.Init(stock);
            WpfTestHost.Layout(stock, 300, 300);
            Assert.AreSame(Brushes.Crimson, Inner<System.Windows.Controls.ContentPresenter>(stock, "HeaderSite").GetValue(TextElement.ForegroundProperty));
            ExpanderAssist.SetHeaderForeground(stock, Brushes.SeaGreen);
            Assert.AreSame(Brushes.SeaGreen, Inner<System.Windows.Controls.ContentPresenter>(stock, "HeaderSite").GetValue(TextElement.ForegroundProperty));
            UrbanExpander urban = Create();
            urban.Foreground = Brushes.Crimson;
            Assert.AreSame(Brushes.Crimson, urban.HeaderForeground);
         });
      }
      [TestMethod]
      public void TemplateRendersWithAndWithoutAppResources()
      {
         string[] parts = { UrbanExpander.HeaderTogglePart, UrbanExpander.ExpandHostPart, "PART_ExpandSite" };
         WpfTestHost.Run(() => PartAssert.HasParts(new UrbanExpander { Header = "H", Content = "C" }, parts));
         WpfTestHost.RunWithoutAppResources(() => PartAssert.HasParts(new UrbanExpander { Header = "H", Content = "C", IsExpanded = true }, parts));
      }
      [TestMethod]
      public void HeaderTemplateShowsTheTemplateContent()
      {
         WpfTestHost.Run(() =>
         {
            var template = new DataTemplate();
            var text = new FrameworkElementFactory(typeof(TextBlock));
            text.SetBinding(TextBlock.TextProperty, new System.Windows.Data.Binding());
            text.SetValue(FrameworkElement.TagProperty, "templated");
            template.VisualTree = text;
            var expander = new UrbanExpander { Header = "From the template", HeaderTemplate = template, Content = "Body" };
            PartAssert.Init(expander);
            WpfTestHost.Layout(expander, 300, 300);
            TextBlock found = Find<TextBlock>(Toggle(expander), t => Equals(t.Tag, "templated"));
            Assert.IsNotNull(found);
            Assert.AreEqual("From the template", found.Text);
         });
      }
   }
}