using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;

namespace UrbanUI.Weather.Controls
{
    public partial class SkyBackground : UserControl
    {
        private readonly List<Shape> _particles = new();
        private readonly Random _random = new();
        private bool _animating;
        private DateTime _lastFrame;

        public static readonly DependencyProperty ConditionProperty =
            DependencyProperty.Register(nameof(Condition), typeof(string), typeof(SkyBackground),
                new PropertyMetadata("Clear", OnConditionChanged));

        public static readonly DependencyProperty TimeOfDayProperty =
            DependencyProperty.Register(nameof(TimeOfDay), typeof(string), typeof(SkyBackground),
                new PropertyMetadata("Day", OnTimeOfDayChanged));

        public static readonly DependencyProperty AnimationsEnabledProperty =
            DependencyProperty.Register(nameof(AnimationsEnabled), typeof(bool), typeof(SkyBackground),
                new PropertyMetadata(true, OnAnimationsEnabledChanged));

        public static readonly DependencyProperty IsLightThemeProperty =
            DependencyProperty.Register(nameof(IsLightTheme), typeof(bool), typeof(SkyBackground),
                new PropertyMetadata(false, OnThemeChanged));

        public string Condition
        {
            get => (string)GetValue(ConditionProperty);
            set => SetValue(ConditionProperty, value);
        }

        public string TimeOfDay
        {
            get => (string)GetValue(TimeOfDayProperty);
            set => SetValue(TimeOfDayProperty, value);
        }

        public bool AnimationsEnabled
        {
            get => (bool)GetValue(AnimationsEnabledProperty);
            set => SetValue(AnimationsEnabledProperty, value);
        }

        public bool IsLightTheme
        {
            get => (bool)GetValue(IsLightThemeProperty);
            set => SetValue(IsLightThemeProperty, value);
        }

        public SkyBackground()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            UpdateSkyGradient();
            UpdateParticles();
            if (AnimationsEnabled)
                StartAnimation();
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            StopAnimation();
        }

