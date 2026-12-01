using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.Weather;
using UrbanUI.WPF.Tests.Infrastructure;

namespace UrbanUI.WPF.Tests.Weather
{
    [TestClass]
    public class WeatherAppTests
    {
        [TestMethod]
        public void MainWindowConstructsWithoutCrash()
        {
            WpfTestHost.Run(() =>
            {
                // The WpfTestHost already sets up the ControlsDictionary
                // Add the converter that App.xaml would add
                if (Application.Current?.Resources["BoolToVisibilityConverter"] == null)
                {
                    Application.Current.Resources.Add("BoolToVisibilityConverter", new BooleanToVisibilityConverter());
                }

                Window window = null;
                try
                {
                    window = new MainWindow();
                    Assert.IsNotNull(window, "MainWindow should construct successfully");
                    Assert.IsNotNull(window.Content, "MainWindow should have content");
                    Assert.IsTrue(window.MinWidth > 0, "MainWindow should have minimum width");
                    Assert.IsTrue(window.MinHeight > 0, "MainWindow should have minimum height");
                }
                catch (Exception ex)
                {
                    Assert.Fail($"MainWindow construction threw exception: {ex.Message}");
                }
                finally
                {
                    if (window != null)
                        WpfTestHost.CloseWindow(window);
                }
            });
        }
    }
}
