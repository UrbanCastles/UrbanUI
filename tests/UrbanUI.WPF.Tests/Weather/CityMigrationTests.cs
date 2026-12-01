using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.Weather.Models;

namespace UrbanUI.WPF.Tests.Weather
{
    /// <summary>
    /// Tests for migrating saved cities from before the Country/Admin1 fields were added.
    /// </summary>
    [TestClass]
    public class CityMigrationTests
    {
        [TestMethod]
        public void LegacyCity_WithoutCountryOrAdmin1_ShowsCoordinatesWithWarning()
        {
            // A city saved before Country/Admin1 were added
            var city = new CityInfo
            {
                Name = "Laguna",
                Latitude = 10.15,
                Longitude = -63.83,
                Country = null,
                Admin1 = null,
                NeedsRefresh = true
            };

            // Should show coordinates with warning indicator
            Assert.IsTrue(city.Subtitle.Contains("10.15"), "Subtitle should contain latitude");
            Assert.IsTrue(city.Subtitle.Contains("-63.83"), "Subtitle should contain longitude");
            Assert.IsTrue(city.Subtitle.StartsWith("⚠"), "Legacy city subtitle should start with warning indicator");
        }

        [TestMethod]
        public void ModernCity_WithCountryAndAdmin1_ShowsProperSubtitle()
        {
            var city = new CityInfo
            {
                Name = "Laguna",
                Latitude = 14.27,
                Longitude = 121.45,
                Country = "Philippines",
                Admin1 = "Calabarzon"
            };

            Assert.AreEqual("Calabarzon, Philippines", city.Subtitle);
            Assert.IsFalse(city.Subtitle.Contains("⚠"), "Modern city should not have warning indicator");
        }

        [TestMethod]
        public void City_WithOnlyCountry_ShowsCountry()
        {
            var city = new CityInfo
            {
                Name = "Tokyo",
                Latitude = 35.68,
                Longitude = 139.69,
                Country = "Japan",
                Admin1 = null
            };

            Assert.AreEqual("Japan", city.Subtitle);
        }

        [TestMethod]
        public void City_WithOnlyAdmin1_ShowsAdmin1()
        {
            var city = new CityInfo
            {
                Name = "Sacramento",
                Latitude = 38.58,
                Longitude = -121.49,
                Country = null,
                Admin1 = "California"
            };

            Assert.AreEqual("California", city.Subtitle);
        }

        [TestMethod]
        public void NeedsRefresh_IsNotSerialized()
        {
            var city = new CityInfo
            {
                Name = "Test",
                Latitude = 0,
                Longitude = 0,
                NeedsRefresh = true
            };

            var json = System.Text.Json.JsonSerializer.Serialize(city);

            Assert.IsFalse(json.Contains("NeedsRefresh"), "NeedsRefresh should be ignored during serialization");
        }

        [TestMethod]
        public void FullName_IncludesAllParts()
        {
            var city = new CityInfo
            {
                Name = "Laguna",
                Latitude = 14.27,
                Longitude = 121.45,
                Country = "Philippines",
                Admin1 = "Calabarzon"
            };

            Assert.AreEqual("Laguna, Calabarzon, Philippines", city.FullName);
        }
    }
}
