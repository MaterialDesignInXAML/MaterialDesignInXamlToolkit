using System.ComponentModel;
using System.Globalization;

namespace MaterialDesignThemes.UITests.WPF.UpDownControls;

public class UpDownHexadecimalTests : TestBase
{
    [Test]
    [Description("Issue 4108")]
    [Arguments(255, "FF")]
    [Arguments(-1, "FFFFFFFF")]
    public async Task IsHexadecimal_ShowsHexText(int value, string expected)
    {
        var numericUpDown = await LoadXaml<NumericUpDown>($"""
        <materialDesign:NumericUpDown IsHexadecimal="True" Value="{value}" />
        """);
        var textBox = await numericUpDown.GetElement<TextBox>("PART_TextBox");

        await Assert.That(await textBox.GetText()).IsEqualTo(expected);
    }

    [Test]
    [Description("Issue 4108")]
    public async Task IsHexadecimal_WhenChanged_ReformatsTextAndKeepsValue()
    {
        var numericUpDown = await LoadXaml<NumericUpDown>("""
        <materialDesign:NumericUpDown Value="4096" />
        """);
        var textBox = await numericUpDown.GetElement<TextBox>("PART_TextBox");

        await numericUpDown.SetIsHexadecimal(true);
        await Wait.For(async () =>
        {
            await Assert.That(await textBox.GetText()).IsEqualTo("1000");
        });

        await numericUpDown.SetIsHexadecimal(false);
        await Wait.For(async () =>
        {
            await Assert.That(await textBox.GetText()).IsEqualTo("4096");
            await Assert.That(await numericUpDown.GetValue()).IsEqualTo(4096);
        });
    }

    [Test]
    [Description("Issue 4108")]
    [Arguments("1A", 26)]
    [Arguments("ff", 255)]
    public async Task IsHexadecimal_TypedHexText_IsParsedIntoValue(string text, int expected)
    {
        var numericUpDown = await LoadXaml<NumericUpDown>("""
        <materialDesign:NumericUpDown IsHexadecimal="True" Value="0" />
        """);
        var textBox = await numericUpDown.GetElement<TextBox>("PART_TextBox");

        await textBox.MoveKeyboardFocus();
        await textBox.SendKeyboardInput($"{ModifierKeys.Control}{Key.A}{ModifierKeys.None}{text}");

        await Wait.For(async () =>
        {
            await Assert.That(await numericUpDown.GetValue()).IsEqualTo(expected);
        });
    }

    [Test]
    [Description("Issue 4108")]
    public async Task IsHexadecimal_IncreaseButton_ShowsHexText()
    {
        var numericUpDown = await LoadXaml<NumericUpDown>("""
        <materialDesign:NumericUpDown IsHexadecimal="True" Value="9" />
        """);
        var plusButton = await numericUpDown.GetElement<RepeatButton>("PART_IncreaseButton");
        var textBox = await numericUpDown.GetElement<TextBox>("PART_TextBox");

        await plusButton.LeftClick();

        await Wait.For(async () =>
        {
            await Assert.That(await numericUpDown.GetValue()).IsEqualTo(10);
            await Assert.That(await textBox.GetText()).IsEqualTo("A");
        });
    }

    [Test]
    [Description("Issue 4108")]
    public async Task IsHexadecimal_OnLongUpDown_ShowsHexText()
    {
        var longUpDown = await LoadXaml<LongUpDown>("""
        <materialDesign:LongUpDown IsHexadecimal="True" Value="4294967296" />
        """);
        var textBox = await longUpDown.GetElement<TextBox>("PART_TextBox");

        await Assert.That(await textBox.GetText()).IsEqualTo("100000000");
    }

    [Test]
    [Description("Issue 4108")]
    public async Task IsHexadecimal_OnNonIntegerType_IsIgnored()
    {
        var decimalUpDown = await LoadXaml<DecimalUpDown>("""
        <materialDesign:DecimalUpDown IsHexadecimal="True" Value="1.5" />
        """);
        var textBox = await decimalUpDown.GetElement<TextBox>("PART_TextBox");

        await Assert.That(await textBox.GetText()).IsEqualTo(1.5m.ToString(CultureInfo.CurrentCulture));
    }

