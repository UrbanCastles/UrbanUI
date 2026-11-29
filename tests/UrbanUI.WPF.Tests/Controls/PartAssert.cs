using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.ControlTests
{
   internal static class PartAssert
   {
      internal static T Init<T>(T control) where T : FrameworkElement
      {
         if (!control.IsInitialized)
         {
            control.BeginInit();
            control.EndInit();
         }
         return control;
      }
      internal static void HasParts(Control control, params string[] names)
      {
         Init(control);
         WpfTestHost.Layout(control, 400, 300);
         Assert.IsNotNull(control.Template);
         foreach (string name in names)
         {
            Assert.IsNotNull(control.Template.FindName(name, control), "missing " + name);
         }
         Assert.IsTrue(VisualTreeHelper.GetChildrenCount(control) > 0);
      }
   }
}
