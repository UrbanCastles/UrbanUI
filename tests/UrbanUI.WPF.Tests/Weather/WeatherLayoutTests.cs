using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.Weather;
using UrbanUI.WPF.Tests.Infrastructure;

namespace UrbanUI.WPF.Tests.Weather
{
    [TestClass]
    public class WeatherLayoutTests
    {
        private static void EnsureConverters()
        {
            if (Application.Current?.Resources["BoolToVisibilityConverter"] == null)
            {
                Application.Current?.Resources.Add("BoolToVisibilityConverter", new BooleanToVisibilityConverter());
            }
        }

        [TestMethod]
        public void WideLayout()
        {
            WpfTestHost.Run(() =>
            {
                EnsureConverters();
                var window = new MainWindow { Width = 1200, Height = 800 };
                try
                {
                    var rootGrid = window.Content as Grid;
                    Assert.IsNotNull(rootGrid, "MainWindow content should be a Grid");
                    
                    WpfTestHost.Layout(rootGrid, 1200, 800);
                    
                    Assert.AreEqual(1200, rootGrid.ActualWidth, 0.1);
                    Assert.AreEqual(800, rootGrid.ActualHeight, 0.1);
                    
                    // In wide layout, cities panel should be visible
                    // Just verify we don't have overflow/clipping issues
                    Assert.IsTrue(rootGrid.ActualWidth >= window.MinWidth);
                    Assert.IsTrue(rootGrid.ActualHeight >= window.MinHeight);
                }
                finally
                {
                    WpfTestHost.CloseWindow(window);
                }
            });
        }

        [TestMethod]
        public void MediumLayout()
        {
            WpfTestHost.Run(() =>
            {
                EnsureConverters();
                var window = new MainWindow { Width = 800, Height = 600 };
                try
                {
                    var rootGrid = window.Content as Grid;
                    Assert.IsNotNull(rootGrid, "MainWindow content should be a Grid");
                    
                    WpfTestHost.Layout(rootGrid, 800, 600);
                    
                    Assert.AreEqual(800, rootGrid.ActualWidth, 0.1);
                    Assert.AreEqual(600, rootGrid.ActualHeight, 0.1);
                    
                    Assert.IsTrue(rootGrid.ActualWidth >= window.MinWidth);
                    Assert.IsTrue(rootGrid.ActualHeight >= window.MinHeight);
                }
                finally
                {
                    WpfTestHost.CloseWindow(window);
                }
            });
        }

        [TestMethod]
        public void NarrowLayout()
        {
            WpfTestHost.Run(() =>
            {
                EnsureConverters();
                var window = new MainWindow { Width = 450, Height = 700 };
                try
                {
                    var rootGrid = window.Content as Grid;
                    Assert.IsNotNull(rootGrid, "MainWindow content should be a Grid");
                    
                    WpfTestHost.Layout(rootGrid, 450, 700);
                    
                    Assert.AreEqual(450, rootGrid.ActualWidth, 0.5);
                    Assert.AreEqual(700, rootGrid.ActualHeight, 0.5);
                    
                    Assert.IsTrue(rootGrid.ActualWidth >= window.MinWidth);
                    Assert.IsTrue(rootGrid.ActualHeight >= window.MinHeight);
                }
                finally
                {
                    WpfTestHost.CloseWindow(window);
                }
            });
        }

        [TestMethod]
        public void MinimumSize()
        {
            WpfTestHost.Run(() =>
            {
                EnsureConverters();
                var window = new MainWindow { Width = 420, Height = 560 };
                try
                {
                    var rootGrid = window.Content as Grid;
                    Assert.IsNotNull(rootGrid, "MainWindow content should be a Grid");
                    
                    WpfTestHost.Layout(rootGrid, 420, 560);
                    
                    Assert.AreEqual(420, rootGrid.ActualWidth, 0.1);
                    Assert.AreEqual(560, rootGrid.ActualHeight, 0.1);
                    
                    // Verify minimum size is respected
                    Assert.IsTrue(rootGrid.ActualWidth >= window.MinWidth);
                    Assert.IsTrue(rootGrid.ActualHeight >= window.MinHeight);
                }
                finally
                {
                    WpfTestHost.CloseWindow(window);
                }
            });
        }
    }
}
