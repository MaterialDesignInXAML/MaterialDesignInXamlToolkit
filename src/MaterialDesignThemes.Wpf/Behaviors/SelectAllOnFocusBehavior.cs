using Microsoft.Xaml.Behaviors;

namespace MaterialDesignThemes.Wpf.Behaviors;

/// <summary>
/// Selects all text in a <see cref="TextBox"/> when it receives focus, so typing replaces the current text.
/// Can be attached to a <see cref="TextBox"/>, or to a control containing one, such as <see cref="NumericUpDown"/>.
/// </summary>
public class SelectAllOnFocusBehavior : Behavior<FrameworkElement>
{
    protected override void OnAttached()
    {
        base.OnAttached();
        AssociatedObject.GotFocus += AssociatedObjectOnGotFocus;
        if (AssociatedObject.IsKeyboardFocusWithin && Keyboard.FocusedElement is TextBoxBase textBox)
        {
            SelectAllDeferred(textBox);
        }
    }

    protected override void OnDetaching()
    {
        if (AssociatedObject is { } associatedObject)
        {
            associatedObject.GotFocus -= AssociatedObjectOnGotFocus;
        }
        base.OnDetaching();
    }

    private static void AssociatedObjectOnGotFocus(object sender, RoutedEventArgs e)
    {
        // GotFocus bubbles, so the original source is the TextBox even when it is nested in the associated object's template.
        if (e.OriginalSource is TextBoxBase textBox)
        {
            SelectAllDeferred(textBox);
        }
    }

    // When focus comes from a mouse click, the TextBox places the caret after raising GotFocus, which would clear
    // the selection. Deferring lets it finish handling the click first.
    private static void SelectAllDeferred(TextBoxBase textBox)
        => textBox.Dispatcher.BeginInvoke(new Action(() =>
        {
            if (textBox.IsFocused)
            {
                textBox.SelectAll();
            }
        }));
}