        private static void OnConditionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is SkyBackground sky)
            {
                sky.UpdateSkyGradient();
                sky.UpdateParticles();
            }
        }

        private static void OnTimeOfDayChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is SkyBackground sky)
                sky.UpdateSkyGradient();
        }

        private static void OnAnimationsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is SkyBackground sky)
            {
                if (sky.AnimationsEnabled)
                    sky.StartAnimation();
                else
                    sky.StopAnimation();
            }
        }

        private static void OnThemeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is SkyBackground sky)
            {
                sky.UpdateSkyGradient();
                sky.UpdateParticles();
            }
        }

        private void UpdateSkyGradient()
        {
            var (top, bottom) = GetGradientColors(Condition, TimeOfDay, IsLightTheme);
            
            var topAnim = new ColorAnimation
            {
                To = top,
                Duration = TimeSpan.FromSeconds(2),
                EasingFunction = new QuadraticEase()
            };
            
            var bottomAnim = new ColorAnimation
            {
                To = bottom,
                Duration = TimeSpan.FromSeconds(2),
                EasingFunction = new QuadraticEase()
            };

            TopStop.BeginAnimation(GradientStop.ColorProperty, topAnim);
            BottomStop.BeginAnimation(GradientStop.ColorProperty, bottomAnim);
        }

        private static (Color top, Color bottom) GetGradientColors(string condition, string timeOfDay, bool isLightTheme)
        {
            bool isNight = timeOfDay == "Night";

            // Light theme uses lighter, more pastel sky colors
            if (isLightTheme)
            {
                return condition switch
                {
                    "Clear" when isNight => (Color.FromRgb(100, 120, 180), Color.FromRgb(140, 160, 200)),
                    "Clear" => (Color.FromRgb(135, 206, 250), Color.FromRgb(200, 230, 255)),
                    "Cloudy" when isNight => (Color.FromRgb(120, 140, 160), Color.FromRgb(160, 175, 190)),
                    "Cloudy" => (Color.FromRgb(180, 200, 220), Color.FromRgb(210, 220, 235)),
                    "Rain" when isNight => (Color.FromRgb(100, 115, 135), Color.FromRgb(140, 155, 175)),
                    "Rain" => (Color.FromRgb(160, 180, 200), Color.FromRgb(190, 205, 220)),
                    "Snow" when isNight => (Color.FromRgb(140, 155, 175), Color.FromRgb(170, 185, 200)),
                    "Snow" => (Color.FromRgb(220, 230, 245), Color.FromRgb(240, 245, 255)),
                    "Storm" when isNight => (Color.FromRgb(80, 95, 115), Color.FromRgb(110, 125, 145)),
                    "Storm" => (Color.FromRgb(140, 155, 175), Color.FromRgb(170, 185, 200)),
                    _ => (Color.FromRgb(135, 206, 250), Color.FromRgb(200, 230, 255))
                };
            }

            // Dark/Glass theme uses the original darker sky colors
            return condition switch
            {
                "Clear" when isNight => (Color.FromRgb(15, 27, 76), Color.FromRgb(26, 35, 126)),
                "Clear" => (Color.FromRgb(52, 152, 219), Color.FromRgb(135, 206, 235)),
                "Cloudy" when isNight => (Color.FromRgb(31, 45, 61), Color.FromRgb(55, 71, 79)),
                "Cloudy" => (Color.FromRgb(96, 125, 139), Color.FromRgb(144, 164, 174)),
                "Rain" when isNight => (Color.FromRgb(26, 26, 46), Color.FromRgb(45, 52, 54)),
                "Rain" => (Color.FromRgb(69, 90, 100), Color.FromRgb(120, 144, 156)),
                "Snow" when isNight => (Color.FromRgb(52, 73, 94), Color.FromRgb(68, 85, 102)),
                "Snow" => (Color.FromRgb(176, 190, 197), Color.FromRgb(207, 216, 220)),
                "Storm" when isNight => (Color.FromRgb(13, 17, 23), Color.FromRgb(22, 27, 34)),
                "Storm" => (Color.FromRgb(44, 62, 80), Color.FromRgb(52, 73, 94)),
                _ => (Color.FromRgb(52, 152, 219), Color.FromRgb(135, 206, 235))
            };
        }

        private void UpdateParticles()
        {
            ParticleCanvas.Children.Clear();
            _particles.Clear();

            if (!AnimationsEnabled)
                return;

            switch (Condition)
            {
                case "Cloudy":
                    CreateSoftClouds(4);
                    break;
                case "Rain":
                    CreateSoftClouds(2);
                    CreateRain(15);
                    break;
                case "Snow":
                    CreateSnow(20);
                    break;
                case "Clear" when TimeOfDay == "Night":
                    CreateStars(40);
                    break;
            }
        }

        private void CreateSoftClouds(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var cloudWidth = _random.Next(300, 500);
                var cloudHeight = _random.Next(120, 200);
                
                var cloud = new Ellipse
                {
                    Width = cloudWidth,
                    Height = cloudHeight,
                    Fill = CreateCloudBrush(),
                    Opacity = _random.NextDouble() * 0.20 + 0.20,
                    Effect = new BlurEffect { Radius = _random.Next(25, 45), KernelType = KernelType.Gaussian },
                    Tag = new ParticleData
                    {
                        VelocityX = _random.NextDouble() * 6 + 3,
                        StartX = _random.NextDouble() * ActualWidth
                    }
                };
                Canvas.SetLeft(cloud, ((ParticleData)cloud.Tag).StartX);
                Canvas.SetTop(cloud, _random.NextDouble() * ActualHeight * 0.5);
                ParticleCanvas.Children.Add(cloud);
                _particles.Add(cloud);
            }
        }

        private Brush CreateCloudBrush()
        {
            // In light theme, use darker clouds for contrast; in dark theme, use white clouds
            var cloudColor = IsLightTheme
                ? Color.FromArgb(140, 100, 100, 110) // Darker gray-blue clouds for light theme
                : Color.FromArgb(180, 255, 255, 255); // White clouds for dark theme
            var cloudEdge = IsLightTheme
                ? Color.FromArgb(60, 100, 100, 110)
                : Color.FromArgb(80, 255, 255, 255);
            var cloudFade = IsLightTheme
                ? Color.FromArgb(0, 100, 100, 110)
                : Color.FromArgb(0, 255, 255, 255);

            var brush = new RadialGradientBrush
            {
                GradientOrigin = new Point(0.5, 0.5),
                Center = new Point(0.5, 0.5),
                RadiusX = 0.5,
                RadiusY = 0.5
            };
            brush.GradientStops.Add(new GradientStop(cloudColor, 0.0));
            brush.GradientStops.Add(new GradientStop(cloudEdge, 0.6));
            brush.GradientStops.Add(new GradientStop(cloudFade, 1.0));
            brush.Freeze();
            return brush;
        }

        private void CreateRain(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var length = _random.Next(30, 50);
                var angle = _random.NextDouble() * 10 + 10; // 10-20 degree angle
                var rain = new Line
                {
                    X1 = 0, Y1 = 0, 
                    X2 = angle, Y2 = length,
                    Stroke = new LinearGradientBrush(
                        Color.FromArgb(0, 255, 255, 255),
                        Color.FromArgb(120, 200, 220, 255),
                        90),
                    StrokeThickness = 1.5,
                    StrokeStartLineCap = PenLineCap.Round,
                    StrokeEndLineCap = PenLineCap.Round,
                    Tag = new ParticleData
                    {
                        VelocityY = _random.NextDouble() * 150 + 200,
                        VelocityX = angle * 2,
                        StartX = _random.NextDouble() * ActualWidth,
                        StartY = _random.NextDouble() * ActualHeight - 100
                    }
                };
                Canvas.SetLeft(rain, ((ParticleData)rain.Tag).StartX);
                Canvas.SetTop(rain, ((ParticleData)rain.Tag).StartY);
                ParticleCanvas.Children.Add(rain);
                _particles.Add(rain);
            }
        }

        private void CreateSnow(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var size = _random.Next(2, 5);
                var snow = new Ellipse
                {
                    Width = size,
                    Height = size,
                    Fill = new SolidColorBrush(Color.FromArgb(200, 255, 255, 255)),
                    Effect = new BlurEffect { Radius = 1 },
                    Tag = new ParticleData
                    {
                        VelocityY = _random.NextDouble() * 20 + 20,
                        VelocityX = _random.NextDouble() * 10 - 5,
                        StartX = _random.NextDouble() * ActualWidth,
                        StartY = _random.NextDouble() * ActualHeight,
                        Phase = _random.NextDouble() * Math.PI * 2
                    }
                };
                Canvas.SetLeft(snow, ((ParticleData)snow.Tag).StartX);
                Canvas.SetTop(snow, ((ParticleData)snow.Tag).StartY);
                ParticleCanvas.Children.Add(snow);
                _particles.Add(snow);
            }
        }

        private void CreateStars(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var star = new Ellipse
                {
                    Width = 2,
                    Height = 2,
                    Fill = Brushes.White,
                    Opacity = _random.NextDouble() * 0.6 + 0.4,
                    Tag = new ParticleData
                    {
                        StartX = _random.NextDouble() * ActualWidth,
                        StartY = _random.NextDouble() * ActualHeight,
                        Phase = _random.NextDouble() * Math.PI * 2,
                        Period = _random.NextDouble() * 1.5 + 0.5
                    }
                };
                Canvas.SetLeft(star, ((ParticleData)star.Tag).StartX);
                Canvas.SetTop(star, ((ParticleData)star.Tag).StartY);
                ParticleCanvas.Children.Add(star);
                _particles.Add(star);
            }
        }

        private void StartAnimation()
        {
            if (_animating)
                return;

            _animating = true;
            _lastFrame = DateTime.Now;
            CompositionTarget.Rendering += OnRendering;
        }

        private void StopAnimation()
        {
            _animating = false;
            CompositionTarget.Rendering -= OnRendering;
        }

        private void OnRendering(object? sender, EventArgs e)
        {
            if (!_animating || ActualWidth == 0 || ActualHeight == 0)
                return;

            var now = DateTime.Now;
            var delta = (now - _lastFrame).TotalSeconds;
            _lastFrame = now;

            if (delta > 0.1)
                delta = 0.1;

            foreach (var particle in _particles)
            {
                if (particle.Tag is not ParticleData data)
                    continue;

                var left = Canvas.GetLeft(particle);
                var top = Canvas.GetTop(particle);

                if (Condition == "Cloudy" || (Condition == "Rain" && particle is Ellipse))
                {
                    left += data.VelocityX * delta;
                    if (left > ActualWidth)
                        left = -particle.Width;
                    Canvas.SetLeft(particle, left);
                }
                else if (Condition == "Rain" && particle is Line)
                {
                    top += data.VelocityY * delta;
                    left += data.VelocityX * delta;
                    if (top > ActualHeight)
                    {
                        top = -60;
                        left = _random.NextDouble() * ActualWidth;
                    }
                    Canvas.SetTop(particle, top);
                    Canvas.SetLeft(particle, left);
                }
                else if (Condition == "Snow")
                {
                    top += data.VelocityY * delta;
                    data.Phase += delta;
                    left = data.StartX + Math.Sin(data.Phase) * 20;
                    if (top > ActualHeight)
                    {
                        top = -particle.Height;
                        data.StartX = _random.NextDouble() * ActualWidth;
                    }
                    Canvas.SetLeft(particle, left);
                    Canvas.SetTop(particle, top);
                }
                else if (Condition == "Clear" && TimeOfDay == "Night")
                {
                    data.Phase += delta;
                    particle.Opacity = 0.4 + Math.Abs(Math.Sin(data.Phase / data.Period)) * 0.6;
                }
            }
        }

        private class ParticleData
        {
            public double VelocityX { get; set; }
            public double VelocityY { get; set; }
            public double StartX { get; set; }
            public double StartY { get; set; }
            public double Phase { get; set; }
            public double Period { get; set; } = 1.0;
        }
    }
}
