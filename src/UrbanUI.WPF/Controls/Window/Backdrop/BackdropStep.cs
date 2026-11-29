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
      {
         Mechanism = mechanism;
         Value = value;
         Result = result;
         AutoTintOpacity = autoTintOpacity;
      }

      public BackdropMechanism Mechanism { get; }

      public int Value { get; }

      /// <summary>The backdrop that is in effect when this step succeeds.</summary>
      public WindowBackdropType Result { get; }

      /// <summary>The tint opacity used when the window does not set one.</summary>
      public double AutoTintOpacity { get; }
   }
}