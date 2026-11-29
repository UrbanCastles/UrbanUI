using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   public class MotionSmokeTests
   {
      [TestMethod]
      public void StateChangesWithMotionEnabledDoNotThrow()
      {
         WpfTestHost.Run(() =>
         {
            bool previous = UrbanUI.WPF.Themes.ThemeManager.AnimationsEnabled;
            UrbanUI.WPF.Themes.ThemeManager.AnimationsEnabled = true;
            try
            {
               var toggle = new ToggleSwitch();
               var ring = new ProgressRing();
               var skeleton = new Skeleton();
               var bar = new InfoBar();
               var host = new StackPanel();
               host.Children.Add(toggle);
               host.Children.Add(ring);
               host.Children.Add(skeleton);
               host.Children.Add(bar);
               WpfTestHost.Layout(host, 400, 300);
               toggle.IsChecked = true;
               toggle.IsChecked = false;
               ring.IsIndeterminate = false;
               ring.Value = 40;
               ring.IsIndeterminate = true;
               ring.IsActive = false;
               ring.IsActive = true;
               skeleton.IsActive = false;
               skeleton.IsActive = true;
               bar.IsOpen = false;
               bar.IsOpen = true;
               WpfTestHost.Layout(host, 400, 300);
            }
            finally
            {
               UrbanUI.WPF.Themes.ThemeManager.AnimationsEnabled = previous;
            }
         });
      }
   }
}
