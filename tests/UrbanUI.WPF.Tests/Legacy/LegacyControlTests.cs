using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Themes;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Tools;

namespace UrbanUI.WPF.Tests.Legacy
{
   [TestClass]
   public class LegacyControlTests
   {
      [TestMethod]
      public void SlideUpGridPropertiesHaveDefaultsAndCoerceSpeed()
      {
         WpfTestHost.Run(() =>
         {
            var grid = new SlideUpGrid();
            Assert.AreEqual(SlideDirection.Up, grid.Direction);
            Assert.IsTrue(grid.OpacityOnSlide);
            Assert.AreEqual(350.0, grid.AnimationSpeed);

            grid.AnimationSpeed = -5;
            Assert.AreEqual(0.0, grid.AnimationSpeed);
            grid.AnimationSpeed = double.NaN;
            Assert.AreEqual(0.0, grid.AnimationSpeed);
            grid.AnimationSpeed = 120;
            Assert.AreEqual(120.0, grid.AnimationSpeed);
         });
      }

      [TestMethod]
      public void SlideUpGridComputesDistanceWithoutMainWindow()
      {
         WpfTestHost.Run(() =>
         {
            Assert.IsNull(Application.Current.MainWindow);
            var grid = new SlideUpGrid();
            Assert.AreEqual(40.0, grid.ComputeSlideDistance(true));
            Assert.AreEqual(40.0, grid.ComputeSlideDistance(false));

            WpfTestHost.Layout(grid, 300, 120);
            Assert.AreEqual(60.0, grid.ComputeSlideDistance(true));
            Assert.AreEqual(150.0, grid.ComputeSlideDistance(false));
         });
      }

      [TestMethod]
      public void SideBarMenuItemHandlesEmptyAndInvalidIcons()
      {
         WpfTestHost.Run(() =>
         {
            var item = new SideBarMenuItem { Text = "Home" };
            WpfTestHost.Layout(item, 120, 60);
            Assert.IsNull(item.iconControl.DataPath);

            item.IconPath = "M0,0 L10,10";
            Assert.IsNotNull(item.iconControl.DataPath);

            item.IconPath = "not a path !!";
            Assert.IsNull(item.iconControl.DataPath);

            item.IconPath = string.Empty;
            Assert.IsNull(item.iconControl.DataPath);
         });
      }

#pragma warning disable CS0618
      [TestMethod]
      public void SideBarMenuItemAliasesShareTheNewProperties()
      {
         Assert.AreSame(SideBarMenuItem.MouseHighlightColorProperty, SideBarMenuItem.MouseHightlightColorProperty);
         Assert.AreSame(SideBarMenuItem.IconHighlightColorProperty, SideBarMenuItem.IconHightlightColorProperty);
         Assert.AreSame(SideBarMenuItem.TextHighlightColorProperty, SideBarMenuItem.TextHightlightColorProperty);
         Assert.AreSame(SideBarMenuItem.FocusMarkerCornerRadiusProperty, SideBarMenuItem.FocusMarkerCorderRadiusProperty);
         Assert.AreSame(Controls.MenuItem.FocusMarkerCornerRadiusProperty, Controls.MenuItem.FocusMarkerCorderRadiusProperty);
      }

      [TestMethod]
      public void ObsoleteClrAliasesForwardToTheNewProperties()
      {
         WpfTestHost.Run(() =>
         {
            var item = new SideBarMenuItem();
            item.MouseHightlightColor = Brushes.Red;
            Assert.AreSame(Brushes.Red, item.MouseHighlightColor);
            item.IconHighlightColor = Brushes.Blue;
            Assert.AreSame(Brushes.Blue, item.IconHightlightColor);
            item.TextHightlightColor = Brushes.Green;
            Assert.AreSame(Brushes.Green, item.TextHighlightColor);
            item.FocusMarkerCorderRadius = new CornerRadius(9);
            Assert.AreEqual(new CornerRadius(9), item.FocusMarkerCornerRadius);

            var menuItem = new Controls.MenuItem();
            menuItem.FocusMarkerCorderRadius = new CornerRadius(7);
            Assert.AreEqual(new CornerRadius(7), menuItem.FocusMarkerCornerRadius);
         });
      }
#pragma warning restore CS0618

      [TestMethod]
      public void CardImageBackgroundDefaultsToTransparent()
      {
         WpfTestHost.Run(() =>
         {
            Assert.AreSame(Brushes.Transparent, new Card().ImageBackgroundColor);
         });
      }

