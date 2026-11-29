using System.Windows;
using System.Windows.Markup;

[assembly: ThemeInfo(
    ResourceDictionaryLocation.None, //where theme specific resource dictionaries are located
                                     //(used if a resource is not found in the page,
                                     // or application resource dictionaries)
    ResourceDictionaryLocation.SourceAssembly //where the generic resource dictionary is located
                                              //(used if a resource is not found in the page,
                                              // app, or any theme specific resource dictionaries)
)]

[assembly: XmlnsDefinition("https://github.com/UrbanCastles/UrbanUI", "UrbanUI.WPF.Controls")]
[assembly: XmlnsDefinition("https://github.com/UrbanCastles/UrbanUI", "UrbanUI.WPF.Controls.Window")]
[assembly: XmlnsDefinition("https://github.com/UrbanCastles/UrbanUI", "UrbanUI.WPF.Themes")]
[assembly: XmlnsDefinition("https://github.com/UrbanCastles/UrbanUI", "UrbanUI.WPF.Converters")]
[assembly: XmlnsPrefix("https://github.com/UrbanCastles/UrbanUI", "urban")]
