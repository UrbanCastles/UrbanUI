using System.Windows.Media;

namespace UrbanUI.WPF.Themes
{
   /// <summary>
   /// Frozen 16x16 line icons. They are outline shapes meant to be drawn with a stroke (about 1.5 units, round caps and joins).
   /// </summary>
   public static class UrbanIcons
   {
      /// <summary>Gets the ChevronDown icon.</summary>
      public static Geometry ChevronDown { get; } = Create("M3.5,6 L8,10.5 L12.5,6");

      /// <summary>Gets the ChevronUp icon.</summary>
      public static Geometry ChevronUp { get; } = Create("M3.5,10 L8,5.5 L12.5,10");

      /// <summary>Gets the ChevronLeft icon.</summary>
      public static Geometry ChevronLeft { get; } = Create("M10,3.5 L5.5,8 L10,12.5");

      /// <summary>Gets the ChevronRight icon.</summary>
      public static Geometry ChevronRight { get; } = Create("M6,3.5 L10.5,8 L6,12.5");

      /// <summary>Gets the Dismiss icon.</summary>
      public static Geometry Dismiss { get; } = Create("M3.5,3.5 L12.5,12.5 M12.5,3.5 L3.5,12.5");

      /// <summary>Gets the Add icon.</summary>
      public static Geometry Add { get; } = Create("M8,3 L8,13 M3,8 L13,8");

      /// <summary>Gets the Subtract icon.</summary>
      public static Geometry Subtract { get; } = Create("M3,8 L13,8");

      /// <summary>Gets the Search icon.</summary>
      public static Geometry Search { get; } = Create("M10.2,10.2 L14,14 M6.5,1.8 A4.7,4.7 0 1 1 6.5,11.2 A4.7,4.7 0 1 1 6.5,1.8 Z");

      /// <summary>Gets the Checkmark icon.</summary>
      public static Geometry Checkmark { get; } = Create("M3,8.5 L6.5,12 L13,4.5");

      /// <summary>Gets the Info icon.</summary>
      public static Geometry Info { get; } = Create("M8,1.5 A6.5,6.5 0 1 1 8,14.5 A6.5,6.5 0 1 1 8,1.5 Z M8,7 L8,11.5 M8,4.5 L8,5");

      /// <summary>Gets the Warning icon.</summary>
      public static Geometry Warning { get; } = Create("M8,2 L14.5,13.5 L1.5,13.5 Z M8,6.5 L8,10 M8,11.8 L8,12");

      /// <summary>Gets the ErrorCircle icon.</summary>
      public static Geometry ErrorCircle { get; } = Create("M8,1.5 A6.5,6.5 0 1 1 8,14.5 A6.5,6.5 0 1 1 8,1.5 Z M5.5,5.5 L10.5,10.5 M10.5,5.5 L5.5,10.5");

      /// <summary>Gets the SuccessCircle icon.</summary>
      public static Geometry SuccessCircle { get; } = Create("M8,1.5 A6.5,6.5 0 1 1 8,14.5 A6.5,6.5 0 1 1 8,1.5 Z M5,8.2 L7.2,10.4 L11,6");

      /// <summary>Gets the Navigation icon.</summary>
      public static Geometry Navigation { get; } = Create("M2,4 L14,4 M2,8 L14,8 M2,12 L14,12");

      /// <summary>Gets the More icon.</summary>
      public static Geometry More { get; } = Create("M2,7 h2 v2 h-2 Z M7,7 h2 v2 h-2 Z M12,7 h2 v2 h-2 Z");

      /// <summary>Gets the Settings icon.</summary>
      public static Geometry Settings { get; } = Create("M2,5 L14,5 M2,11 L14,11 M4.5,3 L7,3 L7,7 L4.5,7 Z M9,9 L11.5,9 L11.5,13 L9,13 Z");

      /// <summary>Gets the Home icon.</summary>
      public static Geometry Home { get; } = Create("M2,8 L8,2.5 L14,8 M3.5,7 L3.5,13.5 L12.5,13.5 L12.5,7 M6.5,13.5 L6.5,9.5 L9.5,9.5 L9.5,13.5");

