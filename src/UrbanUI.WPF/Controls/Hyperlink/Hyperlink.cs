using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Themes;

namespace UrbanUI.WPF.Controls
{
   public partial class Hyperlink : Button
   {
      #region Dependency Properties

      #region DP: Link
      public string Link
      {
         get { return (string)GetValue(LinkProperty); }
         set { SetValue(LinkProperty, value); }
      }
      public static readonly DependencyProperty LinkProperty = DependencyProperty.Register(nameof(Link), typeof(string), typeof(Hyperlink), new PropertyMetadata(string.Empty));
      #endregion DP: Link

      #endregion Dependency Properties


      protected override void OnClick()
      {
         base.OnClick();
         if (string.IsNullOrEmpty(Link))
         {
            return;
         }

         if (!TryGetLaunchUri(Link, out Uri uri))
         {
            UrbanTrace.Warn("Hyperlink", "Link was not launched because it is not an absolute http, https or mailto address.");
            return;
         }

         try
         {
            ProcessStartInfo sInfo = new ProcessStartInfo(uri.AbsoluteUri)
            {
               UseShellExecute = true
            };

            Process.Start(sInfo);
         }
         catch (Win32Exception e)
         {
            UrbanTrace.Warn("Hyperlink", "Link could not be launched: " + e.Message);
         }
         catch (InvalidOperationException e)
         {
            UrbanTrace.Warn("Hyperlink", "Link could not be launched: " + e.Message);
         }
      }

      internal static bool TryGetLaunchUri(string link, out Uri uri)
      {
         uri = null;
         if (string.IsNullOrWhiteSpace(link) || !Uri.TryCreate(link, UriKind.Absolute, out Uri parsed))
         {
            return false;
         }

         string scheme = parsed.Scheme;
         if (scheme != Uri.UriSchemeHttp && scheme != Uri.UriSchemeHttps && scheme != Uri.UriSchemeMailto)
         {
            return false;
         }

         uri = parsed;
         return true;
      }
   }
}