    [Test]
    [Description("Issue 4108")]
    public async Task HexDigits_WhenNotSet_ShowsMinimumDigits()
    {
        var numericUpDown = await LoadXaml<NumericUpDown>("""
        <materialDesign:NumericUpDown IsHexadecimal="True" Value="255" />
        """);
        var textBox = await numericUpDown.GetElement<TextBox>("PART_TextBox");

        await Assert.That(await textBox.GetText()).IsEqualTo("FF");
    }

    [Test]
    [Description("Issue 4108")]
    public async Task HexDigits_PadsWithLeadingZeros()
    {
        var numericUpDown = await LoadXaml<NumericUpDown>("""
        <materialDesign:NumericUpDown IsHexadecimal="True" HexDigits="4" Value="255" />
        """);
        var textBox = await numericUpDown.GetElement<TextBox>("PART_TextBox");

        await Assert.That(await textBox.GetText()).IsEqualTo("00FF");
    }

    [Test]
    [Description("Issue 4108")]
    public async Task HexDigits_WhenChanged_ReformatsText()
    {
        var longUpDown = await LoadXaml<LongUpDown>("""
        <materialDesign:LongUpDown IsHexadecimal="True" Value="2748" />
        """);
        var textBox = await longUpDown.GetElement<TextBox>("PART_TextBox");

        await longUpDown.SetHexDigits(8);
        await Wait.For(async () =>
        {
            await Assert.That(await textBox.GetText()).IsEqualTo("00000ABC");
        });

        await longUpDown.SetHexDigits(null);
        await Wait.For(async () =>
        {
            await Assert.That(await textBox.GetText()).IsEqualTo("ABC");
        });
    }

    [Test]
    [Description("Issue 4108")]
    public async Task HexDigits_SmallerThanValueWidth_DoesNotTruncate()
    {
        var numericUpDown = await LoadXaml<NumericUpDown>("""
        <materialDesign:NumericUpDown IsHexadecimal="True" HexDigits="4" Value="-1" />
        """);
        var textBox = await numericUpDown.GetElement<TextBox>("PART_TextBox");

        await Assert.That(await textBox.GetText()).IsEqualTo("FFFFFFFF");
    }

    [Test]
    [Description("Issue 4108")]
    public async Task HexDigits_WhenNotHexadecimal_IsIgnored()
    {
        var numericUpDown = await LoadXaml<NumericUpDown>("""
        <materialDesign:NumericUpDown HexDigits="4" Value="255" />
        """);
        var textBox = await numericUpDown.GetElement<TextBox>("PART_TextBox");

        await Assert.That(await textBox.GetText()).IsEqualTo("255");
    }

    [Test]
    [Description("Issue 4108")]
    public async Task HexDigits_PaddedTextIsParsedAndReformattedOnLostFocus()
    {
        var stackPanel = await LoadXaml<StackPanel>("""
        <StackPanel>
          <materialDesign:NumericUpDown IsHexadecimal="True" HexDigits="4" Value="0" />
          <Button Content="AlternateFocusElement" />
        </StackPanel>
        """);
        var numericUpDown = await stackPanel.GetElement<NumericUpDown>();
        var textBox = await numericUpDown.GetElement<TextBox>("PART_TextBox");
        var button = await stackPanel.GetElement<Button>();

        await textBox.MoveKeyboardFocus();
        await textBox.SendKeyboardInput($"{ModifierKeys.Control}{Key.A}{ModifierKeys.None}00ff");
        await button.MoveKeyboardFocus();

        await Wait.For(async () =>
        {
            await Assert.That(await numericUpDown.GetValue()).IsEqualTo(255);
            await Assert.That(await textBox.GetText()).IsEqualTo("00FF");
        });
    }
}
