using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Controls.Window;
using UrbanUI.WPF.Tests.Infrastructure;

namespace UrbanUI.WPF.Tests.Windowing
{
   [TestClass]
   public class WindowBackdropTypeTests
   {
      [TestMethod]
      public void NumericValuesAreStable()
      {
         Assert.AreEqual(0, (int)WindowBackdropType.Auto);
         Assert.AreEqual(1, (int)WindowBackdropType.None);
         Assert.AreEqual(2, (int)WindowBackdropType.Mica);
         Assert.AreEqual(3, (int)WindowBackdropType.Acrylic);
         Assert.AreEqual(4, (int)WindowBackdropType.Tabbed);
         Assert.AreEqual(5, (int)WindowBackdropType.AcrylicBlur);
         Assert.AreEqual(6, (int)WindowBackdropType.Blur);
         Assert.AreEqual(7, (int)WindowBackdropType.Transparent);
         Assert.AreEqual(8, Enum.GetValues(typeof(WindowBackdropType)).Length);
      }

      [DataTestMethod]
      [DataRow(5)]
      [DataRow(6)]
      [DataRow(7)]
      public void NewMaterialsAreDefined(int value)
      {
         Assert.IsTrue(Enum.IsDefined(typeof(WindowBackdropType), (WindowBackdropType)value));
      }

      [TestMethod]
      public void NewMaterialsCanBeSetAndTheNextValueIsRejected()
      {
         WpfTestHost.Run(() =>
         {
            var window = new UrbanWindow();
            try
            {
               window.Backdrop = WindowBackdropType.AcrylicBlur;
               window.Backdrop = WindowBackdropType.Blur;
               window.Backdrop = WindowBackdropType.Transparent;
               Assert.AreEqual(WindowBackdropType.Transparent, window.Backdrop);
               Assert.ThrowsException<ArgumentException>(() => window.Backdrop = (WindowBackdropType)8);
            }
            finally
            {
               WpfTestHost.CloseWindow(window);
            }
         });
      }
   }
}
