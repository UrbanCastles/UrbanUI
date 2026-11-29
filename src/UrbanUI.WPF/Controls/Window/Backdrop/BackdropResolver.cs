using UrbanUI.WPF.Win32.Helper;
using UrbanUI.WPF.Win32.Interop.Values;
namespace UrbanUI.WPF.Controls.Window
{
   /// <summary>
   /// Maps a requested backdrop and the current environment to the ordered native steps that can realize it.
   /// </summary>
   internal static class BackdropResolver
   {
      internal const string HighContrastReason = "HighContrast";
      internal const string TransparencyDisabledReason = "TransparencyDisabled";
      internal const string AllowsTransparencyReason = "AllowsTransparency";
      internal const string MaterialRequiresWindows11Reason = "MaterialRequiresWindows11";
      internal const string BlurRequiresWindows10Reason = "BlurRequiresWindows10";

      private const double BlurTintOpacity = 0.6;

      internal static BackdropPlan Resolve(WindowBackdropType requested, BackdropEnvironment env)
      {
         if (requested == WindowBackdropType.None)
         {
            return new BackdropPlan(null, null);
         }
         if (env.HighContrast)
         {
            return new BackdropPlan(null, HighContrastReason);
         }
         if (!env.TransparencyEnabled)
         {
            return new BackdropPlan(null, TransparencyDisabledReason);
         }
         if (env.AllowsTransparency)
         {
            return new BackdropPlan(null, AllowsTransparencyReason);
         }
         if (requested == WindowBackdropType.Acrylic)
         {
            return ResolveAcrylic(env);
         }
         return ResolveMaterial(requested, env);
      }

      private static BackdropPlan ResolveAcrylic(BackdropEnvironment env)
      {
         var blur = new BackdropStep(BackdropMechanism.AccentBlur, InteropValues.ACCENT_ENABLE_BLURBEHIND, WindowBackdropType.Acrylic, BlurTintOpacity);
         if (OSVersionHelper.IsWin11_22H2OrGreater(env.OsVersion))
         {
            var system = new BackdropStep(BackdropMechanism.SystemBackdrop, InteropValues.DWMSBT_TRANSIENTWINDOW, WindowBackdropType.Acrylic, 0.0);
            return new BackdropPlan(new[] { system, blur }, null);
         }
         if (OSVersionHelper.IsWin10OrGreater(env.OsVersion))
         {
            return new BackdropPlan(new[] { blur }, null);
         }
         return new BackdropPlan(null, BlurRequiresWindows10Reason);
      }

      private static BackdropPlan ResolveMaterial(WindowBackdropType requested, BackdropEnvironment env)
      {
         bool isAuto = requested == WindowBackdropType.Auto;
         bool isTabbed = requested == WindowBackdropType.Tabbed;
         var legacy = new BackdropStep(BackdropMechanism.LegacyMica, 1, WindowBackdropType.Mica, 0.0);
         if (OSVersionHelper.IsWin11_22H2OrGreater(env.OsVersion))
         {
            var mica = new BackdropStep(BackdropMechanism.SystemBackdrop, InteropValues.DWMSBT_MAINWINDOW, WindowBackdropType.Mica, 0.0);
            if (isTabbed)
            {
               var tabbed = new BackdropStep(BackdropMechanism.SystemBackdrop, InteropValues.DWMSBT_TABBEDWINDOW, WindowBackdropType.Tabbed, 0.0);
               return new BackdropPlan(new[] { tabbed, mica, legacy }, null);
            }
            return new BackdropPlan(new[] { mica, legacy }, null);
         }
         if (OSVersionHelper.IsWin11OrGreater(env.OsVersion))
         {
            return new BackdropPlan(new[] { legacy }, isTabbed ? MaterialRequiresWindows11Reason : null);
         }
         return new BackdropPlan(null, isAuto ? null : MaterialRequiresWindows11Reason);
      }
   }
}