using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using UrbanUI.WPF.Diagnostics;
using UrbanUI.WPF.Win32.Helper;
using UrbanUI.WPF.Win32.Interop.Methods;
using UrbanUI.WPF.Win32.Interop.Values;
using static UrbanUI.WPF.Win32.Interop.Structs.InteropStructs;

namespace UrbanUI.WPF.Win32.WinApi
{
   public class NativeWindowInterop
   {
      private UrbanUI.WPF.Controls.UrbanWindow _windowSource;
      private Button _minimizeButton, _maximizeButton, _restoreButton, _closeButton;


      private WindowHelper.ButtonType _newButtonMouseEntered = WindowHelper.ButtonType.NONE;
      private WindowHelper.ButtonType _lastButtonMouseLeave = WindowHelper.ButtonType.NONE;
      private WindowHelper.ButtonType _lastButtonMouseDown = WindowHelper.ButtonType.NONE;
      private bool _newButtonMouseEnteredAlreadyTriggered = true;
      private bool _lastButtonMouseLeaveAlreadyTriggered = true;
      private bool _continueButtonInvocation = false;

      internal IntPtr Hwnd { get; set; }
      private bool _isHookInitialized = false;

      internal NativeWindowInterop(UrbanUI.WPF.Controls.UrbanWindow window)
      {
         this._windowSource = window;
         this.Hwnd = this._windowSource.EnsureHandle();
         _isHookInitialized = true;
      }

      internal bool IsHookInitialized()
      {
         return _isHookInitialized;
      }

      public void AddContextMenuHook(Button minimizeButton, Button maximizeButton, Button restoreButton, Button closeButton)
      {
         if (IsHookInitialized())
         {
            this._minimizeButton = minimizeButton;
            this._maximizeButton = maximizeButton;
            this._restoreButton = restoreButton;
            this._closeButton = closeButton;

            if (minimizeButton == null || maximizeButton == null || restoreButton == null || closeButton == null)
            {
               UrbanTrace.Verbose("Window", "One or more caption buttons are missing; caption button hit testing is limited.");
            }


            this._windowSource?.GetHwndSource(this.Hwnd)?.AddHook(this.HwndSourceHook);
            RemoveSystemMenuStyle();
         }
         else
            throw new Exception("Window Handle is not initialized yet.");
      }

