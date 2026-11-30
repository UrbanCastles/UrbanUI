using System.Windows;
using System.Windows.Controls;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.ControlTests
{
   /// <summary>The title bar tab strip shares its width between the tabs, then scrolls, and keeps room for the add button.</summary>
   [TestClass]
   public class TabStripPanelTests
   {
      private sealed class Strip
      {
         internal TabStripPanel Panel;
         internal Border Add;
         internal DockPanel Host;
      }
      private static Strip Create(int tabs, double reserve = 40)
      {
         var panel = new TabStripPanel { TrailingReserve = reserve };
         for (int i = 0; i < tabs; i++)
         {
            panel.Children.Add(new Border { Height = 30 });
         }
         var add = new Border { Width = 32, Height = 28 };
         var host = new DockPanel { LastChildFill = false };
         DockPanel.SetDock(panel, Dock.Left);
         DockPanel.SetDock(add, Dock.Left);
         host.Children.Add(panel);
         host.Children.Add(add);
         return new Strip { Panel = panel, Add = add, Host = host };
      }
      private static double Left(FrameworkElement element, FrameworkElement root)
      {
         return element.TranslatePoint(new Point(0, 0), root).X;
      }
      [TestMethod]
      public void RoomyStripUsesTheMaximumWidth()
      {
         WpfTestHost.Run(() =>
         {
            Strip strip = Create(3);
            using (TestWindow.Show(strip.Host, 1000, 40))
            {
               Assert.AreEqual(240.0, strip.Panel.TabWidth);
               Assert.AreEqual(720.0, strip.Panel.DesiredSize.Width, 0.5);
               Assert.IsFalse(strip.Panel.IsOverflowing);
               Assert.AreEqual(720.0, Left(strip.Add, strip.Host), 0.5);
               Assert.AreEqual(240.0, ((Border)strip.Panel.Children[0]).ActualWidth, 0.5);
            }
         });
      }
      [TestMethod]
      public void StripShrinksEvenly()
      {
         WpfTestHost.Run(() =>
         {
            Strip strip = Create(6);
            using (TestWindow.Show(strip.Host, 840, 40))
            {
               Assert.AreEqual(800.0 / 6, strip.Panel.TabWidth, 0.01);
               Assert.AreEqual(800.0, strip.Panel.DesiredSize.Width, 0.5);
               Assert.IsFalse(strip.Panel.IsOverflowing);
            }
         });
      }
      [TestMethod]
      public void StripStopsAtTheMinimumAndScrolls()
      {
         WpfTestHost.Run(() =>
         {
            Strip strip = Create(20);
            using (TestWindow.Show(strip.Host, 840, 40))
            {
               Assert.AreEqual(72.0, strip.Panel.TabWidth);
               Assert.AreEqual(1440.0, strip.Panel.ExtentWidth);
               Assert.IsTrue(strip.Panel.IsOverflowing);
               Assert.AreEqual(0.0, strip.Panel.HorizontalOffset);
               var last = (Border)strip.Panel.Children[19];
               strip.Panel.ScrollIntoView(last);
               strip.Host.UpdateLayout();
               Assert.AreEqual(640.0, strip.Panel.HorizontalOffset, 0.5);
               Assert.AreEqual(800.0, Left(last, strip.Panel) + 72, 0.5);
            }
         });
      }
      [TestMethod]
      public void ScrollByClamps()
      {
         WpfTestHost.Run(() =>
         {
            Strip strip = Create(20);
            using (TestWindow.Show(strip.Host, 840, 40))
            {
               strip.Panel.ScrollBy(-1000);
               Assert.AreEqual(0.0, strip.Panel.HorizontalOffset);
               strip.Panel.ScrollBy(10000);
               Assert.AreEqual(640.0, strip.Panel.HorizontalOffset, 0.5);
            }
         });
      }
      [TestMethod]
      public void RemovingChildrenClampsTheOffset()
      {
         WpfTestHost.Run(() =>
         {
            Strip strip = Create(20);
            using (TestWindow.Show(strip.Host, 840, 40))
            {
               strip.Panel.ScrollBy(10000);
               strip.Panel.Children.RemoveRange(10, 10);
               strip.Host.UpdateLayout();
               Assert.AreEqual(80.0, strip.Panel.TabWidth, 0.01);
               Assert.AreEqual(0.0, strip.Panel.HorizontalOffset);
            }
         });
      }
      [TestMethod]
      public void CollapsedChildrenTakeNoSpace()
      {
         WpfTestHost.Run(() =>
         {
            Strip strip = Create(4);
            strip.Panel.Children[1].Visibility = Visibility.Collapsed;
            using (TestWindow.Show(strip.Host, 1000, 40))
            {
               Assert.AreEqual(720.0, strip.Panel.ExtentWidth);
               Assert.AreEqual(240.0, Left((Border)strip.Panel.Children[2], strip.Panel), 0.5);
            }
         });
      }
      [TestMethod]
      public void UnboundedWidthUsesTheMaximum()
      {
         WpfTestHost.Run(() =>
         {
            Strip strip = Create(5);
            strip.Panel.Measure(new Size(double.PositiveInfinity, 40));
            Assert.AreEqual(5 * 240.0, strip.Panel.DesiredSize.Width);
         });
      }
      [TestMethod]
      public void WheelScrollsOnlyWhileOverflowing()
      {
         WpfTestHost.Run(() =>
         {
            Strip roomy = Create(3);
            using (TestWindow.Show(roomy.Host, 1000, 40))
            {
               Assert.IsFalse(roomy.Panel.ScrollByWheel(-120));
               Assert.AreEqual(0.0, roomy.Panel.HorizontalOffset);
            }
            Strip crowded = Create(20);
            using (TestWindow.Show(crowded.Host, 840, 40))
            {
               Assert.IsTrue(crowded.Panel.ScrollByWheel(-120));
               Assert.AreEqual(72.0, crowded.Panel.HorizontalOffset, 0.01);
               Assert.IsTrue(crowded.Panel.ScrollByWheel(120));
               Assert.AreEqual(0.0, crowded.Panel.HorizontalOffset, 0.01);
            }
         });
      }
   }
}
