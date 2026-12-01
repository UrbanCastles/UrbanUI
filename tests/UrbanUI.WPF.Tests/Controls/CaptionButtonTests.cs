using System.Windows;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Window;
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

        [TestMethod]
        public void CaptionButton_ManualHoverModeWorks()
        {
            WpfTestHost.Run(() =>
            {
                var button = new Button();
                button.SetResourceReference(FrameworkElement.StyleProperty, "UrbanUI.Style.CaptionButton");
                PartAssert.Init(button);
                WpfTestHost.Layout(button, 46, 32);
                
                // Set up hover brush in button's local Resources (as UrbanWindow does)
                var hoverBrush = new SolidColorBrush(Color.FromArgb(0x33, 0xFF, 0xFF, 0xFF));
                hoverBrush.Freeze();
                button.Resources[UrbanResourceKeys.ControlSubtleHoverBrush] = hoverBrush;
                
                // Enable caption button mode
                button.EnableCaptionButtonMode();
                
                // Simulate mouse enter by raising the event
                var enterArgs = new System.Windows.Input.MouseEventArgs(System.Windows.Input.Mouse.PrimaryDevice, 0);
                enterArgs.RoutedEvent = System.Windows.Input.Mouse.MouseEnterEvent;
                button.RaiseEvent(enterArgs);
                
                // Check that the border background changed
                var border = button.Template.FindName("PART_mainBorder", button) as System.Windows.Controls.Border;
                Assert.IsNotNull(border, "Button should have PART_mainBorder");
                Assert.AreEqual(hoverBrush, border.Background, "Border should have hover brush after mouse enter");
            });
        }

        [TestMethod]
        public void CaptionButton_ManualPressedModeWorks()
        {
            WpfTestHost.Run(() =>
            {
                var button = new Button();
                button.SetResourceReference(FrameworkElement.StyleProperty, "UrbanUI.Style.CaptionButton");
                PartAssert.Init(button);
                WpfTestHost.Layout(button, 46, 32);
                
                // Set up pressed brush in button's local Resources
                var pressedBrush = new SolidColorBrush(Color.FromArgb(0x26, 0xFF, 0xFF, 0xFF));
                pressedBrush.Freeze();
                button.Resources[UrbanResourceKeys.ControlSubtlePressedBrush] = pressedBrush;
                
                // Enable caption button mode
                button.EnableCaptionButtonMode();
                
                // Simulate mouse enter first
                var enterArgs = new System.Windows.Input.MouseEventArgs(System.Windows.Input.Mouse.PrimaryDevice, 0);
                enterArgs.RoutedEvent = System.Windows.Input.Mouse.MouseEnterEvent;
                button.RaiseEvent(enterArgs);
                
                // Simulate mouse down
                var downArgs = new System.Windows.Input.MouseButtonEventArgs(System.Windows.Input.Mouse.PrimaryDevice, 0, System.Windows.Input.MouseButton.Left);
                downArgs.RoutedEvent = System.Windows.UIElement.PreviewMouseLeftButtonDownEvent;
                button.RaiseEvent(downArgs);
                
                // Check that the border background changed to pressed
                var border = button.Template.FindName("PART_mainBorder", button) as System.Windows.Controls.Border;
                Assert.IsNotNull(border, "Button should have PART_mainBorder");
                Assert.AreEqual(pressedBrush, border.Background, "Border should have pressed brush after mouse down");
            });
        }

        [TestMethod]
        public void CaptionButton_MouseLeaveRestoresBackground()
        {
            WpfTestHost.Run(() =>
            {
                var button = new Button();
                button.SetResourceReference(FrameworkElement.StyleProperty, "UrbanUI.Style.CaptionButton");
                PartAssert.Init(button);
                WpfTestHost.Layout(button, 46, 32);
                
                var hoverBrush = new SolidColorBrush(Color.FromArgb(0x33, 0xFF, 0xFF, 0xFF));
                hoverBrush.Freeze();
                button.Resources[UrbanResourceKeys.ControlSubtleHoverBrush] = hoverBrush;
                button.EnableCaptionButtonMode();
                
                var originalBackground = button.Background;
                
                // Enter
                var enterArgs = new System.Windows.Input.MouseEventArgs(System.Windows.Input.Mouse.PrimaryDevice, 0);
                enterArgs.RoutedEvent = System.Windows.Input.Mouse.MouseEnterEvent;
                button.RaiseEvent(enterArgs);
                
                // Leave
                var leaveArgs = new System.Windows.Input.MouseEventArgs(System.Windows.Input.Mouse.PrimaryDevice, 0);
                leaveArgs.RoutedEvent = System.Windows.Input.Mouse.MouseLeaveEvent;
                button.RaiseEvent(leaveArgs);
                
                var border = button.Template.FindName("PART_mainBorder", button) as System.Windows.Controls.Border;
                Assert.AreEqual(originalBackground, border.Background, "Border should restore original background after mouse leave");
            });
        }

        [TestMethod]
        public void UrbanWindow_StandardTitleBar_CaptionButtonsHaveHoverBrush()
        {
            WpfTestHost.Run(() =>
            {
                var window = new UrbanWindow { TitleBarStyle = WindowTitleBarStyle.Standard };
                window.ApplyTemplate();
                
                var minimizeButton = window.minimizeButton;
                Assert.IsNotNull(minimizeButton, "Window should have minimize button");
                
                // After ApplyThemeCaptionColors, the button should have hover brush in Resources
                var hoverBrush = minimizeButton.TryFindResource(UrbanResourceKeys.ControlSubtleHoverBrush) as SolidColorBrush;
                Assert.IsNotNull(hoverBrush, "Minimize button should have hover brush");
                Assert.AreNotEqual(Colors.Transparent, hoverBrush.Color, "Hover brush should not be transparent");
                
                window.Close();
            });
        }

        [TestMethod]
        public void UrbanWindow_ImmersiveTitleBar_CaptionButtonsHaveHoverBrush()
        {
            WpfTestHost.Run(() =>
            {
                var window = new UrbanWindow 
                { 
                    TitleBarStyle = WindowTitleBarStyle.Immersive,
                    Background = new SolidColorBrush(Color.FromRgb(0x20, 0x20, 0x20))
                };
                window.ApplyTemplate();
                
                var minimizeButton = window.minimizeButton;
                Assert.IsNotNull(minimizeButton, "Window should have minimize button");
                
                var hoverBrush = minimizeButton.TryFindResource(UrbanResourceKeys.ControlSubtleHoverBrush) as SolidColorBrush;
                Assert.IsNotNull(hoverBrush, "Minimize button should have hover brush in Immersive style");
                Assert.AreNotEqual(Colors.Transparent, hoverBrush.Color, "Hover brush should not be transparent");
                
                window.Close();
            });
        }

        [TestMethod]
        public void UrbanWindow_TabsTitleBar_CaptionButtonsHaveHoverBrush()
        {
            WpfTestHost.Run(() =>
            {
                var window = new UrbanWindow { TitleBarStyle = WindowTitleBarStyle.Tabs };
                window.ApplyTemplate();
                
                var minimizeButton = window.minimizeButton;
                Assert.IsNotNull(minimizeButton, "Window should have minimize button");
                
                var hoverBrush = minimizeButton.TryFindResource(UrbanResourceKeys.ControlSubtleHoverBrush) as SolidColorBrush;
                Assert.IsNotNull(hoverBrush, "Minimize button should have hover brush in Tabs style");
                Assert.AreNotEqual(Colors.Transparent, hoverBrush.Color, "Hover brush should not be transparent");
                
                window.Close();
            });
        }

        [TestMethod]
        public void UrbanWindow_CloseButton_HasRedHover()
        {
            WpfTestHost.Run(() =>
            {
                var window = new UrbanWindow();
                window.ApplyTemplate();
                
                var closeButton = window.closeButton;
                Assert.IsNotNull(closeButton, "Window should have close button");
                
                var hoverBrush = closeButton.TryFindResource(UrbanResourceKeys.ControlSubtleHoverBrush) as SolidColorBrush;
                Assert.IsNotNull(hoverBrush, "Close button should have hover brush");
                // Close button's hover should be reddish
                Assert.IsTrue(hoverBrush.Color.R > 150, $"Close hover R={hoverBrush.Color.R} should be reddish (R > 150)");
                
                window.Close();
            });
        }

        [TestMethod]
        public void UrbanWindow_CaptionButtonsHaveCaptionButtonModeEnabled()
        {
            WpfTestHost.Run(() =>
            {
                var window = new UrbanWindow();
                window.ApplyTemplate();
                
                // Test that manual hover mode works by simulating mouse enter
                var minimizeButton = window.minimizeButton;
                Assert.IsNotNull(minimizeButton, "Window should have minimize button");
                WpfTestHost.Layout(minimizeButton, 46, 32);
                
                var hoverBrush = minimizeButton.TryFindResource(UrbanResourceKeys.ControlSubtleHoverBrush) as SolidColorBrush;
                Assert.IsNotNull(hoverBrush, "Button should have hover brush");
                
                // Simulate mouse enter
                var enterArgs = new System.Windows.Input.MouseEventArgs(System.Windows.Input.Mouse.PrimaryDevice, 0);
                enterArgs.RoutedEvent = System.Windows.Input.Mouse.MouseEnterEvent;
                minimizeButton.RaiseEvent(enterArgs);
                
                var border = minimizeButton.Template.FindName("PART_mainBorder", minimizeButton) as System.Windows.Controls.Border;
                Assert.IsNotNull(border, "Button should have PART_mainBorder");
                Assert.AreEqual(hoverBrush, border.Background, "Border should show hover brush when mouse enters");
                
                window.Close();
            });
        }
    }
}
