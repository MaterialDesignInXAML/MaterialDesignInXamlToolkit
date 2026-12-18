using System.ComponentModel;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class UpDownBaseIsEditableTests
{
    private static TextBox GetTextBox(UpDownBase upDown)
        => (TextBox)upDown.Template.FindName(UpDownBase.TextBoxPartName, upDown);

    [Test]
    [Description("Issue 4108")]
    public async Task IsEditable_DefaultsToTrue_TextBoxIsNotReadOnly()
    {
        NumericUpDown upDown = new();
        upDown.ApplyDefaultStyle();

        await Assert.That(upDown.IsEditable).IsTrue();
        await Assert.That(GetTextBox(upDown).IsReadOnly).IsFalse();
    }

    [Test]
    [Description("Issue 4108")]
    public async Task IsEditable_WhenSetToFalse_TextBoxIsReadOnly()
    {
        NumericUpDown upDown = new();
        upDown.ApplyDefaultStyle();

        upDown.IsEditable = false;

        await Assert.That(GetTextBox(upDown).IsReadOnly).IsTrue();
    }

    [Test]
    [Description("Issue 4108")]
    public async Task IsEditable_SetBeforeTemplateApplied_TextBoxIsReadOnly()
    {
        NumericUpDown upDown = new() { IsEditable = false };
        upDown.ApplyDefaultStyle();

        await Assert.That(GetTextBox(upDown).IsReadOnly).IsTrue();
    }

    [Test]
    [Description("Issue 4108")]
    public async Task IsEditable_WhenFalse_IncreaseButtonStillChangesValue()
    {
        NumericUpDown upDown = new() { IsEditable = false, Value = 1 };
        upDown.ApplyDefaultStyle();
        var increaseButton = (RepeatButton)upDown.Template.FindName(UpDownBase.IncreaseButtonPartName, upDown);

        increaseButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));

        await Assert.That(upDown.Value).IsEqualTo(2);
    }
}
