namespace UrbanUI.WPF.Controls.Window
{
   /// <summary>One attempt in a <see cref="BackdropPlan"/>.</summary>
   internal readonly struct BackdropStep
   {
      /// <summary>
      /// Creates a step. <paramref name="value"/> is the DWMSBT_* value for <see cref="BackdropMechanism.SystemBackdrop"/>,
      /// 1 for <see cref="BackdropMechanism.LegacyMica"/>, and the accent state for <see cref="BackdropMechanism.AccentBlur"/>.
      /// </summary>
      public BackdropStep(BackdropMechanism mechanism, int value, WindowBackdropType result, double autoTintOpacity)
         : this(mechanism, value, result, autoTintOpacity, 0, 0u, null)
      {
      }

      /// <summary>
      /// Creates a step with the accent-policy details. <paramref name="motionValue"/> is the lighter accent state used while
      /// the window is moved or sized, or null when the step does not swap.
      /// </summary>
      public BackdropStep(BackdropMechanism mechanism, int value, WindowBackdropType result, double autoTintOpacity, int accentFlags, uint gradientColor, int? motionValue)
      {
         Mechanism = mechanism;
         Value = value;
         Result = result;
         AutoTintOpacity = autoTintOpacity;
         AccentFlags = accentFlags;
         GradientColor = gradientColor;
         MotionValue = motionValue;
      }

      public BackdropMechanism Mechanism { get; }

      public int Value { get; }

      /// <summary>The backdrop that is in effect when this step succeeds.</summary>
      public WindowBackdropType Result { get; }

      /// <summary>The tint opacity used when the window does not set one.</summary>
      public double AutoTintOpacity { get; }

      /// <summary>The ACCENT_FLAG_* bits passed with the accent state. 0 for other mechanisms.</summary>
      public int AccentFlags { get; }

      /// <summary>The accent gradient color in ABGR order. 0 for other mechanisms.</summary>
      public uint GradientColor { get; }

      /// <summary>The accent state used while the window is moved or sized, or null when the step does not swap.</summary>
      public int? MotionValue { get; }
   }
}