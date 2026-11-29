using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using UrbanUI.WPF.Themes;
namespace UrbanUI.Showcase.Controls
{
   /// <summary>A vector city skyline that is night in the dark theme and dawn in the light theme. In high contrast it steps aside and shows a plain surface.</summary>
   [TemplatePart(Name = "PART_Host", Type = typeof(Border))]
   [TemplatePart(Name = "PART_Frame", Type = typeof(Border))]
   public class SkylineView : Control
   {
      private const double CanvasWidth = 1200;
      private const double CanvasHeight = 360;
      private const int BuildingCount = 14;
      private const int StarCount = 60;
      private const int TwinkleCount = 12;
      private const string SkyBottomKey = "Showcase.Sky.Bottom";
      private static readonly Color WarmLight = Color.FromRgb(0xFF, 0xC6, 0x6B);
      private static readonly string[] BuildingKeys = { "Showcase.Building.Back", "Showcase.Building.Mid", "Showcase.Building.Front" };
      private readonly List<Rectangle> _litWindows = new List<Rectangle>();
      private readonly List<Rectangle> _twinklers = new List<Rectangle>();
      private Canvas _night;
      private Canvas _day;
      private Canvas _nightWindows;
      private Canvas _dayWindows;
      private Canvas _scene;
      private Border _frame;
      private bool _subscribed;
      static SkylineView()
      {
         DefaultStyleKeyProperty.OverrideMetadata(typeof(SkylineView), new FrameworkPropertyMetadata(typeof(SkylineView)));
      }
      /// <summary>Creates the skyline.</summary>
      public SkylineView()
      {
         Loaded += OnLoaded;
         Unloaded += OnUnloaded;
      }
      /// <inheritdoc />
      public override void OnApplyTemplate()
      {
         base.OnApplyTemplate();
         _frame = GetTemplateChild("PART_Frame") as Border;
         if (GetTemplateChild("PART_Host") is Border host)
         {
            host.Child = BuildScene();
            ApplyMode(false);
         }
      }
      private void OnLoaded(object sender, RoutedEventArgs e)
      {
         if (!_subscribed)
         {
            ThemeManager.ThemeChanged += OnThemeChanged;
            _subscribed = true;
         }
         ApplyMode(false);
         StartTwinkle();
      }
      private void OnUnloaded(object sender, RoutedEventArgs e)
      {
         if (_subscribed)
         {
            ThemeManager.ThemeChanged -= OnThemeChanged;
            _subscribed = false;
         }
         foreach (Rectangle rectangle in _twinklers)
         {
            rectangle.BeginAnimation(UIElement.OpacityProperty, null);
         }
      }
      private void OnThemeChanged(object sender, ThemeChangedEventArgs e)
      {
         ApplyMode(true);
         TintLitWindows();
      }
      private static bool IsNight
      {
         get { return ThemeManager.ActualMode != UrbanThemeMode.Light; }
      }
      private static bool IsPlain
      {
         get { return ThemeManager.ActualMode == UrbanThemeMode.HighContrast; }
      }
      private void ApplyMode(bool animate)
      {
         if (_night == null)
         {
            return;
         }
         // The art keeps its own colors, so in high contrast it is hidden and the frame takes the system surface.
         _scene.Visibility = IsPlain ? Visibility.Collapsed : Visibility.Visible;
         _frame?.SetResourceReference(Border.BackgroundProperty, IsPlain ? UrbanResourceKeys.SurfaceLayerBrush : SkyBottomKey);
         double night = IsNight ? 1 : 0;
         FadeTo(_night, night, animate);
         FadeTo(_nightWindows, night, animate);
         FadeTo(_day, 1 - night, animate);
         FadeTo(_dayWindows, 1 - night, animate);
      }
      private static void FadeTo(UIElement target, double opacity, bool animate)
      {
         target.BeginAnimation(UIElement.OpacityProperty, null);
         if (animate && ThemeManager.AnimationsEnabled)
         {
            target.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(opacity, TimeSpan.FromMilliseconds(600)) { FillBehavior = FillBehavior.HoldEnd });
         }
         else
         {
            target.Opacity = opacity;
         }
      }
      private Brush LitBrush()
      {
         Color accent = ThemeManager.Accent;
         const double mix = 0.30;
         var color = Color.FromRgb(
            (byte)(WarmLight.R + (accent.R - WarmLight.R) * mix),
            (byte)(WarmLight.G + (accent.G - WarmLight.G) * mix),
            (byte)(WarmLight.B + (accent.B - WarmLight.B) * mix));
         var brush = new SolidColorBrush(color);
         brush.Freeze();
         return brush;
      }
      private void TintLitWindows()
      {
         Brush brush = LitBrush();
         foreach (Rectangle window in _litWindows)
         {
            window.Fill = brush;
         }
      }
      private void StartTwinkle()
      {
         if (!ThemeManager.AnimationsEnabled)
         {
            return;
         }
         var random = new Random(4242);
         foreach (Rectangle rectangle in _twinklers)
         {
            var animation = new DoubleAnimation(0.6, 1, TimeSpan.FromSeconds(2 + random.NextDouble() * 2))
            {
               AutoReverse = true,
               RepeatBehavior = RepeatBehavior.Forever
            };
            Timeline.SetDesiredFrameRate(animation, 20);
            rectangle.BeginAnimation(UIElement.OpacityProperty, animation);
         }
      }
      private UIElement BuildScene()
      {
         var random = new Random(1337);
         _litWindows.Clear();
         _twinklers.Clear();
         _night = SkyLayer(Color.FromRgb(0x0B, 0x10, 0x30), Color.FromRgb(0x2B, 0x2F, 0x6B));
         _day = SkyLayer(Color.FromRgb(0xFF, 0xD9, 0xB8), Color.FromRgb(0x9C, 0xCB, 0xF0));
         AddStars(_night, random);
         AddBody(_night, 980, 46, 46, Color.FromRgb(0xED, 0xEB, 0xFF));
         AddBody(_day, 940, 120, 64, Color.FromRgb(0xFF, 0xB3, 0x47));
         var buildings = new Canvas { Width = CanvasWidth, Height = CanvasHeight };
         _nightWindows = new Canvas { Width = CanvasWidth, Height = CanvasHeight, IsHitTestVisible = false };
         _dayWindows = new Canvas { Width = CanvasWidth, Height = CanvasHeight, IsHitTestVisible = false };
         Brush lit = LitBrush();
         var reflection = new SolidColorBrush(Color.FromArgb(0x70, 0xFF, 0xFF, 0xFF));
         reflection.Freeze();
         var buildingList = new List<Rect>();
         double slot = CanvasWidth / BuildingCount;
         for (int i = 0; i < BuildingCount; i++)
         {
            int layer = i % 3;
            double width = 64 + random.NextDouble() * 48;
            double height = layer == 0 ? 170 + random.NextDouble() * 90 : layer == 1 ? 130 + random.NextDouble() * 80 : 90 + random.NextDouble() * 70;
            double x = i * slot + (slot - width) / 2 + (random.NextDouble() - 0.5) * 20;
            double y = CanvasHeight - height;
            var body = new Rectangle { Width = width, Height = height };
            body.SetResourceReference(Shape.FillProperty, BuildingKeys[layer]);
            Canvas.SetLeft(body, x);
            Canvas.SetTop(body, y);
            buildings.Children.Add(body);
            AddWindows(random, x, y, width, height, layer, lit, reflection);
            buildingList.Add(new Rect(x, y, width, height));
         }
         for (int i = 0; i < TwinkleCount && i < _litWindows.Count; i++)
         {
            _twinklers.Add(_litWindows[random.Next(_litWindows.Count)]);
         }
         var root = new Canvas { Width = CanvasWidth, Height = CanvasHeight, ClipToBounds = true };
         _scene = root;
         root.Children.Add(_night);
         root.Children.Add(_day);
         root.Children.Add(buildings);
         root.Children.Add(_nightWindows);
         root.Children.Add(_dayWindows);
         return root;
      }
      private void AddWindows(Random random, double x, double y, double width, double height, int layer, Brush lit, Brush reflection)
      {
         const double cellWidth = 14;
         const double cellHeight = 18;
         int columns = (int)((width - 8) / cellWidth);
         int rows = (int)((height - 14) / cellHeight);
         double offsetX = x + (width - columns * cellWidth) / 2;
         for (int row = 0; row < rows; row++)
         {
            for (int column = 0; column < columns; column++)
            {
               double left = offsetX + column * cellWidth + 3;
               double top = y + 10 + row * cellHeight + 4;
               bool isLit = random.NextDouble() < 0.35;
               Rectangle day = new Rectangle { Width = 7, Height = 10, Fill = reflection, Opacity = layer == 0 ? 0.5 : 1 };
               Canvas.SetLeft(day, left);
               Canvas.SetTop(day, top);
               _dayWindows.Children.Add(day);
               if (isLit)
               {
                  Rectangle night = new Rectangle { Width = 7, Height = 10, Fill = lit };
                  Canvas.SetLeft(night, left);
                  Canvas.SetTop(night, top);
                  _nightWindows.Children.Add(night);
                  _litWindows.Add(night);
               }
            }
         }
      }
      private static Canvas SkyLayer(Color top, Color bottom)
      {
         var layer = new Canvas { Width = CanvasWidth, Height = CanvasHeight, IsHitTestVisible = false };
         var gradient = new LinearGradientBrush(top, bottom, 90);
         gradient.Freeze();
         layer.Children.Add(new Rectangle { Width = CanvasWidth, Height = CanvasHeight, Fill = gradient });
         return layer;
      }
      private static void AddStars(Canvas layer, Random random)
      {
         for (int i = 0; i < StarCount; i++)
         {
            double size = 1 + random.NextDouble() * 1.5;
            var star = new Ellipse
            {
               Width = size,
               Height = size,
               Fill = Brushes.White,
               Opacity = 0.35 + random.NextDouble() * 0.6
            };
            Canvas.SetLeft(star, random.NextDouble() * CanvasWidth);
            Canvas.SetTop(star, random.NextDouble() * CanvasHeight * 0.6);
            layer.Children.Add(star);
         }
      }
      private static void AddBody(Canvas layer, double left, double top, double size, Color color)
      {
         var glow = new RadialGradientBrush(Color.FromArgb(0x60, color.R, color.G, color.B), Color.FromArgb(0x00, color.R, color.G, color.B));
         glow.Freeze();
         var halo = new Ellipse { Width = size * 3, Height = size * 3, Fill = glow };
         Canvas.SetLeft(halo, left - size);
         Canvas.SetTop(halo, top - size);
         var body = new Ellipse { Width = size, Height = size, Fill = new SolidColorBrush(color) };
         Canvas.SetLeft(body, left);
         Canvas.SetTop(body, top);
         layer.Children.Add(halo);
         layer.Children.Add(body);
      }
   }
}
