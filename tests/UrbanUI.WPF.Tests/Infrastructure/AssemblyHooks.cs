using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UrbanUI.WPF.Tests.Infrastructure
{
   [TestClass]
   public static class AssemblyHooks
   {
      [AssemblyCleanup]
      public static void Cleanup()
      {
         WpfTestHost.Shutdown();
      }
   }
}
