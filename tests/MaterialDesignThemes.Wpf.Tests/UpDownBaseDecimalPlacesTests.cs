using System.ComponentModel;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class UpDownBaseDecimalPlacesTests
{
    [Test]
    [Description("Issue 4108")]
    public async Task DecimalPlaces_DefaultsToNull()
    {
        DecimalUpDown upDown = new();

        await Assert.That(upDown.DecimalPlaces).IsNull();
    }

    [Test]
    [Description("Issue 4108")]
    public async Task DecimalPlaces_Negative_IsRejected()
    {
        DecimalUpDown upDown = new();

        await Assert.That(() => upDown.DecimalPlaces = -1).Throws<ArgumentException>();
    }
}
