using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   public class GlassEnvironmentTests
   {
      [TestMethod]
      public void RegisteringTwiceSubscribesOnceAndUnregisteringTwiceUnsubscribes()
      {
         WpfTestHost.Run(() =>
         {
            var glass = new LiquidGlass();
            Assert.AreEqual(0, GlassEnvironment.RegisteredCount);
            Assert.IsFalse(GlassEnvironment.IsSubscribed);
            GlassEnvironment.Register(glass);
            GlassEnvironment.Register(glass);
            Assert.AreEqual(1, GlassEnvironment.RegisteredCount);
            Assert.IsTrue(GlassEnvironment.IsSubscribed);
            GlassEnvironment.Unregister(glass);
            GlassEnvironment.Unregister(glass);
            Assert.AreEqual(0, GlassEnvironment.RegisteredCount);
            Assert.IsFalse(GlassEnvironment.IsSubscribed);
         });
      }
      [TestMethod]
      public void SubscriptionLastsUntilTheLastGlassLeaves()
      {
         WpfTestHost.Run(() =>
         {
            var first = new LiquidGlass();
            var second = new LiquidGlass();
            GlassEnvironment.Register(first);
            GlassEnvironment.Register(second);
            Assert.AreEqual(2, GlassEnvironment.RegisteredCount);
            GlassEnvironment.Unregister(first);
            Assert.IsTrue(GlassEnvironment.IsSubscribed);
            GlassEnvironment.Unregister(second);
            Assert.IsFalse(GlassEnvironment.IsSubscribed);
            Assert.AreEqual(0, GlassEnvironment.RegisteredCount);
         });
      }
   }
}
