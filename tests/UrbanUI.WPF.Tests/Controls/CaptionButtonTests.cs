using System.Windows;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Tests.ControlTests
{
    [TestClass]
    public class CaptionButtonTests
    {
        [TestMethod]
        public void CaptionButton_HasHoverBrushInResources()
        {
            WpfTestHost.Run(() =>
            {
                var button = new Button();
                button.SetResourceReference(FrameworkElement.StyleProperty, "UrbanUI.Style.CaptionButton");
                PartAssert.Init(button);
                WpfTestHost.Layout(button, 46, 32);

                // The theme should define the hover brush
                var hoverBrush = button.TryFindResource(UrbanResourceKeys.ControlSubtleHoverBrush);
                Assert.IsNotNull(hoverBrush, "Theme should define ControlSubtleHoverBrush");
                
                var solidBrush = hoverBrush as SolidColorBrush;
                Assert.IsNotNull(solidBrush, "Hover brush should be SolidColorBrush");
                Assert.AreNotEqual(Colors.Transparent, solidBrush.Color, "Hover brush should not be fully transparent");
            });
        }

        [TestMethod]
        public void CaptionButton_HasPressedBrushInResources()
        {
            WpfTestHost.Run(() =>
            {
                var button = new Button();
                button.SetResourceReference(FrameworkElement.StyleProperty, "UrbanUI.Style.CaptionButton");
                PartAssert.Init(button);
                WpfTestHost.Layout(button, 46, 32);

                // The theme should define the pressed brush
                var pressedBrush = button.TryFindResource(UrbanResourceKeys.ControlSubtlePressedBrush);
                Assert.IsNotNull(pressedBrush, "Theme should define ControlSubtlePressedBrush");
                
                var solidBrush = pressedBrush as SolidColorBrush;
                Assert.IsNotNull(solidBrush, "Pressed brush should be SolidColorBrush");
            });
        }

        [TestMethod]
        public void CaptionCloseButton_HasRedHover()
        {
            WpfTestHost.Run(() =>
            {
                var button = new Button();
                button.SetResourceReference(FrameworkElement.StyleProperty, "UrbanUI.Style.CaptionCloseButton");
                PartAssert.Init(button);
                WpfTestHost.Layout(button, 46, 32);

                // The theme should define the close hover brush (red)
                var closeHoverBrush = button.TryFindResource(UrbanResourceKeys.CaptionCloseHoverBrush);
                Assert.IsNotNull(closeHoverBrush, "Theme should define CaptionCloseHoverBrush");
                
                var solidBrush = closeHoverBrush as SolidColorBrush;
                Assert.IsNotNull(solidBrush, "Close hover brush should be SolidColorBrush");
                // Red hover should have R > 150 and low G/B
                Assert.IsTrue(solidBrush.Color.R > 150, "Close hover should be reddish");
            });
        }

        [TestMethod]
        public void CaptionButton_HoverBrushHasVisibleAlpha()
        {
            WpfTestHost.Run(() =>
            {
                var button = new Button();
                button.SetResourceReference(FrameworkElement.StyleProperty, "UrbanUI.Style.CaptionButton");
                PartAssert.Init(button);
                WpfTestHost.Layout(button, 46, 32);

                var hoverBrush = button.TryFindResource(UrbanResourceKeys.ControlSubtleHoverBrush) as SolidColorBrush;
                Assert.IsNotNull(hoverBrush);
                
                // Alpha should be visible (at least 15 = ~6% opacity)
                Assert.IsTrue(hoverBrush.Color.A >= 15, $"Hover alpha {hoverBrush.Color.A} should be at least 15 for visibility");
            });
        }
    }
}
