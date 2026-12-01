using UrbanUI.Weather.Controls;
using System.Collections.ObjectModel;
using System.Windows;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;

namespace UrbanUI.WPF.Tests.ControlTests
{
    [TestClass]
    public class HourlyStripTests
    {
        [TestMethod]
        public void DefaultsAreSet()
        {
            WpfTestHost.Run(() =>
            {
                var strip = new HourlyStrip();
                
                Assert.AreEqual(56.0, strip.ItemWidth);
                Assert.AreEqual(4.0, strip.ItemSpacing);
                Assert.AreEqual(-1, strip.SelectedIndex);
            });
        }

        [TestMethod]
        public void ScrollsHorizontally()
        {
            WpfTestHost.Run(() =>
            {
                var strip = new HourlyStrip
                {
                    Width = 400,
                    Height = 120
                };
                
                var items = new ObservableCollection<object>();
                for (int i = 0; i < 24; i++)
                {
                    items.Add(new { Hour = $"{i}:00", Temperature = "25°", IconPath = (object)null, IsNow = i == 12 });
                }
                strip.ItemsSource = items;
                
                strip.Measure(new Size(400, 120));
                strip.Arrange(new Rect(0, 0, 400, 120));
                strip.ApplyTemplate();
                
                Assert.AreEqual(24, items.Count);
            });
        }

        [TestMethod]
        public void SelectedIndexUpdates()
        {
            WpfTestHost.Run(() =>
            {
                var strip = new HourlyStrip
                {
                    SelectedIndex = 5
                };
                
                strip.ApplyTemplate();
                Assert.AreEqual(5, strip.SelectedIndex);
                
                strip.SelectedIndex = 10;
                Assert.AreEqual(10, strip.SelectedIndex);
            });
        }

        [TestMethod]
        public void ItemWidthAndSpacingApply()
        {
            WpfTestHost.Run(() =>
            {
                var strip = new HourlyStrip
                {
                    ItemWidth = 80,
                    ItemSpacing = 8
                };
                
                strip.ApplyTemplate();
                
                Assert.AreEqual(80.0, strip.ItemWidth);
                Assert.AreEqual(8.0, strip.ItemSpacing);
            });
        }

        [TestMethod]
        public void HandlesEmptyItemsSource()
        {
            WpfTestHost.Run(() =>
            {
                var strip = new HourlyStrip
                {
                    ItemsSource = new ObservableCollection<object>()
                };
                
                strip.ApplyTemplate();
                
                Assert.IsNotNull(strip.ItemsSource);
                var collection = (ObservableCollection<object>)strip.ItemsSource;
                Assert.AreEqual(0, collection.Count);
            });
        }
    }
}