      /// <summary>Gets the Copy icon.</summary>
      public static Geometry Copy { get; } = Create("M5.5,5.5 L13.5,5.5 L13.5,13.5 L5.5,13.5 Z M2.5,10.5 L2.5,2.5 L10.5,2.5");

      /// <summary>Gets the Sun icon.</summary>
      public static Geometry Sun { get; } = Create("M8,5 A3,3 0 1 1 8,11 A3,3 0 1 1 8,5 Z M7.45,1 H8.55 V3.4 H7.45 Z M7.45,12.6 H8.55 V15 H7.45 Z M1,7.45 H3.4 V8.55 H1 Z M12.6,7.45 H15 V8.55 H12.6 Z M10.86,4.36 L11.64,5.14 L13.34,3.44 L12.56,2.66 Z M10.86,11.64 L11.64,10.86 L13.34,12.56 L12.56,13.34 Z M5.14,11.64 L4.36,10.86 L2.66,12.56 L3.44,13.34 Z M5.14,4.36 L4.36,5.14 L2.66,3.44 L3.44,2.66 Z");

      /// <summary>Gets the Moon icon.</summary>
      public static Geometry Moon { get; } = Create("M12.5,10.5 A5.5,5.5 0 1 1 6,3 A4.5,4.5 0 0 0 12.5,10.5 Z");

      /// <summary>Gets the Eye icon.</summary>
      public static Geometry Eye { get; } = Create("M1,8 Q8,1.5 15,8 Q8,14.5 1,8 Z M8,6 A2,2 0 1 1 8,10 A2,2 0 1 1 8,6 Z");

      /// <summary>Gets the Glass icon.</summary>
      public static Geometry Glass { get; } = Create("M3,2.5 L13,2.5 L13,13.5 L3,13.5 Z M6,11 L10,5");

      /// <summary>Gets the Palette icon.</summary>
      public static Geometry Palette { get; } = Create("M8,1.5 A6.5,6.5 0 1 1 8,14.5 A6.5,6.5 0 1 1 8,1.5 Z M4.5,6 h1.5 v1.5 h-1.5 Z M7.5,4 h1.5 v1.5 h-1.5 Z M10.5,6 h1.5 v1.5 h-1.5 Z");

      /// <summary>Gets the Window icon.</summary>
      public static Geometry Window { get; } = Create("M2,3 L14,3 L14,13 L2,13 Z M2,6 L14,6");

      /// <summary>Gets the Keyboard icon.</summary>
      public static Geometry Keyboard { get; } = Create("M1.5,4 L14.5,4 L14.5,12 L1.5,12 Z M4,6.5 h1 M7.5,6.5 h1 M11,6.5 h1 M4,9.5 L12,9.5");

      /// <summary>Gets the Grid icon.</summary>
      public static Geometry Grid { get; } = Create("M2,2 L7,2 L7,7 L2,7 Z M9,2 L14,2 L14,7 L9,7 Z M2,9 L7,9 L7,14 L2,14 Z M9,9 L14,9 L14,14 L9,14 Z");

      /// <summary>Gets the Document icon.</summary>
      public static Geometry Document { get; } = Create("M3.5,1.5 L9.5,1.5 L12.5,4.5 L12.5,14.5 L3.5,14.5 Z M9.5,1.5 L9.5,4.5 L12.5,4.5 M5.5,8 L10.5,8 M5.5,11 L10.5,11");

      /// <summary>Gets the Person icon.</summary>
      public static Geometry Person { get; } = Create("M8,2 A2.8,2.8 0 1 1 8,7.6 A2.8,2.8 0 1 1 8,2 Z M2.5,14 C2.5,10.5 5,9 8,9 C11,9 13.5,10.5 13.5,14");

      /// <summary>Gets the Drop icon.</summary>
      public static Geometry Drop { get; } = Create("M8,1.8 C8,1.8 3.5,7 3.5,10 A4.5,4.5 0 0 0 12.5,10 C12.5,7 8,1.8 8,1.8 Z");

      private static Geometry Create(string data)
      {
         Geometry geometry = Geometry.Parse(data);
         geometry.Freeze();
         return geometry;
      }
   }
}
