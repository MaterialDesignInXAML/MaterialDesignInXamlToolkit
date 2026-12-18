using System.ComponentModel;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class TextFieldAssistSelectAllOnFocusTests
{
    private static void RaiseGotKeyboardFocus(TextBox textBox)
        => textBox.RaiseEvent(new KeyboardFocusChangedEventArgs(Keyboard.PrimaryDevice, 0, null, textBox)
        {
            RoutedEvent = Keyboard.GotKeyboardFocusEvent
        });

    [Test]
    [Description("Issue 4108")]
    public async Task SelectAllOnFocus_DefaultsToFalse_DoesNotSelectTextOnFocus()
    {
        TextBox textBox = new() { Text = "12345" };

        RaiseGotKeyboardFocus(textBox);

        await Assert.That(TextFieldAssist.GetSelectAllOnFocus(textBox)).IsFalse();
        await Assert.That(textBox.SelectionLength).IsEqualTo(0);
    }

    [Test]
    [Description("Issue 4108")]
    public async Task SelectAllOnFocus_WhenTrue_SelectsAllTextOnKeyboardFocus()
    {
        TextBox textBox = new() { Text = "12345" };
        TextFieldAssist.SetSelectAllOnFocus(textBox, true);

        RaiseGotKeyboardFocus(textBox);

        await Assert.That(textBox.SelectionStart).IsEqualTo(0);
        await Assert.That(textBox.SelectionLength).IsEqualTo(5);
    }

    [Test]
    [Description("Issue 4108")]
    public async Task SelectAllOnFocus_WhenTurnedOff_DoesNotSelectTextOnFocus()
    {
        TextBox textBox = new() { Text = "12345" };
        TextFieldAssist.SetSelectAllOnFocus(textBox, true);
        TextFieldAssist.SetSelectAllOnFocus(textBox, false);

        RaiseGotKeyboardFocus(textBox);

        await Assert.That(textBox.SelectionLength).IsEqualTo(0);
    }

    [Test]
    [Description("Issue 4108")]
    public async Task SelectAllOnFocus_SetOnNumericUpDown_IsForwardedToInnerTextBox()
    {
        NumericUpDown upDown = new() { Value = 12345 };
        TextFieldAssist.SetSelectAllOnFocus(upDown, true);
        upDown.ApplyDefaultStyle();
        var textBox = (TextBox)upDown.Template.FindName(UpDownBase.TextBoxPartName, upDown);

        await Assert.That(TextFieldAssist.GetSelectAllOnFocus(textBox)).IsTrue();
    }
}
