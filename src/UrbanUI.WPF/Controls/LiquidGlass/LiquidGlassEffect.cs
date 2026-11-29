using System;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Media3D;
using UrbanUI.WPF.Diagnostics;
namespace UrbanUI.WPF.Controls
{
   /// <summary>
   /// The edge refraction and rim light pass of <see cref="LiquidGlass"/>. Every instance shares one frozen pixel shader that
   /// is loaded once per process from the embedded ps_2_0 bytecode.
   /// </summary>
   internal sealed class LiquidGlassEffect : ShaderEffect
   {
      internal const string ResourceName = "UrbanUI.WPF.Shaders.LiquidGlass.ps";
      internal const uint Ps20Version = 0xFFFF0200;
      private const string LogKey = "LiquidGlass.Shader";
      private static readonly object _logOwner = new object();
      private static readonly Lazy<PixelShader> _shader = new Lazy<PixelShader>(LoadShader, LazyThreadSafetyMode.ExecutionAndPublication);
      private static int _rejectionHandlerAdded;
      private static volatile bool _rejectedByRenderer;
      internal static readonly DependencyProperty InputProperty =
         RegisterPixelShaderSamplerProperty(nameof(Input), typeof(LiquidGlassEffect), 0, SamplingMode.Bilinear);
      internal static readonly DependencyProperty GeometryProperty =
         DependencyProperty.Register(nameof(Geometry), typeof(Point4D), typeof(LiquidGlassEffect), new UIPropertyMetadata(new Point4D(), PixelShaderConstantCallback(0)));
      internal static readonly DependencyProperty ShapeProperty =
         DependencyProperty.Register(nameof(Shape), typeof(Point4D), typeof(LiquidGlassEffect), new UIPropertyMetadata(new Point4D(), PixelShaderConstantCallback(1)));
      internal static readonly DependencyProperty RadiiProperty =
         DependencyProperty.Register(nameof(Radii), typeof(Point4D), typeof(LiquidGlassEffect), new UIPropertyMetadata(new Point4D(), PixelShaderConstantCallback(2)));
      internal LiquidGlassEffect()
      {
         PixelShader = Shader;
         UpdateShaderValue(InputProperty);
         UpdateShaderValue(GeometryProperty);
         UpdateShaderValue(ShapeProperty);
         UpdateShaderValue(RadiiProperty);
      }
      /// <summary>Gets the shared shader, or null when the embedded bytecode is missing or invalid.</summary>
      internal static PixelShader Shader => _shader.Value;
      /// <summary>Gets whether the shader loaded and the renderer has not rejected it.</summary>
      internal static bool IsAvailable => !_rejectedByRenderer && Shader != null;
      /// <summary>Gets or sets the implicit input: the blurred backdrop layer.</summary>
      internal Brush Input
      {
         get => (Brush)GetValue(InputProperty);
         set => SetValue(InputProperty, value);
      }
      /// <summary>Gets or sets register c0: layer width, layer height, glass half width, glass half height.</summary>
      internal Point4D Geometry
      {
         get => (Point4D)GetValue(GeometryProperty);
         set => SetValue(GeometryProperty, value);
      }
      /// <summary>Gets or sets register c1: bezel, refraction depth, device pixel size, rim intensity.</summary>
      internal Point4D Shape
      {
         get => (Point4D)GetValue(ShapeProperty);
         set => SetValue(ShapeProperty, value);
      }
      /// <summary>Gets or sets register c2: the corner radii from top left, clockwise.</summary>
      internal Point4D Radii
      {
         get => (Point4D)GetValue(RadiiProperty);
         set => SetValue(RadiiProperty, value);
      }
      /// <summary>Gets whether the bytes look like ps_2_0 bytecode.</summary>
      internal static bool IsValidBytecode(byte[] bytes)
      {
         return bytes != null && bytes.Length >= 8 && bytes.Length % 4 == 0 && BitConverter.ToUInt32(bytes, 0) == Ps20Version;
      }
      private static PixelShader LoadShader()
      {
         try
         {
            byte[] bytes;
            using (Stream stream = typeof(LiquidGlassEffect).Assembly.GetManifestResourceStream(ResourceName))
            {
               if (stream == null)
               {
                  UrbanTrace.WarnOnce(_logOwner, LogKey, "The embedded shader " + ResourceName + " is missing. LiquidGlass draws without refraction.");
                  return null;
               }
               using (var copy = new MemoryStream())
               {
                  stream.CopyTo(copy);
                  bytes = copy.ToArray();
               }
            }
            if (!IsValidBytecode(bytes))
            {
               UrbanTrace.WarnOnce(_logOwner, LogKey, "The embedded shader " + ResourceName + " is not ps_2_0 bytecode. LiquidGlass draws without refraction.");
               return null;
            }
            var shader = new PixelShader();
            shader.SetStreamSource(new MemoryStream(bytes));
            shader.Freeze();
            if (Interlocked.Exchange(ref _rejectionHandlerAdded, 1) == 0)
            {
               PixelShader.InvalidPixelShaderEncountered += OnInvalidPixelShaderEncountered;
            }
            return shader;
         }
         catch (Exception ex) when (ex is ArgumentException || ex is IOException || ex is InvalidOperationException)
         {
            UrbanTrace.WarnOnce(_logOwner, LogKey, "The embedded shader could not be loaded: " + ex.Message + " LiquidGlass draws without refraction.");
            return null;
         }
      }
      private static void OnInvalidPixelShaderEncountered(object sender, EventArgs e)
      {
         if (_rejectedByRenderer)
         {
            return;
         }
         _rejectedByRenderer = true;
         UrbanTrace.WarnOnce(_logOwner, LogKey, "The renderer rejected the LiquidGlass shader. Glass panels draw without refraction from now on.");
         GlassEnvironment.NotifyChanged();
      }
   }
}
