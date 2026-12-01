using System;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Win32.Interop.Values;
namespace UrbanUI.WPF.Controls.Window
{
   /// <summary>
   /// Applies a <see cref="BackdropPlan"/> to a window handle through <see cref="IDwmApi"/>.
   /// </summary>
   internal static class BackdropApplier
   {
      /// <summary>
      /// Resets the previously applied mechanism, then tries each step in order. The first step that succeeds wins.
      /// When every step fails the result is <see cref="WindowBackdropType.None"/>.
      /// </summary>
      /// <param name="hwnd">The window handle.</param>
      /// <param name="plan">The steps to try.</param>
      /// <param name="previous">The mechanism currently applied, reset before the new plan runs.</param>
      /// <param name="api">The native call surface.</param>
      /// <param name="logOwner">Instance used to log each failure once; null logs every failure.</param>
      internal static BackdropResult Apply(IntPtr hwnd, BackdropPlan plan, BackdropMechanism previous, IDwmApi api, object logOwner = null)
      {
         Release(hwnd, previous, api);
         if (plan != null)
         {
            foreach (BackdropStep step in plan.Steps)
            {
               if (TryStep(hwnd, step, api))
               {
                  return new BackdropResult(step.Result, step.Mechanism, step.AutoTintOpacity, step);
               }
               UrbanTrace.WarnOnce(logOwner, "Backdrop." + step.Mechanism + "." + step.Value, "Could not apply the " + step.Result + " backdrop using " + step.Mechanism + ".");
            }
         }
         return new BackdropResult(WindowBackdropType.None, BackdropMechanism.None, 1.0);
      }

      /// <summary>
      /// Swaps the accent state of an active step for the lighter one while the window is moved or sized.
      /// Returns true when a native call was made.
      /// </summary>
      /// <param name="hwnd">The window handle.</param>
      /// <param name="step">The step currently applied.</param>
      /// <param name="moving">True when a move or size loop starts, false when it ends.</param>
      /// <param name="api">The native call surface.</param>
      /// <param name="logOwner">Instance used to log a failure once; null logs every failure.</param>
      internal static bool ApplyMotionState(IntPtr hwnd, BackdropStep step, bool moving, IDwmApi api, object logOwner = null)
      {
         if (step.Mechanism != BackdropMechanism.AccentBlur || step.MotionValue == null || hwnd == IntPtr.Zero)
         {
            return false;
         }
         int state = moving ? step.MotionValue.Value : step.Value;
         if (!api.SetAccentPolicy(hwnd, state, step.AccentFlags, step.GradientColor))
         {
            UrbanTrace.WarnOnce(logOwner, "Backdrop.Motion", "Could not switch the " + step.Result + " backdrop to accent state " + state + " during a move or resize.");
         }
         return true;
      }

      /// <summary>Undoes the previously applied mechanism so another material can be set.</summary>
      /// <param name="hwnd">The window handle.</param>
      /// <param name="previous">The mechanism currently applied.</param>
      /// <param name="api">The native call surface.</param>
      internal static void Release(IntPtr hwnd, BackdropMechanism previous, IDwmApi api)
      {
         switch (previous)
         {
            case BackdropMechanism.SystemBackdrop:
               api.SetWindowAttribute(hwnd, InteropValues.DWMWA_SYSTEMBACKDROP_TYPE, InteropValues.DWMSBT_NONE);
               break;
            case BackdropMechanism.LegacyMica:
               api.SetWindowAttribute(hwnd, InteropValues.DWMWA_MICA_EFFECT, 0);
               break;
            case BackdropMechanism.AccentBlur:
               api.SetAccentPolicy(hwnd, InteropValues.ACCENT_DISABLED, 0, 0);
               break;
         }
      }

      private static bool TryStep(IntPtr hwnd, BackdropStep step, IDwmApi api)
      {
         switch (step.Mechanism)
         {
            case BackdropMechanism.SystemBackdrop:
               return api.SetWindowAttribute(hwnd, InteropValues.DWMWA_SYSTEMBACKDROP_TYPE, step.Value) == 0;
            case BackdropMechanism.LegacyMica:
               return api.SetWindowAttribute(hwnd, InteropValues.DWMWA_MICA_EFFECT, step.Value) == 0;
            case BackdropMechanism.AccentBlur:
               return api.SetAccentPolicy(hwnd, step.Value, step.AccentFlags, step.GradientColor);
            default:
               return false;
         }
      }
   }
}
