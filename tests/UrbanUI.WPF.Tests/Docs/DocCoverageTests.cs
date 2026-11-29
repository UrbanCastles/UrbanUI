using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Input;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UrbanUI.WPF.Controls;
namespace UrbanUI.WPF.Tests.Docs
{
   /// <summary>
   /// Checks that the control READMEs cover the public API: every control folder has a README with the fixed sections, every
   /// exported type of <c>UrbanUI.WPF.Controls</c> and <c>UrbanUI.WPF.Controls.Window</c> has a <c>## TypeName</c> section that names
   /// each public property, event, command and enum value in backticks, and every <c>[Obsolete]</c> member is listed under
   /// "Obsolete aliases". New members without docs fail here.
   /// </summary>
   [TestClass]
   [TestCategory("Docs")]
   public class DocCoverageTests
   {
      private const string ObsoleteSection = "Obsolete aliases";
      private static readonly string[] Namespaces = { "UrbanUI.WPF.Controls", "UrbanUI.WPF.Controls.Window" };
      private static IEnumerable<Type> ExportedTypes()
      {
         return typeof(UrbanWindow).Assembly.GetExportedTypes().Where(t => Namespaces.Contains(t.Namespace)).OrderBy(t => t.Name, StringComparer.Ordinal);
      }
      private static IEnumerable<object[]> TypeRows => ExportedTypes().Select(t => new object[] { t.FullName });
      private static IEnumerable<object[]> FolderRows => DocMarkdown.ReadmeFolders().Select(d => new object[] { Path.GetFileName(d) });
      [DataTestMethod]
      [DynamicData(nameof(FolderRows))]
      public void ControlFolderHasAReadmeWithTheFixedSections(string folder)
      {
         string path = Path.Combine(DocMarkdown.ControlsFolder(), folder, "README.md");
         Assert.IsTrue(File.Exists(path), "Missing " + DocMarkdown.Relative(path));
         List<string> headings = DocMarkdown.Sections(File.ReadAllText(path)).Select(s => s.Key).ToList();
         var typeNames = new HashSet<string>(ExportedTypes().Select(t => t.Name), StringComparer.Ordinal);
         int position = -1;
         foreach (string section in DocMarkdown.ReadmeSections)
         {
            int found = headings.IndexOf(section);
            Assert.IsTrue(found >= 0, folder + "/README.md has no \"## " + section + "\" section.");
            Assert.IsTrue(found > position, folder + "/README.md: \"## " + section + "\" is out of order.");
            position = found;
         }
         int scenarios = headings.IndexOf("Scenarios");
         int tokens = headings.IndexOf("Theme tokens and restyling");
         for (int i = 0; i < headings.Count; i++)
         {
            if (DocMarkdown.ReadmeSections.Contains(headings[i]))
            {
               continue;
            }
            Assert.IsTrue(i > scenarios && i < tokens, folder + "/README.md: \"## " + headings[i] + "\" must sit between Scenarios and Theme tokens and restyling.");
            Assert.IsTrue(typeNames.Contains(headings[i]), folder + "/README.md: \"## " + headings[i] + "\" is not a public type of UrbanUI.WPF.Controls.");
         }
      }
      [DataTestMethod]
      [DynamicData(nameof(TypeRows))]
      public void ExportedTypeIsDocumented(string typeName)
      {
         Type type = typeof(UrbanWindow).Assembly.GetType(typeName, true);
         List<KeyValuePair<string, string>> matches = TypeSections(type.Name);
         Assert.AreEqual(1, matches.Count, "Expected exactly one \"## " + type.Name + "\" section in the control READMEs, found " + matches.Count
            + (matches.Count > 1 ? " (" + string.Join(", ", matches.Select(m => m.Key)) + ")" : string.Empty) + ".");
         string readme = matches[0].Key;
         string section = matches[0].Value;
         string obsolete = DocMarkdown.Sections(File.ReadAllText(DocMarkdown.Absolute(readme)))
            .Where(s => s.Key == ObsoleteSection).Select(s => s.Value).FirstOrDefault() ?? string.Empty;
         var missing = new List<string>();
         if (type.IsEnum)
         {
            missing.AddRange(Enum.GetNames(type).Where(name => !Mentions(section, name)));
         }
         else
         {
            foreach (MemberInfo member in DocumentedMembers(type))
            {
               bool isObsolete = member.GetCustomAttribute<ObsoleteAttribute>() != null;
               if (isObsolete)
               {
                  if (!Mentions(obsolete, member.Name) && !Mentions(obsolete, type.Name + "." + member.Name))
                  {
                     missing.Add(member.Name + " (obsolete, list it under \"" + ObsoleteSection + "\")");
                  }
               }
               else if (!Mentions(section, member.Name))
               {
                  missing.Add(member.Name);
               }
            }
         }
         Assert.AreEqual(0, missing.Count, readme + ", ## " + type.Name + ": not documented in backticks: " + string.Join(", ", missing));
      }
      /// <summary>Gets the public declared instance properties and events, the command properties and fields, and every obsolete public field.</summary>
      private static IEnumerable<MemberInfo> DocumentedMembers(Type type)
      {
         const BindingFlags instance = BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly;
         const BindingFlags statics = BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;
         foreach (PropertyInfo property in type.GetProperties(instance).Where(p => p.GetIndexParameters().Length == 0))
         {
            yield return property;
         }
         foreach (EventInfo e in type.GetEvents(instance))
         {
            yield return e;
         }
         foreach (PropertyInfo property in type.GetProperties(statics).Where(p => typeof(ICommand).IsAssignableFrom(p.PropertyType)))
         {
            yield return property;
         }
         foreach (FieldInfo field in type.GetFields(statics))
         {
            if (typeof(ICommand).IsAssignableFrom(field.FieldType) || field.GetCustomAttribute<ObsoleteAttribute>() != null)
            {
               yield return field;
            }
         }
      }
      private static List<KeyValuePair<string, string>> TypeSections(string typeName)
      {
         var found = new List<KeyValuePair<string, string>>();
         foreach (string readme in DocMarkdown.ControlReadmes())
         {
            foreach (KeyValuePair<string, string> section in DocMarkdown.Sections(File.ReadAllText(readme)))
            {
               if (section.Key == typeName)
               {
                  found.Add(new KeyValuePair<string, string>(DocMarkdown.Relative(readme), section.Value));
               }
            }
         }
         return found;
      }
      private static bool Mentions(string text, string name)
      {
         return text.Contains("`" + name + "`");
      }
   }
}
