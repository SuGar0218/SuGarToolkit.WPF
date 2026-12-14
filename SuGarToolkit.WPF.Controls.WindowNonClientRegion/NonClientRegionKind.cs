namespace SuGarToolkit.WPF.Controls.WindowNonClientRegion;

/// <summary>
/// Return values of the WM_NCHITTEST window message handler.
/// <br/>
/// <a href="https://learn.microsoft.com/en-us/windows/win32/inputdev/wm-nchittest" />
/// </summary>
public enum NonClientRegionKind
{
    /// <summary>
    /// HTNOWHERE
    /// </summary>
    None = 0,

    /// <summary>
    /// HTCLIENT
    /// </summary>
    Client = 1,

    /// <summary>
    /// HTCAPTION
    /// </summary>
    TitleBar = 2,

    /// <summary>
    /// HTSYSMENU
    /// </summary>
    SystemMenu = 3,

    /// <summary>
    /// HTGROWBOX
    /// </summary>
    GrowBox = 4,

    /// <summary>
    /// HTMENU
    /// </summary>
    Menu = 5,

    /// <summary>
    /// HTHSCROLL
    /// </summary>
    HorizontalScrollBar = 6,

    /// <summary>
    /// HTVSCROLL
    /// </summary>
    VerticalScrollBar = 7,

    /// <summary>
    /// HTMINBUTTON
    /// </summary>
    MinimizeButton = 8,

    /// <summary>
    /// HTMAXBUTTON
    /// </summary>
    MaximizeButton = 9,

    /// <summary>
    /// HTLEFT
    /// </summary>
    LeftResizeBorder = 10,

    /// <summary>
    /// HTRIGHT
    /// </summary>
    RightResizeBorder = 11,

    /// <summary>
    /// HTTOP
    /// </summary>
    TopResizeBorder = 12,

    /// <summary>
    /// HTTOPLEFT
    /// </summary>
    TopLeftCorner = 13,

    /// <summary>
    /// HTTOPRIGHT
    /// </summary>
    TopRightCorner = 14,

    /// <summary>
    /// HTBOTTOM
    /// </summary>
    BottomResizeBorder = 15,

    /// <summary>
    /// HTBOTTOMLEFT
    /// </summary>
    BottomLeftCorner = 16,

    /// <summary>
    /// HTBOTTOMRIGHT
    /// </summary>
    BottomRightCorner = 17,

    /// <summary>
    /// HTBORDER
    /// </summary>
    UnresizableBorder = 18,

    /// <summary>
    /// HTCLOSE
    /// </summary>
    CloseButton = 20,

    /// <summary>
    /// HTHELP
    /// </summary>
    HelpButton = 21,

    /// <summary>
    /// HTTRANSPARENT
    /// </summary>
    Transparent = -1,

    /// <summary>
    /// HTERROR
    /// </summary>
    Error = -2
}
