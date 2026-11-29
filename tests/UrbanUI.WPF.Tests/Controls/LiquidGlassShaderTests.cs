using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
using UrbanUI.WPF.Tests.Infrastructure;
namespace UrbanUI.WPF.Tests.ControlTests
{
   [TestClass]
   public class LiquidGlassShaderTests
   {
      private static string RepositoryRoot([CallerFilePath] string path = "")
      {
         return Path.GetFullPath(Path.Combine(Path.GetDirectoryName(path), "..", "..", ".."));
      }
      private static byte[] EmbeddedBytes()
      {
         using (Stream stream = typeof(LiquidGlass).Assembly.GetManifestResourceStream(LiquidGlassEffect.ResourceName))
         {
            Assert.IsNotNull(stream, "The shader resource is not embedded.");
            using (var copy = new MemoryStream())
            {
               stream.CopyTo(copy);
               return copy.ToArray();
            }
         }
      }
      [TestMethod]
      public void ResourceIsEmbeddedUnderItsLogicalName()
      {
         Assert.AreEqual("UrbanUI.WPF.Shaders.LiquidGlass.ps", LiquidGlassEffect.ResourceName);
         CollectionAssert.Contains(typeof(LiquidGlass).Assembly.GetManifestResourceNames(), LiquidGlassEffect.ResourceName);
         Assert.IsTrue(EmbeddedBytes().Length > 0);
      }
      [TestMethod]
      public void BytecodeStartsWithThePs20Version()
      {
         byte[] bytes = EmbeddedBytes();
         Assert.AreEqual(0xFFFF0200u, BitConverter.ToUInt32(bytes, 0));
         Assert.AreEqual(0, bytes.Length % 4);
         Assert.IsTrue(LiquidGlassEffect.IsValidBytecode(bytes));
         Assert.IsFalse(LiquidGlassEffect.IsValidBytecode(new byte[] { 0x00, 0x03, 0xFF, 0xFF, 0, 0, 0, 0 }));
         Assert.IsFalse(LiquidGlassEffect.IsValidBytecode(new byte[] { 0x00, 0x02, 0xFF, 0xFF }));
      }
      [TestMethod]
      public void ShaderLoadsFrozenAndIsAvailable()
      {
         WpfTestHost.Run(() =>
         {
            Assert.IsNotNull(LiquidGlassEffect.Shader);
            Assert.IsTrue(LiquidGlassEffect.Shader.IsFrozen);
            Assert.IsTrue(LiquidGlassEffect.IsAvailable);
         });
      }
      [TestMethod]
      public void BytecodeWasBuiltFromTheCommittedSource()
      {
         string hlsl = Path.Combine(RepositoryRoot(), "src", "UrbanUI.WPF", "Controls", "LiquidGlass", "Shaders", "LiquidGlass.hlsl");
         string expected = File.ReadAllText(hlsl + ".sha256").Trim();
         string text = File.ReadAllText(hlsl).Replace("\r\n", "\n");
         string actual;
         using (SHA256 sha = SHA256.Create())
         {
            actual = BitConverter.ToString(sha.ComputeHash(new UTF8Encoding(false).GetBytes(text))).Replace("-", string.Empty).ToLowerInvariant();
         }
         Assert.AreEqual(64, expected.Length);
         Assert.AreEqual(expected, actual, "LiquidGlass.hlsl changed without a recompile. Run tools\\ShaderBuild.");
      }
   }
}
