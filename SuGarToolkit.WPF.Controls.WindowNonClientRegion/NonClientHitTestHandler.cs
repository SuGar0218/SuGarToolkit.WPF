using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Interop;

using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.UI.WindowsAndMessaging;

namespace SuGarToolkit.WPF.Controls.WindowNonClientRegion;

/// <summary>
/// Handles window messages about non-client region.
/// </summary>
internal sealed partial class NonClientHitTestHandler
{
    public NonClientHitTestHandler(Window window)
    {
        _window = window;
        if (!InitializeHwndSource())
        {
            window.SourceInitialized += OnWindowSourceInitialized;
        }
    }

    private nint _hwnd;
    private HwndSource? _hwndSource;
    private readonly Window _window;
    private readonly HashSet<FrameworkElement> _nonClientElements = [];
    private readonly NonClientElementStateController _nonClientElementStateController = new();

    public void AddElement(FrameworkElement element)
    {
        _nonClientElements.Add(element);
    }

    public void RemoveElement(FrameworkElement element)
    {
        _nonClientElements.Remove(element);
    }

    private void OnWindowSourceInitialized(object? sender, EventArgs e)
    {
        Window window = (Window)sender!;
        window.SourceInitialized -= OnWindowSourceInitialized;
        InitializeHwndSource();
    }

    private bool InitializeHwndSource()
    {
        _hwnd = new WindowInteropHelper(_window).Handle;
        if (_hwnd == nint.Zero)
            return false;

        _hwndSource = HwndSource.FromHwnd(_hwnd);
        _hwndSource?.AddHook(OnWindowMessage);
        return _hwndSource is not null;
    }

    private nint OnWindowMessage(nint hwnd, int msg, nint wParam, nint lParam, ref bool handled)
    {
        FrameworkElement? mouseOverElement;
        switch ((uint)msg)
        {
            case PInvoke.WM_NCHITTEST:
                mouseOverElement = GetMouseOverElement(lParam);
                if (mouseOverElement is not null && mouseOverElement.IsEnabled)
                {
                    handled = true;
                    _nonClientElementStateController.MouseOverElement = mouseOverElement;
                    return (nint)NonClientRegion.GetKind(mouseOverElement);
                }
                else
                {
                    _nonClientElementStateController.MouseOverElement = null;
                }
                break;

            case PInvoke.WM_NCMOUSEMOVE:
                mouseOverElement = GetMouseOverElement(lParam);
                if (mouseOverElement is not null && mouseOverElement.IsEnabled)
                {
                    _nonClientElementStateController.MouseOverElement = mouseOverElement;
                }
                else
                {
                    _nonClientElementStateController.MouseOverElement = null;
                }
                break;

            case PInvoke.WM_NCLBUTTONDOWN:
                mouseOverElement = GetMouseOverElement(lParam);
                if (mouseOverElement is not null && mouseOverElement.IsEnabled)
                {
                    handled = IsCaptionButton(mouseOverElement);
                    _nonClientElementStateController.MouseDown();
                    if (NonClientRegion.GetKind(mouseOverElement) == NonClientRegionKind.SystemMenu)
                    {
                        // Although we returned NonClientRegionKind.SystemMenu, it does not show system menu.
                        // But if show system menu in this way, double click will not close the window.
                        ShowSystemMenu(mouseOverElement);
                    }
                }
                break;

            case PInvoke.WM_NCLBUTTONUP:
                mouseOverElement = GetMouseOverElement(lParam);
                if (mouseOverElement is not null && mouseOverElement.IsEnabled)
                {
                    handled = IsCaptionButton(mouseOverElement);
                    _nonClientElementStateController.MouseUp();
                }
                break;

            case PInvoke.WM_NCMOUSELEAVE:
                handled = PInvoke.DwmDefWindowProc(new HWND(hwnd), (uint)msg, new WPARAM((nuint)wParam), new LPARAM(lParam), out LRESULT lResult);
                _nonClientElementStateController.MouseOverElement = null;
                break;
        }
        return nint.Zero;
    }

    private unsafe void ShowSystemMenu(FrameworkElement placementTarget)
    {
        HWND hwnd = new(_hwnd);
        Point menuPosition = placementTarget.PointToScreen(new Point(0, placementTarget.ActualHeight));
        int cmd = PInvoke.TrackPopupMenu(
            PInvoke.GetSystemMenu(hwnd, bRevert: false),
            TRACK_POPUP_MENU_FLAGS.TPM_LEFTALIGN | TRACK_POPUP_MENU_FLAGS.TPM_TOPALIGN | TRACK_POPUP_MENU_FLAGS.TPM_RETURNCMD,
            (int)menuPosition.X,
            (int)menuPosition.Y,
            nReserved: 0,
            hwnd,
            null);
        PInvoke.PostMessage(new HWND(_hwnd), PInvoke.WM_SYSCOMMAND, new WPARAM((nuint)cmd), new LPARAM());
    }

    private FrameworkElement? GetMouseOverElement(nint lParam)
    {
        Point pointerScreenPosition = new(GET_X_LPARAM(lParam), GET_Y_LPARAM(lParam));
        Point pointerWindowPosition = _window.PointFromScreen(pointerScreenPosition);
        if (_window.InputHitTest(pointerWindowPosition) is DependencyObject hit)
        {
            return _nonClientElements.FirstOrDefault(element => NonClientRegion.GetKind(element) != NonClientRegionKind.Client && (element == hit || element.IsAncestorOf(hit)));
        }
        return null;
    }

    /// <summary>
    /// If a non-client region is caption button, we should mark it handled,
    /// otherwise Windows will draw a Win98 styled caption button.
    /// </summary>
    private static bool IsCaptionButton(FrameworkElement frameworkElement)
    {
        NonClientRegionKind kind = NonClientRegion.GetKind(frameworkElement);
        return kind == NonClientRegionKind.MinimizeButton
            || kind == NonClientRegionKind.MaximizeButton
            || kind == NonClientRegionKind.CloseButton
            || kind == NonClientRegionKind.HelpButton;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static nint GET_X_LPARAM(nint lParam) => lParam & 0xFFFF;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static nint GET_Y_LPARAM(nint lParam) => (lParam >> 16) & 0xFFFF;
}
