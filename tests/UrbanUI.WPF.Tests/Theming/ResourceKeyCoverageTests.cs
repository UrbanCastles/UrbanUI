using System;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Tests.Infrastructure;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Tests.Theming
{
   [TestClass]
   public class ResourceKeyCoverageTests
   {
      private static Type ExpectedType(string key)
      {
         if (key.StartsWith("UrbanUI.Brush.")) return typeof(Brush);
         if (key.StartsWith("UrbanUI.Color.")) return typeof(Color);
         if (key.StartsWith("UrbanUI.CornerRadius.")) return typeof(CornerRadius);
         if (key.StartsWith("UrbanUI.Size.") || key.StartsWith("UrbanUI.FontSize.")) return typeof(double);
         if (key.StartsWith("UrbanUI.Thickness.")) return typeof(Thickness);
         if (key.StartsWith("UrbanUI.FontFamily.")) return typeof(FontFamily);
         if (key.StartsWith("UrbanUI.Duration.")) return typeof(Duration);
         if (key.StartsWith("UrbanUI.String.")) return typeof(string);
         if (key.StartsWith("UrbanUI.Style.") || key.StartsWith("UrbanUI.Text.")) return typeof(Style);
         throw new AssertFailedException("Unknown key prefix: " + key);
      }

      [TestMethod]
      public void EveryKeyResolvesWithItsDeclaredTypeInEveryPalette()
      {
         WpfTestHost.Run(() =>
         {
            FieldInfo[] fields = typeof(UrbanResourceKeys).GetFields(BindingFlags.Public | BindingFlags.Static);
            Assert.IsTrue(fields.Length > 100);
            foreach (string palette in ThemeTestSupport.Palettes)
            {
               ResourceDictionary dictionary = ThemeTestSupport.LoadPalette(palette);
               foreach (FieldInfo field in fields)
               {
                  Assert.IsTrue(field.IsLiteral, field.Name);
                  string key = (string)field.GetRawConstantValue();
                  object value = dictionary[key];
                  Assert.IsNotNull(value, palette + ": " + key);
                  Assert.IsInstanceOfType(value, ExpectedType(key), palette + ": " + key);
               }
            }
         });
      }

      [TestMethod]
      public void BrushAndColorKeysComeInPairs()
      {
         foreach (FieldInfo field in typeof(UrbanResourceKeys).GetFields(BindingFlags.Public | BindingFlags.Static))
         {
            string key = (string)field.GetRawConstantValue();
            if (key.StartsWith("UrbanUI.Brush."))
            {
               string twin = "UrbanUI.Color." + key.Substring("UrbanUI.Brush.".Length);
               Assert.IsNotNull(typeof(UrbanResourceKeys).GetField(field.Name.Replace("Brush", "Color")), twin);
            }
         }
      }
   }
}