      internal IntPtr HwndSourceHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
      {
         switch (msg)
         {
            case InteropValues.WM_NCHITTEST:
               var buttonType = GetButtonType(lParam);
               IntPtr returnPtr = IntPtr.Zero;

               if (buttonType != _newButtonMouseEntered)
               {
                  if (buttonType != WindowHelper.ButtonType.NONE)
                     _newButtonMouseEnteredAlreadyTriggered = false;

                  if (_newButtonMouseEntered != WindowHelper.ButtonType.NONE)
                     _lastButtonMouseLeaveAlreadyTriggered = false;

                  _lastButtonMouseLeave = _newButtonMouseEntered;
                  _newButtonMouseEntered = buttonType;
               }

               if (_lastButtonMouseDown != _newButtonMouseEntered)
                  _continueButtonInvocation = false;

               switch (buttonType)
               {
                  case WindowHelper.ButtonType.MINIMIZEBUTTON:
                     returnPtr = new IntPtr(InteropValues.HTMINBUTTON);
                     break;
                  case WindowHelper.ButtonType.CLOSEBUTTON:
                     returnPtr = new IntPtr(InteropValues.HTCLOSE);
                     break;
                  case WindowHelper.ButtonType.MAXIMIZEBUTTON:
                  case WindowHelper.ButtonType.RESTOREBUTTON:
                     if (OSVersionHelper.IsWindows11_OrGreater && this._windowSource.ResizeMode != ResizeMode.NoResize && this._windowSource.ResizeMode != ResizeMode.CanMinimize)
                     {
                        returnPtr = new IntPtr(InteropValues.HTMAXBUTTON);
                     }
                     break;
               }

               // In the immersive and tab styles, empty title bar space is the caption, so Windows moves, snaps and maximizes the window.
               if (buttonType == WindowHelper.ButtonType.NONE && this._windowSource.HitTestTitleBarAtScreenPoint(lParam) == UrbanUI.WPF.Controls.Window.TitleBarHit.Caption)
                  returnPtr = new IntPtr(InteropValues.HTCAPTION);

               if (!_lastButtonMouseLeaveAlreadyTriggered)
               {
                  var button = GetButton(_lastButtonMouseLeave);
                  MouseEventArgs mouseEventArgs = new MouseEventArgs(Mouse.PrimaryDevice, 0);
                  mouseEventArgs.RoutedEvent = Mouse.MouseLeaveEvent;
                  _lastButtonMouseLeaveAlreadyTriggered = true;
                  button?.RaiseEvent(mouseEventArgs);
               }
               if (!_newButtonMouseEnteredAlreadyTriggered)
               {
                  var button = GetButton(_newButtonMouseEntered);
                  MouseEventArgs mouseEventArgs = new MouseEventArgs(Mouse.PrimaryDevice, 0);
                  mouseEventArgs.RoutedEvent = Mouse.MouseEnterEvent;
                  _newButtonMouseEnteredAlreadyTriggered = true;
                  button?.RaiseEvent(mouseEventArgs);

               }

               if (returnPtr != IntPtr.Zero)
               {
                  handled = true;
                  return returnPtr;
               }
               else
                  handled = false;
               break;

            case InteropValues.WM_NCLBUTTONDOWN:
               var buttonType_mousedown = GetButtonType(lParam);
               _lastButtonMouseDown = buttonType_mousedown;
               if (buttonType_mousedown != WindowHelper.ButtonType.NONE)
               {
                  handled = true;
                  _continueButtonInvocation = true;
               }
               else
                  handled = false;
               break;

            case InteropValues.WM_NCLBUTTONUP:
               var buttonType_mouseup = GetButton(_lastButtonMouseDown);
               if (_continueButtonInvocation)
               {
                  _continueButtonInvocation = false;
                  if (buttonType_mouseup != null)
                  {
                     IInvokeProvider invokeProv = new ButtonAutomationPeer(buttonType_mouseup).GetPattern(PatternInterface.Invoke) as IInvokeProvider;
                     invokeProv?.Invoke();
                     handled = true;
                  }
                  else
                     handled = false;
               }
               else
                  handled = false;
               break;

            case InteropValues.WM_NCRBUTTONUP:
               // Right-clicking empty title bar space in the immersive and tab styles opens the system menu at the pointer.
               if (wParam.ToInt32() == InteropValues.HTCAPTION && this._windowSource.TitleBarStyle != UrbanUI.WPF.Controls.Window.WindowTitleBarStyle.Standard)
               {
                  Point menuPoint = WindowGeometry.DecodeScreenPoint(lParam);
                  ShowSystemMenu(new POINT { X = (int)menuPoint.X, Y = (int)menuPoint.Y });
                  handled = true;
               }
               else
                  handled = false;
               break;

            case InteropValues.WM_GETMINMAXINFO:
               ScreenHelper.WmGetMinMaxInfo(hwnd, lParam, this._windowSource);
               handled = true;
               break;

            case InteropValues.WM_SIZE:
               if (wParam.ToInt32() == InteropValues.SIZE_MAXIMIZED)
               {
                  this._windowSource?.UpdateMaximizedPadding();
               }
               ForceNativeWindowRedraw();
               break;
            case InteropValues.WM_STYLECHANGING:
               // WPF re-applies WS_SYSMENU whenever WindowStyle or ResizeMode changes, which brings back the
               // native caption buttons behind a translucent backdrop. Strip it before the change lands.
               if (wParam.ToInt32() == InteropValues.GWL_STYLE)
               {
                  int styleNew = Marshal.ReadInt32(lParam, 4);
                  if ((styleNew & InteropValues.WS_SYSMENU) != 0)
                     Marshal.WriteInt32(lParam, 4, styleNew & ~InteropValues.WS_SYSMENU);
               }
               handled = false;
               break;

            case InteropValues.WM_SYSCHAR:
               // Without WS_SYSMENU the default Alt+Space handling is gone, so open the system menu ourselves.
               if (wParam.ToInt32() == ' ')
               {
                  Point anchor = this._windowSource.PointToScreen(new Point(0, 32));
                  ShowSystemMenu(new POINT { X = (int)anchor.X, Y = (int)anchor.Y });
                  handled = true;
               }
               break;

            case InteropValues.WM_SETTINGCHANGE:
            case InteropValues.WM_THEMECHANGED:
            case InteropValues.WM_DWMCOMPOSITIONCHANGED:
               this._windowSource?.QueueBackdropRefresh();
               handled = false;
               break;

            case InteropValues.WM_ENTERSIZEMOVE:
               // DragMove and edge resizing both run the modal move loop; use a lighter material while it runs.
               this._windowSource?.OnSizeMoveChanged(true);
               handled = false;
               break;

            case InteropValues.WM_EXITSIZEMOVE:
               this._windowSource?.OnSizeMoveChanged(false);
               handled = false;
               break;

            default:
               handled = false;
               break;
         }
         return IntPtr.Zero;
      }

