using System.ComponentModel;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class UpDownBaseIsHexadecimalTests
{
    [Test]
    [Description("Issue 4108")]
    public async Task IsHexadecimal_DefaultsToFalse()
    {
        NumericUpDown upDown = new();

        await Assert.That(upDown.IsHexadecimal).IsFalse();
    }

    [Test]
    [Description("Issue 4108")]
    public async Task HexDigits_DefaultsToNull()
    {
        NumericUpDown upDown = new();

        await Assert.That(upDown.HexDigits).IsNull();
    }

    [Test]
    [Description("Issue 4108")]
    [Arguments(-1)]
    [Arguments(100)]
    public async Task HexDigits_OutOfRange_IsRejected(int hexDigits)
    {
        NumericUpDown upDown = new();

        await Assert.That(() => upDown.HexDigits = hexDigits).Throws<ArgumentException>();
    }
}
