using System;
using UrbanUI.WPF.Controls;

namespace UrbanUI.WPF.Tests.Infrastructure
{
   /// <summary>
   /// Saves the three <see cref="GlassEnvironment"/> readers and replaces them with fixed answers, so glass tests do not depend on
   /// the machine. Call <see cref="Restore"/> in <c>[TestCleanup]</c>.
   /// </summary>
   internal sealed class GlassReaders
   {
      private readonly Func<bool> _highContrast;
      private readonly Func<bool> _transparency;
      private readonly Func<bool> _software;

      private GlassReaders()
      {
         _highContrast = GlassEnvironment.HighContrastReader;
         _transparency = GlassEnvironment.TransparencyReader;
         _software = GlassEnvironment.SoftwareRenderingReader;
      }

      /// <summary>Saves the readers, then forces high contrast off, transparency on and software rendering off unless told otherwise.</summary>
      internal static GlassReaders Force(bool highContrast = false, bool transparency = true, bool software = false)
      {
         var saved = new GlassReaders();
         GlassEnvironment.HighContrastReader = () => highContrast;
         GlassEnvironment.TransparencyReader = () => transparency;
         GlassEnvironment.SoftwareRenderingReader = () => software;
         return saved;
      }

      /// <summary>Puts the saved readers back.</summary>
      internal void Restore()
      {
         GlassEnvironment.HighContrastReader = _highContrast;
         GlassEnvironment.TransparencyReader = _transparency;
         GlassEnvironment.SoftwareRenderingReader = _software;
      }
   }
}