      private WindowHelper.ButtonType GetButtonType(IntPtr lParam)
      {
         Point point = WindowGeometry.DecodeScreenPoint(lParam);
         var _buttonMaximize = this._windowSource.ResizeMode == ResizeMode.CanMinimize ? null : (this._windowSource.WindowState == WindowState.Maximized ? this._restoreButton : this._maximizeButton);
         var _buttonMinimize = this._windowSource.ResizeMode == ResizeMode.NoResize ? null : this._minimizeButton;
         var _buttonClose = this._closeButton;
         if (WindowGeometry.GetDeviceRect(_buttonMaximize).Contains(point))
         {
            return this._windowSource.WindowState == WindowState.Maximized ? WindowHelper.ButtonType.RESTOREBUTTON : WindowHelper.ButtonType.MAXIMIZEBUTTON;
         }
         else if (WindowGeometry.GetDeviceRect(_buttonMinimize).Contains(point))
         {
            return WindowHelper.ButtonType.MINIMIZEBUTTON;
         }
         else if (WindowGeometry.GetDeviceRect(_buttonClose).Contains(point))
         {
            return WindowHelper.ButtonType.CLOSEBUTTON;
         }
         else
            return WindowHelper.ButtonType.NONE;
      }
      private Button GetButton(WindowHelper.ButtonType buttonType)
      {
         switch (buttonType)
         {
            case WindowHelper.ButtonType.MINIMIZEBUTTON:
               return this._minimizeButton;
            case WindowHelper.ButtonType.CLOSEBUTTON:
               return this._closeButton;
            case WindowHelper.ButtonType.MAXIMIZEBUTTON:
               return this._maximizeButton;
            case WindowHelper.ButtonType.RESTOREBUTTON:
               return this._restoreButton;
            default:
               return null;
         }
      }

      public bool IsOnClientArea(IntPtr hWnd, uint uMsg, IntPtr wParam, IntPtr lParam)
      {
         if (uMsg == InteropValues.WM_NCHITTEST)
         {
            if (InteropMethods.DefWindowProc(hWnd, uMsg, wParam, lParam).ToInt32() == InteropValues.HTCLIENT)
            {
               return true;
            }
         }

         return false;
      }

      /// <summary>
      /// Clears WS_SYSMENU so DWM stops drawing its own caption buttons once the frame is extended into
      /// the client area. The system menu is still reachable through <see cref="ShowSystemMenu"/>.
      /// </summary>
      internal void RemoveSystemMenuStyle()
      {
         if (this.Hwnd == IntPtr.Zero)
            return;
         int style = InteropMethods.GetWindowLong(this.Hwnd, InteropValues.GWL_STYLE);
         if ((style & InteropValues.WS_SYSMENU) == 0)
            return;
         InteropMethods.SetWindowLong(this.Hwnd, InteropValues.GWL_STYLE, style & ~InteropValues.WS_SYSMENU);
         ForceNativeWindowRedraw();
      }

      internal void ShowSystemMenu(POINT deviceScreenPoint)
      {
         if (this.Hwnd == IntPtr.Zero)
            return;
         IntPtr menu = InteropMethods.GetSystemMenu(this.Hwnd, false);
         if (menu == IntPtr.Zero)
            return;
         int command = InteropMethods.TrackPopupMenuEx(menu, InteropValues.TPM_LEFTBUTTON | InteropValues.TPM_RETURNCMD, deviceScreenPoint.X, deviceScreenPoint.Y, this.Hwnd, IntPtr.Zero);
         if (command != 0)
         {
            InteropMethods.PostMessage(this.Hwnd, InteropValues.WM_SYSCOMMAND, new IntPtr(command), IntPtr.Zero);
         }
      }
      internal void ForceNativeWindowRedraw()
      {
         if (IsHookInitialized())
         {
            const uint SwpFlags = InteropValues.SWP_FRAMECHANGED | InteropValues.SWP_NOSIZE | InteropValues.SWP_NOMOVE | InteropValues.SWP_NOZORDER | InteropValues.SWP_NOOWNERZORDER | InteropValues.SWP_NOACTIVATE;
            InteropMethods.SetWindowPos(this.Hwnd, default, 0, 0, 0, 0, SwpFlags);
            InteropMethods.RedrawWindow(this.Hwnd, IntPtr.Zero, IntPtr.Zero, InteropValues.RDW_INVALIDATE | InteropValues.RDW_UPDATENOW | InteropValues.RDW_FRAME);
         }
      }

      internal void Dispose()
      {
         if (IsHookInitialized() && this._windowSource != null)
         {
            this._windowSource?.GetHwndSource(this.Hwnd)?.RemoveHook(this.HwndSourceHook);
            this.Hwnd = default;
            this._windowSource = null;
         }
      }

   }



}
