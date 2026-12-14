using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace SuGarToolkit.WPF.Controls.WindowNonClientRegion;

internal class NonClientElementStateController
{
    public FrameworkElement? MouseOverElement
    {
        get;
        set
        {
            if (field == value)
                return;

            if (field is not null)
            {
                NonClientRegion.SetIsPressed(field, false);
                NonClientRegion.SetIsMouseOver(field, false);
            }
            field = value;
            if (field is not null)
            {
                NonClientRegion.SetIsMouseOver(field, true);
            }
            _pressedElement = null;
        }
    }

    public void MouseDown()
    {
        if (MouseOverElement is null)
            return;

        NonClientRegion.SetIsPressed(MouseOverElement, true);
        _pressedElement = MouseOverElement;
    }

    public void MouseUp()
    {
        if (MouseOverElement is null)
            return;

        NonClientRegion.SetIsPressed(MouseOverElement, false);
        if (_pressedElement == MouseOverElement && _pressedElement is ButtonBase button)
        {
            button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
            if (button.Command is not null && button.Command.CanExecute(button.CommandParameter))
            {
                if (button.Command is RoutedCommand routedCommand)
                {
                    routedCommand.Execute(button.CommandParameter, button.CommandTarget ?? button);
                }
                else
                {
                    button.Command.Execute(button.CommandParameter);
                }
            }
        }
        _pressedElement = null;
    }

    private FrameworkElement? _pressedElement;
}
