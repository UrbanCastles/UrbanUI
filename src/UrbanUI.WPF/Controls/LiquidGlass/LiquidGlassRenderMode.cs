namespace UrbanUI.WPF.Controls
{
   /// <summary>How a <see cref="LiquidGlass"/> draws itself.</summary>
   internal enum LiquidGlassRenderMode
   {
      /// <summary>The backdrop with blur, the refraction shader, the tint and the rim.</summary>
      Full,
      /// <summary>The backdrop with blur, the tint and the rim. No shader.</summary>
      Frosted,
      /// <summary>The tint and the rim only. No backdrop.</summary>
      Flat,
      /// <summary>An opaque theme surface with a strong stroke.</summary>
      Solid
   }
   /// <summary>Picks the render mode from the system state, the source and the shader. The first matching rule wins.</summary>
   internal static class LiquidGlassModeResolver
   {
      /// <summary>The smallest width and height, in DIPs, that the glass draws a backdrop for.</summary>
      internal const double MinSide = 2;
      /// <summary>Gets whether a glass of this size is big enough to draw a backdrop.</summary>
      internal static bool HasArea(double width, double height)
      {
         return width >= MinSide && height >= MinSide;
      }
      internal static LiquidGlassRenderMode Resolve(bool highContrast, bool transparencyEnabled, bool softwareRendering,
                                                    bool sourceValid, bool hasArea, bool shaderAvailable,
                                                    double refractionDepth, double bezelWidth, double rimIntensity)
      {
         if (highContrast || !transparencyEnabled)
         {
            return LiquidGlassRenderMode.Solid;
         }
         if (softwareRendering || !sourceValid || !hasArea)
         {
            return LiquidGlassRenderMode.Flat;
         }
         bool noShaderWork = (refractionDepth == 0 || bezelWidth == 0) && rimIntensity == 0;
         if (!shaderAvailable || noShaderWork)
         {
            return LiquidGlassRenderMode.Frosted;
         }
         return LiquidGlassRenderMode.Full;
      }
   }
}
