using System.Windows;
using System.Windows.Input;

namespace SuGarToolkit.WPF.GalleryApp;

public partial class SampleCustomNonClientRegionWindow : Window
{
    public SampleCustomNonClientRegionWindow()
    {
        InitializeComponent();
    }

    private void OnMaximizeButtonClick(object sender, RoutedEventArgs e)
    {
        if (WindowState == WindowState.Maximized)
        {
            WindowState = WindowState.Normal;
        }
        else
        {
            WindowState = WindowState.Maximized;
        }
    }

    private void OnMinimizeButtonClick(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void OnCloseButtonClick(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
