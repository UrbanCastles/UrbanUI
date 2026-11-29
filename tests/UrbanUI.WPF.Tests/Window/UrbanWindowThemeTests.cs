using System;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Themes;
using ContentPresenter = System.Windows.Controls.ContentPresenter;
namespace UrbanUI.WPF.Tests.Windowing
{
   [TestClass]
   public class UrbanWindowThemeTests
   {
      private static readonly string[] AllParts =
      {
         "PART_minimizeButton", "PART_maximizeButton", "PART_restoreButton", "PART_closeButton",
         "PART_dragGrid", "PART_MainGridContainer", "PART_BackdropTint", "PART_TitleBarContent",
         "PART_windowIcon", "PART_windowTitle", "PART_ContentPresenter", "PART_WindowResizeGrip"
      };

      private static void WithWindow(UrbanWindow window, Action<UrbanWindow> body)
      {
         try
         {
            body(window);
         }
         finally
         {
            WpfTestHost.CloseWindow(window);
         }
      }

      private static T Part<T>(UrbanWindow window, string name) where T : class
      {
         return window.Template.FindName(name, window) as T;
      }

      [TestMethod]
      public void GradientBackgroundSurvivesSetThemeUI()
      {
         WpfTestHost.Run(() =>
         {
            var gradient = new LinearGradientBrush(Colors.Red, Colors.Blue, 90);
            WithWindow(new UrbanWindow { Background = gradient }, window =>
            {
               window.ApplyTemplate();
               window.SetThemeUI(Defaults.getDefaultThemeSetups());
               Assert.AreSame(gradient, window.Background);
            });
         });
      }

      [TestMethod]
      public void ThemeBackgroundIsAppliedWhenNotSetLocally()
      {
         WpfTestHost.Run(() =>
         {
            WithWindow(new UrbanWindow(), window =>
            {
               window.ApplyTemplate();
               Theme first = Defaults.getDefaultThemeSetups();
               window.SetThemeUI(first);
               Assert.AreSame(first.ThemeBackground, window.Background);
               Theme second = Defaults.getDefaultThemeSetups();
               second.ThemeBackground = new SolidColorBrush(Colors.DarkSlateBlue);
               window.SetThemeUI(second);
               Assert.AreSame(second.ThemeBackground, window.Background);
            });
         });
      }

      [TestMethod]
      public void TitleBarContentLandsInItsPresenter()
      {
         WpfTestHost.Run(() =>
         {
            var content = new TextBlock { Text = "Search" };
            WithWindow(new UrbanWindow { TitleBarContent = content }, window =>
            {
               window.ApplyTemplate();
               ContentPresenter presenter = Part<ContentPresenter>(window, "PART_TitleBarContent");
               Assert.IsNotNull(presenter);
               Assert.AreSame(content, presenter.Content);
            });
         });
      }

      [TestMethod]
      public void AllTemplatePartsExistAfterApplyTemplate()
      {
         WpfTestHost.Run(() =>
         {
            WithWindow(new UrbanWindow(), window =>
            {
               window.ApplyTemplate();
               foreach (string name in AllParts)
               {
                  Assert.IsNotNull(window.Template.FindName(name, window), "Missing template part " + name);
               }
            });
         });
      }

      [TestMethod]
      public void BackdropTintBindsToBackgroundAndActualOpacity()
      {
         WpfTestHost.Run(() =>
         {
            WithWindow(new UrbanWindow { Background = Brushes.DarkRed }, window =>
            {
               window.ApplyTemplate();
               Border tint = Part<Border>(window, "PART_BackdropTint");
               Assert.AreSame(Brushes.DarkRed, tint.Background);
               Assert.AreEqual(1.0, tint.Opacity);
               Assert.AreEqual(WindowBackdropType.None, window.ActualBackdrop);
               Assert.IsFalse(window.IsBackdropActive);
            });
         });
      }

      [TestMethod]
      [TestCategory("Hwnd")]
      public void CustomTemplateWithoutCaptionButtonsDoesNotThrowOnEnsureHandle()
      {
         WpfTestHost.Run(() =>
         {
            const string xaml = "<ControlTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" " +
                                "xmlns:u=\"https://github.com/UrbanCastles/UrbanUI\" TargetType=\"u:UrbanWindow\">" +
                                "<ContentPresenter/></ControlTemplate>";
            WithWindow(new UrbanWindow { Template = (ControlTemplate)XamlReader.Parse(xaml) }, window =>
            {
               window.ApplyTemplate();
               new WindowInteropHelper(window).EnsureHandle();
               Assert.IsNotNull(window.ChromeHelper);
            });
         });
      }
   }
}