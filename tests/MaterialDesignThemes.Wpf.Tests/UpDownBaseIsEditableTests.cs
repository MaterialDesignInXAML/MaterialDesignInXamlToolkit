using System.ComponentModel;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class UpDownBaseIsEditableTests
{
    [Test]
    [Description("Issue 4108")]
    public async Task IsEditable_DefaultsToTrue()
    {
        NumericUpDown upDown = new();

        await Assert.That(upDown.IsEditable).IsTrue();
    }
}
