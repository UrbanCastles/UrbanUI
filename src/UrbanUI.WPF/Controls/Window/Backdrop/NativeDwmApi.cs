using System;
using System.Runtime.InteropServices;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Win32.Interop.Methods;
using UrbanUI.WPF.Win32.Interop.Values;
using static UrbanUI.WPF.Win32.Interop.Structs.InteropStructs;
namespace UrbanUI.WPF.Controls.Window
{
   /// <summary>
   /// <see cref="IDwmApi"/> backed by dwmapi.dll and user32.dll.
   /// </summary>
   internal sealed class NativeDwmApi : IDwmApi
   {
      private const int E_FAIL = unchecked((int)0x80004005);

      internal static readonly NativeDwmApi Instance = new NativeDwmApi();

      private NativeDwmApi()
      {
      }

      public int SetWindowAttribute(IntPtr hwnd, int attribute, int value)
      {
         try
         {
            return InteropMethods.DwmSetWindowAttribute(hwnd, attribute, ref value, sizeof(int));
         }
         catch (Exception ex) when (ex is EntryPointNotFoundException || ex is DllNotFoundException)
         {
            UrbanTrace.Verbose("Backdrop", "DwmSetWindowAttribute is not available: " + ex.Message);
            return E_FAIL;
         }
      }

      public bool SetAccentPolicy(IntPtr hwnd, int accentState, int accentFlags, uint gradientColorAbgr)
      {
         IntPtr policyPtr = IntPtr.Zero;
         try
         {
            var policy = new ACCENT_POLICY
            {
               AccentState = accentState,
               AccentFlags = accentFlags,
               GradientColor = gradientColorAbgr,
               AnimationId = 0
            };
            int size = Marshal.SizeOf(typeof(ACCENT_POLICY));
            policyPtr = Marshal.AllocHGlobal(size);
            Marshal.StructureToPtr(policy, policyPtr, false);
            var data = new WINDOWCOMPOSITIONATTRIBDATA
            {
               Attribute = InteropValues.WCA_ACCENT_POLICY,
               Data = policyPtr,
               SizeOfData = size
            };
            return InteropMethods.SetWindowCompositionAttribute(hwnd, ref data);
         }
         catch (Exception ex) when (ex is EntryPointNotFoundException || ex is DllNotFoundException)
         {
            UrbanTrace.Verbose("Backdrop", "SetWindowCompositionAttribute is not available: " + ex.Message);
            return false;
         }
         finally
         {
            if (policyPtr != IntPtr.Zero)
            {
               Marshal.FreeHGlobal(policyPtr);
            }
         }
      }

      public int ExtendFrameIntoClientArea(IntPtr hwnd, int left, int right, int top, int bottom)
      {
         var margins = new MARGINS { cxLeftWidth = left, cxRightWidth = right, cyTopHeight = top, cyBottomHeight = bottom };
         try
         {
            return InteropMethods.DwmExtendFrameIntoClientArea(hwnd, ref margins);
         }
         catch (Exception ex) when (ex is EntryPointNotFoundException || ex is DllNotFoundException)
         {
            UrbanTrace.Verbose("Backdrop", "DwmExtendFrameIntoClientArea is not available: " + ex.Message);
            return E_FAIL;
         }
      }

      public int EnableBlurBehind(IntPtr hwnd, bool enable)
      {
         IntPtr region = IntPtr.Zero;
         try
         {
            var blur = new DWM_BLURBEHIND { dwFlags = InteropValues.DWM_BB_ENABLE, fEnable = enable ? 1 : 0 };
            if (enable)
            {
               // The single pixel at -1,-1 lies outside the client area, so DWM blurs nothing and only honors the pixel alpha.
               region = InteropMethods.CreateRectRgn(0, 0, -1, -1);
               if (region == IntPtr.Zero)
               {
                  return E_FAIL;
               }
               blur.dwFlags |= InteropValues.DWM_BB_BLURREGION;
               blur.hRgnBlur = region;
            }
            return InteropMethods.DwmEnableBlurBehindWindow(hwnd, ref blur);
         }
         catch (Exception ex) when (ex is EntryPointNotFoundException || ex is DllNotFoundException)
         {
            UrbanTrace.Verbose("Backdrop", "DwmEnableBlurBehindWindow is not available: " + ex.Message);
            return E_FAIL;
         }
         finally
         {
            if (region != IntPtr.Zero)
            {
               InteropMethods.DeleteObject(region);
            }
         }
      }
   }
}