      [TestMethod]
      public void MenuItemGrouperOnlyUnchecksItemsOfTheSameWindow()
      {
         WpfTestHost.Run(() =>
         {
            var first = new System.Windows.Window();
            var second = new System.Windows.Window();
            try
            {
               var a1 = NewGroupedItem();
               var a2 = NewGroupedItem();
               var b1 = NewGroupedItem();
               first.Content = new StackPanel { Children = { a1, a2 } };
               second.Content = new StackPanel { Children = { b1 } };
               new WindowInteropHelper(first).EnsureHandle();
               new WindowInteropHelper(second).EnsureHandle();

               b1.IsChecked = true;
               a2.IsChecked = true;
               a1.IsChecked = true;

               Assert.IsTrue(a1.IsChecked);
               Assert.IsFalse(a2.IsChecked);
               Assert.IsTrue(b1.IsChecked);
            }
            finally
            {
               first.Close();
               second.Close();
            }
         });
      }

      [TestMethod]
      public void MenuItemGrouperReleasesItemsOnUnloadAndRestoresOnLoad()
      {
         WpfTestHost.Run(() =>
         {
            var item = NewGroupedItem();
            Assert.IsTrue(MenuItemGrouper.ElementToGroupNames.ContainsKey(item));

            item.RaiseEvent(new RoutedEventArgs(FrameworkElement.UnloadedEvent));
            Assert.IsFalse(MenuItemGrouper.ElementToGroupNames.ContainsKey(item));

            item.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));
            Assert.IsTrue(MenuItemGrouper.ElementToGroupNames.ContainsKey(item));

            MenuItemGrouper.SetGroupName(item, string.Empty);
            Assert.IsFalse(MenuItemGrouper.ElementToGroupNames.ContainsKey(item));
         });
      }

      private static Controls.MenuItem NewGroupedItem()
      {
         var item = new Controls.MenuItem { IsCheckable = true };
         MenuItemGrouper.SetGroupName(item, "legacy-group");
         return item;
      }

      [TestMethod]
      public void HyperlinkLaunchesOnlyWebAndMailAddresses()
      {
         Uri uri;
         Assert.IsTrue(Hyperlink.TryGetLaunchUri("http://example.com/a", out uri));
         Assert.IsTrue(Hyperlink.TryGetLaunchUri("https://example.com", out uri));
         Assert.IsTrue(Hyperlink.TryGetLaunchUri("mailto:someone@example.com", out uri));
         Assert.IsFalse(Hyperlink.TryGetLaunchUri("file:///C:/Windows/notepad.exe", out uri));
         Assert.IsNull(uri);
         Assert.IsFalse(Hyperlink.TryGetLaunchUri("javascript:alert(1)", out uri));
         Assert.IsFalse(Hyperlink.TryGetLaunchUri("/relative/path", out uri));
         Assert.IsFalse(Hyperlink.TryGetLaunchUri(string.Empty, out uri));
         Assert.IsFalse(Hyperlink.TryGetLaunchUri(null, out uri));
      }

#pragma warning disable CS0618 // ThemesTool is deprecated but supported until 1.0
      [TestMethod]
      public void ThemesToolSkipsThemesWithoutKeyAndMatchesKeysIgnoringCase()
      {
         var tool = new ThemesTool();
         tool.LoadThemesFromJson("{\"themes\":[{\"Key\":\"Ocean\",\"Name\":\"Ocean\"},{\"Name\":\"No key\"},{\"Key\":\"\",\"Name\":\"Empty\"}]}");

         Assert.AreEqual(1, tool.GetThemes().Count);
         Assert.IsNotNull(tool.GetTheme("ocean"));
         Assert.IsNull(tool.GetTheme("missing"));

         tool.LoadThemesFromJson(string.Empty);
         Assert.AreEqual(0, tool.GetThemes().Count);
      }
#pragma warning restore CS0618

      [TestMethod]
      public void DefaultThemeBrushesAreFrozen()
      {
         Theme first = Defaults.getDefaultThemeSetups();
         Theme second = Defaults.getDefaultThemeSetups();
         Assert.AreNotSame(first, second);
         Assert.IsTrue(first.ThemeBackground.IsFrozen);
         Assert.IsTrue(first.MenuFocusMarkerColor.IsFrozen);
         Assert.IsTrue(first.DisabledForeground.IsFrozen);
      }
   }
}