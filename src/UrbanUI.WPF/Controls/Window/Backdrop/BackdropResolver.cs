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
      internal const string AcrylicBlurRequiresWindows10_1803Reason = "AcrylicBlurRequiresWindows10_1803";

      private const double BlurTintOpacity = 0.6;
      private const double AcrylicBlurTintOpacity = 0.5;
      private const double TransparentTintOpacity = 0.3;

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
         if (requested == WindowBackdropType.AcrylicBlur || requested == WindowBackdropType.Blur || requested == WindowBackdropType.Transparent)
         {
            return ResolveAccent(requested, env);
         }
         if (requested == WindowBackdropType.Acrylic)
         {
            return ResolveAcrylic(env);
         }
         return ResolveMaterial(requested, env);
      }

      private static BackdropPlan ResolveAccent(WindowBackdropType requested, BackdropEnvironment env)
      {
         if (!OSVersionHelper.IsWin10OrGreater(env.OsVersion))
         {
            return new BackdropPlan(null, BlurRequiresWindows10Reason);
         }
         var blur = new BackdropStep(BackdropMechanism.AccentBlur, InteropValues.ACCENT_ENABLE_BLURBEHIND, WindowBackdropType.Blur, BlurTintOpacity);
         switch (requested)
         {
            case WindowBackdropType.Blur:
               return new BackdropPlan(new[] { blur }, null);
            case WindowBackdropType.Transparent:
               var transparent = new BackdropStep(BackdropMechanism.AccentBlur, InteropValues.ACCENT_ENABLE_TRANSPARENTGRADIENT, WindowBackdropType.Transparent, TransparentTintOpacity,
                                                  InteropValues.ACCENT_FLAG_USE_GRADIENT_COLOR, 0u, null);
               return new BackdropPlan(new[] { transparent }, null);
            default:
               if (!OSVersionHelper.IsWin10_1803OrGreater(env.OsVersion))
               {
                  return new BackdropPlan(new[] { blur }, AcrylicBlurRequiresWindows10_1803Reason);
               }
               // Alpha 1/255 rather than 0: some builds draw a fully transparent acrylic gradient inconsistently.
               var acrylic = new BackdropStep(BackdropMechanism.AccentBlur, InteropValues.ACCENT_ENABLE_ACRYLICBLURBEHIND, WindowBackdropType.AcrylicBlur, AcrylicBlurTintOpacity,
                                              0, 0x01000000u, InteropValues.ACCENT_ENABLE_BLURBEHIND);
               return new BackdropPlan(new[] { acrylic, blur }, null);
         }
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