using System;
using System.Windows;
using System.Windows.Media.Animation;

namespace UrbanUI.WPF.Themes
{
   internal static class UrbanMotion
   {
      internal static bool IsEnabled => ThemeManager.AnimationsEnabled;

      internal static Duration ResolveDuration(FrameworkElement owner, string tokenKey, int fallbackMilliseconds)
      {
         if (owner != null && owner.TryFindResource(tokenKey) is Duration duration)
         {
            return duration;
         }
         return new Duration(TimeSpan.FromMilliseconds(fallbackMilliseconds));
      }

      /// <summary>
      /// Animates a double property to a value. With motion disabled the value is set at once and
      /// <paramref name="completed"/> runs synchronously.
      /// </summary>
      internal static void Animate(UIElement target, DependencyProperty property, double to, Duration duration, IEasingFunction easing = null, Action completed = null)
      {
         if (target == null)
         {
            throw new ArgumentNullException(nameof(target));
         }
         if (!IsEnabled)
         {
            target.BeginAnimation(property, null);
            target.SetValue(property, to);
            completed?.Invoke();
            return;
         }
         var animation = new DoubleAnimation
         {
            To = to,
            Duration = duration,
            FillBehavior = FillBehavior.HoldEnd,
            EasingFunction = easing ?? new CubicEase { EasingMode = EasingMode.EaseOut }
         };
         if (completed != null)
         {
            animation.Completed += (s, e) => completed();
         }
         target.BeginAnimation(property, animation);
      }
      /// <summary>
      /// Animates a double property of an animatable object such as a transform. With motion disabled the
      /// value is set at once and <paramref name="completed"/> runs synchronously.
      /// </summary>
      internal static void Animate(Animatable target, DependencyProperty property, double to, Duration duration, IEasingFunction easing = null, Action completed = null)
      {
         if (target == null)
         {
            throw new ArgumentNullException(nameof(target));
         }
         if (!IsEnabled)
         {
            target.BeginAnimation(property, null);
            target.SetValue(property, to);
            completed?.Invoke();
            return;
         }
         var animation = new DoubleAnimation
         {
            To = to,
            Duration = duration,
            FillBehavior = FillBehavior.HoldEnd,
            EasingFunction = easing ?? new CubicEase { EasingMode = EasingMode.EaseOut }
         };
         if (completed != null)
         {
            animation.Completed += (s, e) => completed();
         }
         target.BeginAnimation(property, animation);
      }
   }
}
