using Microsoft.Xaml.Behaviors;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace DigitalBattleMap.UIElements;

/// <summary>
/// Selects the whole value of a text box when it is clicked, gets the focus or is applied with Enter, so typing replaces
/// the value. A part of the value can still be selected by dragging.
/// </summary>
public class SelectAllBehavior : Behavior<TextBox>
{
    private MouseButtonEventHandler _mouseUpHandler;

    protected override void OnAttached()
    {
        base.OnAttached();
        _mouseUpHandler = MouseUp;

        // The text box handles the mouse event itself, the selection has to be made after that
        AssociatedObject.AddHandler(UIElement.MouseLeftButtonUpEvent, _mouseUpHandler, true);
        AssociatedObject.GotKeyboardFocus += GotKeyboardFocus;
        AssociatedObject.KeyUp += KeyUp;
    }

    protected override void OnDetaching()
    {
        base.OnDetaching();
        AssociatedObject.RemoveHandler(UIElement.MouseLeftButtonUpEvent, _mouseUpHandler);
        AssociatedObject.GotKeyboardFocus -= GotKeyboardFocus;
        AssociatedObject.KeyUp -= KeyUp;
    }

    private void MouseUp(object sender, MouseButtonEventArgs e)
    {
        if (AssociatedObject.SelectionLength == 0)
        {
            AssociatedObject.SelectAll();
        }
    }

    private void GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        AssociatedObject.SelectAll();
    }

    private void KeyUp(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            AssociatedObject.SelectAll();
        }
    }
}
