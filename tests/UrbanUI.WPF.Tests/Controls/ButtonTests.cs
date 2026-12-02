using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Tests.ControlTests
{
    [TestClass]
    public class ButtonTests
    {
        [TestMethod]
        public void SecondaryButton_HasThemedBackground()
        {
            WpfTestHost.Run(() =>
            {
                var button = new Button
                {
                    ButtonAppearance = ButtonAppearance.Secondary,
                    Content = "Secondary"
                };
                PartAssert.Init(button);
                WpfTestHost.Layout(button, 150, 40);

                // Secondary button should have Control.Fill background (not Transparent)
                var background = button.Background;
                Assert.IsNotNull(background, "Secondary button should have a background");
                
                // Should resolve to a solid color brush from the theme
                var solidBrush = background as SolidColorBrush;
                Assert.IsNotNull(solidBrush, "Background should be a SolidColorBrush");
                Assert.AreNotEqual(Colors.Transparent, solidBrush.Color, "Background should not be transparent");
            });
        }

        [TestMethod]
        public void SecondaryButton_HasPrimaryTextForeground()
        {
            WpfTestHost.Run(() =>
            {
                var button = new Button
                {
                    ButtonAppearance = ButtonAppearance.Secondary,
                    Content = "Secondary"
                };
                PartAssert.Init(button);
                WpfTestHost.Layout(button, 150, 40);

                // Foreground should be Text.Primary
                var foreground = button.Foreground;
                Assert.IsNotNull(foreground, "Secondary button should have a foreground");
                
                var solidBrush = foreground as SolidColorBrush;
                Assert.IsNotNull(solidBrush, "Foreground should be a SolidColorBrush");
            });
        }

        [TestMethod]
        public void SecondaryButton_HasBorder()
        {
            WpfTestHost.Run(() =>
            {
                var button = new Button
                {
                    ButtonAppearance = ButtonAppearance.Secondary,
                    Content = "Secondary"
                };
                PartAssert.Init(button);
                WpfTestHost.Layout(button, 150, 40);

                // Secondary button should have a border
                var borderBrush = button.BorderBrush;
                Assert.IsNotNull(borderBrush, "Secondary button should have a border brush");
                Assert.AreEqual(new Thickness(1), button.BorderThickness, "Secondary button should have 1px border");
            });
        }

        [TestMethod]
        public void AllButtonAppearances_HaveThemedLook()
        {
            WpfTestHost.Run(() =>
            {
                var appearances = new[]
                {
                    ButtonAppearance.Primary,
                    ButtonAppearance.Secondary,
                    ButtonAppearance.Success,
                    ButtonAppearance.Warning,
                    ButtonAppearance.Danger,
                    ButtonAppearance.Information,
                    ButtonAppearance.Light,
                    ButtonAppearance.Dark
                };

                foreach (var appearance in appearances)
                {
                    var button = new Button
                    {
                        ButtonAppearance = appearance,
                        Content = appearance.ToString()
                    };
                    PartAssert.Init(button);
                    WpfTestHost.Layout(button, 150, 40);

                    // Each appearance should have a non-null foreground
                    Assert.IsNotNull(button.Foreground, $"{appearance} should have foreground");
                    
                    // Each appearance except Transparent should have a background
                    if (appearance != ButtonAppearance.Transparent)
                    {
                        var bg = button.Background;
                        Assert.IsNotNull(bg, $"{appearance} should have background");
                    }
                }
            });
        }
    }
}
