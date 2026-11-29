namespace UrbanUI.WPF.Controls.Window
{
   /// <summary>The native technique used to draw a backdrop.</summary>
   internal enum BackdropMechanism
   {
      /// <summary>No backdrop is applied.</summary>
      None,

      /// <summary>DWMWA_SYSTEMBACKDROP_TYPE (Windows 11 22H2 and later).</summary>
      SystemBackdrop,

      /// <summary>DWMWA_MICA_EFFECT (Windows 11 21H2).</summary>
      LegacyMica,

      /// <summary>Accent policy: transparent gradient, blur-behind or acrylic blur-behind (Windows 10 and later).</summary>
      AccentBlur
   }
}