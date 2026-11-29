using System;
using System.Runtime.InteropServices;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Win32.Interop.Methods;
using UrbanUI.WPF.Win32.Interop.Structs;
using UrbanUI.WPF.Win32.Interop.Values;
namespace UrbanUI.WPF.Win32.Helper
{
   internal static class OSVersionHelper
   {
      internal static readonly Version Win10 = new Version(10, 0, 10240);
      internal static readonly Version Win10_1803 = new Version(10, 0, 17134);
      internal static readonly Version Win10_1809 = new Version(10, 0, 17763);
      internal static readonly Version Win10_20H1 = new Version(10, 0, 19041);
      internal static readonly Version Win11 = new Version(10, 0, 22000);
      internal static readonly Version Win11_22H2 = new Version(10, 0, 22621);
      internal static readonly Version OSVersion = GetOSVersion();
      public static bool IsWindowsNT { get; } = Environment.OSVersion.Platform == PlatformID.Win32NT;
      public static bool IsWindows11_OrGreater { get; } = IsWindowsNT && IsWin11OrGreater(OSVersion);
      internal static bool IsWin10OrGreater(Version version) => version >= Win10;
      internal static bool IsWin10_1803OrGreater(Version version) => version >= Win10_1803;
      internal static bool IsWin10_1809OrGreater(Version version) => version >= Win10_1809;
      internal static bool IsWin10_20H1OrGreater(Version version) => version >= Win10_20H1;
      internal static bool IsWin11OrGreater(Version version) => version >= Win11;
      internal static bool IsWin11_22H2OrGreater(Version version) => version >= Win11_22H2;
      public static Version GetOSVersion()
      {
         var osv = new InteropStructs.RTL_OSVERSIONINFOEX();
#if !NET5_0_OR_GREATER
         osv.dwOSVersionInfoSize = (uint)Marshal.SizeOf(osv);
#endif
         int status = InteropMethods.RtlGetVersion(out osv);
         if (status != 0)
         {
            UrbanTrace.Verbose("OSVersion", "RtlGetVersion failed with status 0x" + status.ToString("X8") + ".");
            return new Version(0, 0);
         }
         return new Version((int)osv.dwMajorVersion, (int)osv.dwMinorVersion, (int)osv.dwBuildNumber, (int)osv.dwRevision);
      }
   }
}
