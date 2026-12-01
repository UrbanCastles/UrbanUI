using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.Theming
{
   [TestClass]
   public class NativeControlStylesTests
   {
      private static readonly string[] StyleKeys =
      {
         "UrbanUI.Style.CheckBox", "UrbanUI.Style.RadioButton", "UrbanUI.Style.ComboBox", "UrbanUI.Style.ComboBoxItem",
         "UrbanUI.Style.Slider", "UrbanUI.Style.ProgressBar", "UrbanUI.Style.ToolTip", "UrbanUI.Style.ListBox",
         "UrbanUI.Style.ListBoxItem", "UrbanUI.Style.Expander", "UrbanUI.Style.TextBox", "UrbanUI.Style.PasswordBox"
      };
      private static readonly Type[] StyledTypes =
      {
         typeof(CheckBox), typeof(RadioButton), typeof(ComboBox), typeof(ComboBoxItem), typeof(Slider), typeof(ProgressBar),
         typeof(ToolTip), typeof(ListBox), typeof(ListBoxItem), typeof(System.Windows.Controls.Expander), typeof(TextBox), typeof(PasswordBox)
      };
      private static FrameworkElement Create(Type type)
      {
         var element = (FrameworkElement)Activator.CreateInstance(type);
         if (element is ComboBox combo)
         {
            combo.Items.Add("One");
            combo.SelectedIndex = 0;
         }
         else if (element is ListBox list)
         {
            list.Items.Add("One");
         }
         else if (element is ContentControl content && !(element is ToolTip))
         {
            content.Content = "Sample";
         }
         return element;
      }
      [TestMethod]
      public void KeyedStylesResolveAndApplyTheirTemplate()
      {
         WpfTestHost.Run(() =>
         {
            for (int i = 0; i < StyleKeys.Length; i++)
            {
               var style = Application.Current.TryFindResource(StyleKeys[i]) as Style;
               Assert.IsNotNull(style, StyleKeys[i]);
               FrameworkElement element = Create(StyledTypes[i]);
               element.Style = style;
               WpfTestHost.Layout(element, 300, 60);
               Assert.IsNotNull(((Control)element).Template, StyleKeys[i]);
               Assert.IsTrue(System.Windows.Media.VisualTreeHelper.GetChildrenCount(element) > 0, StyleKeys[i] + " has no visual tree");
            }
         });
      }
      [TestMethod]
      public void TransparentRepeatButtonStyleResolves()
      {
         WpfTestHost.Run(() =>
         {
            var style = Application.Current.TryFindResource("UrbanUI.Style.RepeatButton.Transparent") as Style;
            Assert.IsNotNull(style);
            var button = new RepeatButton { Style = style };
            WpfTestHost.Layout(button, 100, 30);
            Assert.IsTrue(System.Windows.Media.VisualTreeHelper.GetChildrenCount(button) > 0);
         });
      }
      [TestMethod]
      public void ImplicitStylesExistOnlyWhenStyleNativeControlsIsTrue()
      {
         WpfTestHost.Run(() =>
         {
            var plain = new ControlsDictionary();
            var styled = new ControlsDictionary { StyleNativeControls = true };
            try
            {
               foreach (Type type in StyledTypes)
               {
                  Assert.IsFalse(plain.Contains(type), "default dictionary styles " + type.Name);
                  Assert.IsTrue(styled.Contains(type), "styled dictionary lacks " + type.Name);
                  Assert.IsInstanceOfType(styled[type], typeof(Style));
               }
               styled.StyleNativeControls = false;
               foreach (Type type in StyledTypes)
               {
                  Assert.IsFalse(styled.Contains(type), "turning the flag off keeps " + type.Name);
               }
            }
            finally
            {
               UrbanUI.WPF.Themes.ThemeManager.Unregister(plain);
               UrbanUI.WPF.Themes.ThemeManager.Unregister(styled);
            }
         });
      }
      [TestMethod]
      public void DefaultDictionaryLeavesStockCheckBoxUnstyled()
      {
         WpfTestHost.Run(() =>
         {
            foreach (ResourceDictionary merged in Application.Current.Resources.MergedDictionaries)
            {
               if (merged is ControlsDictionary dictionary)
               {
                  Assert.IsFalse(dictionary.Contains(typeof(CheckBox)));
               }
            }
            var box = new CheckBox { Content = "Plain" };
            box.BeginInit();
            box.EndInit();
            WpfTestHost.Layout(box, 300, 60);
            Assert.IsNull(box.Style);
            Assert.AreNotSame(Application.Current.TryFindResource("UrbanUI.Style.CheckBox"), box.Style);
         });
      }
   }
}
