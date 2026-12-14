
using System.Runtime.CompilerServices;
using System.Windows;

namespace SuGarToolkit.WPF.Controls.WindowNonClientRegion;

public sealed partial class NonClientRegion
{
    public const NonClientRegionKind DefaultKind = NonClientRegionKind.Client;

    public static NonClientRegionKind GetKind(FrameworkElement target) => (NonClientRegionKind)target.GetValue(KindProperty);
    public static void SetKind(FrameworkElement target, NonClientRegionKind value) => target.SetValue(KindProperty, value);

    /// <summary>
    /// The kind of non-client region, corresponding to the return value of the WM_NCHITTEST window message handler.
    /// The default value is <see cref="NonClientRegionKind.Client"/>, which indicates that the region is normal client area.
    /// <br/>
    /// <a href="https://learn.microsoft.com/en-us/windows/win32/inputdev/wm-nchittest" />
    /// </summary>
    /// <remarks>
    /// The NonClientRegion.Kind attached property is registered with the FrameworkPropertyMetadataOptions.Inherits flag,
    /// so if an element has NonClientRegion.Kind set, its child elements will inherit the property value.
    /// </remarks>
    public static readonly DependencyProperty KindProperty = DependencyProperty.RegisterAttached(
        "Kind",
        typeof(NonClientRegionKind),
        typeof(NonClientRegion),
        new FrameworkPropertyMetadata(
            DefaultKind,
            FrameworkPropertyMetadataOptions.Inherits | FrameworkPropertyMetadataOptions.SubPropertiesDoNotAffectRender,
            OnKindChanged)
    );

    private static async void OnKindChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        NonClientRegionKind kind = (NonClientRegionKind)e.NewValue;
        FrameworkElement target = (FrameworkElement)d;
        if (kind == DefaultKind)
        {
            Uninitialize(target);
        }
        else
        {
            Initialize(target);
        }
    }

    public static bool GetIsMouseOver(FrameworkElement target) => (bool)target.GetValue(IsMouseOverProperty);
    public static void SetIsMouseOver(FrameworkElement target, bool value) => target.SetValue(IsMouseOverProperty, value);

    public static readonly DependencyProperty IsMouseOverProperty = DependencyProperty.RegisterAttached(
        "IsMouseOver",
        typeof(bool),
        typeof(NonClientRegion),
        new PropertyMetadata(default(bool))
    );

    public static bool GetIsPressed(FrameworkElement target) => (bool)target.GetValue(IsPressedProperty);
    public static void SetIsPressed(FrameworkElement target, bool value) => target.SetValue(IsPressedProperty, value);

    public static readonly DependencyProperty IsPressedProperty = DependencyProperty.RegisterAttached(
        "IsPressed",
        typeof(bool),
        typeof(NonClientRegion),
        new PropertyMetadata(default(bool))
    );

    private static void Initialize(FrameworkElement target)
    {
        target.Loaded += OnLoaded;
        target.Unloaded += OnUnloaded;
        if (target.IsLoaded)
        {
            InitializeOwnerWindow(target);
        }
    }

    private static void Uninitialize(FrameworkElement target)
    {
        target.Loaded -= OnLoaded;
        target.Unloaded -= OnUnloaded;
        Window window = Window.GetWindow(target);
        if (window is not null && _nonClientRegionHandlers.TryGetValue(window, out NonClientHitTestHandler? handler))
        {
            handler.RemoveElement(target);
        }
    }

    private static void OnLoaded(object sender, RoutedEventArgs e)
    {
        FrameworkElement target = (FrameworkElement)sender;
        InitializeOwnerWindow(target);
    }

    private static void OnUnloaded(object sender, RoutedEventArgs e)
    {
        FrameworkElement target = (FrameworkElement)sender;
        UninitializeOwnerWindow(target);
    }

    private static void InitializeOwnerWindow(FrameworkElement target)
    {
        Window window = Window.GetWindow(target);
        _ownerWindows.AddOrUpdate(target, window);
        if (!_nonClientRegionHandlers.TryGetValue(window, out NonClientHitTestHandler? handler))
        {
            handler = new NonClientHitTestHandler(window);
            _nonClientRegionHandlers.Add(window, handler);
        }
        if (GetKind(target) == DefaultKind)
        {
            handler.RemoveElement(target);
        }
        else
        {
            handler.AddElement(target);
        }
    }

    private static void UninitializeOwnerWindow(FrameworkElement target)
    {
        if (!_ownerWindows.TryGetValue(target, out Window? window))
            return;

        if (!_nonClientRegionHandlers.TryGetValue(window, out NonClientHitTestHandler? handler))
            return;

        handler.RemoveElement(target);
    }

    private static readonly ConditionalWeakTable<Window, NonClientHitTestHandler> _nonClientRegionHandlers = [];
    private static readonly ConditionalWeakTable<FrameworkElement, Window> _ownerWindows = [];
}
