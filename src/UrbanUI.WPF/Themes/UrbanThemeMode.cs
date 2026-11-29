namespace UrbanUI.WPF.Themes
{
   /// <summary>
   /// Requested color mode of the UrbanUI palette.
   /// </summary>
   public enum UrbanThemeMode
   {
      /// <summary>Dark palette.</summary>
      Dark = 0,
      /// <summary>Light palette.</summary>
      Light = 1,
      /// <summary>Palette built from the Windows high contrast system colors.</summary>
      HighContrast = 2,
      /// <summary>Follow the Windows app mode and high contrast setting.</summary>
      System = 3,
      /// <summary>Dark palette with translucent surfaces, light dividers and outline controls, made for a glass <see cref="UrbanUI.WPF.Controls.UrbanWindow"/> (see <c>UrbanUI.Style.GlassWindow</c>).</summary>
      Glass = 4
   }
}
