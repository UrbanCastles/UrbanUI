using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Tools;
namespace UrbanUI.WPF.Tests.Tools
{
   [TestClass]
   public class MiniJsonTests
   {
      [TestMethod]
      public void ParsesEveryValueType()
      {
         var root = (Dictionary<string, object>)MiniJson.Parse("{\"s\":\"x\",\"n\":-1.5e1,\"t\":true,\"f\":false,\"z\":null,\"a\":[1,\"two\",[3]],\"o\":{\"k\":1}}");
         Assert.AreEqual("x", root["s"]);
         Assert.AreEqual(-15.0, root["n"]);
         Assert.AreEqual(true, root["t"]);
         Assert.AreEqual(false, root["f"]);
         Assert.IsNull(root["z"]);
         var list = (List<object>)root["a"];
         Assert.AreEqual(3, list.Count);
         Assert.AreEqual("two", list[1]);
         Assert.AreEqual(1.0, ((Dictionary<string, object>)root["o"])["k"]);
      }
      [TestMethod]
      public void PropertyNamesAreCaseInsensitiveAndLastDuplicateWins()
      {
         var root = (Dictionary<string, object>)MiniJson.Parse("{\"Key\":\"a\",\"key\":\"b\"}");
         Assert.AreEqual("b", MiniJson.GetString(root, "KEY"));
      }
      [TestMethod]
      public void AcceptsCommentsTrailingCommasAndUnicodeEscapes()
      {
         var root = (Dictionary<string, object>)MiniJson.Parse("// c\n{ /* b */ \"a\": [1, 2,], \"u\": \"\\u0041\\n\\\"\", }");
         Assert.AreEqual(2, ((List<object>)root["a"]).Count);
         Assert.AreEqual("A\n\"", root["u"]);
      }
      [TestMethod]
      public void NestingBeyondTheLimitThrows()
      {
         string deep = new string('[', 40) + new string(']', 40);
         Assert.ThrowsException<FormatException>(() => MiniJson.Parse(deep, 32));
         Assert.IsNotNull(MiniJson.Parse(deep, 64));
      }
      [TestMethod]
      public void MalformedInputThrowsWithPosition()
      {
         FormatException ex = Assert.ThrowsException<FormatException>(() => MiniJson.Parse("{\n  \"a\": \"open"));
         StringAssert.Contains(ex.Message, "line 2");
         ex = Assert.ThrowsException<FormatException>(() => MiniJson.Parse("{\"a\": \"bad \\q escape\"}"));
         StringAssert.Contains(ex.Message, "escape");
         Assert.ThrowsException<FormatException>(() => MiniJson.Parse("{\"a\": 1} extra"));
         Assert.ThrowsException<FormatException>(() => MiniJson.Parse("{\"a\" 1}"));
         Assert.ThrowsException<FormatException>(() => MiniJson.Parse("[1, 2"));
         Assert.ThrowsException<FormatException>(() => MiniJson.Parse("/* open"));
         Assert.ThrowsException<FormatException>(() => MiniJson.Parse("\"\\u12\""));
         Assert.ThrowsException<FormatException>(() => MiniJson.Parse("nul"));
         Assert.ThrowsException<FormatException>(() => MiniJson.Parse(""));
      }
      [TestMethod]
      public void ParsesLargeInput()
      {
         var sb = new StringBuilder("[");
         for (int i = 0; i < 50000; i++)
         {
            sb.Append(i == 0 ? "" : ",").Append("{\"id\":").Append(i).Append(",\"name\":\"item").Append(i).Append("\"}");
         }
         sb.Append(']');
         var list = (List<object>)MiniJson.Parse(sb.ToString());
         Assert.AreEqual(50000, list.Count);
      }
   }
}