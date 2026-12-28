using System.Globalization;
using MaterialDesignThemes.Wpf.Converters;

namespace MaterialDesignThemes.Wpf.Tests.Converters;

public sealed class SnackbarActionButtonPlacementModeConverterTests
{
    [Test]
    public async Task Convert_StandaloneSnackbarMessageWithUnsetBindings_ReturnsUnsetValue()
    {
        var converter = SnackbarActionButtonPlacementModeConverter.Instance;
        object unsetValue = DependencyProperty.UnsetValue;
        object[] values = [unsetValue, unsetValue, unsetValue];

        await Assert.That(converter.Convert(values, typeof(Dock), null!, CultureInfo.InvariantCulture))
            .IsEqualTo(unsetValue);
    }

    [Test]
    public async Task Auto_AboveInlineHeightLimit_IgnoresExtraValues()
    {
        var converter = SnackbarActionButtonPlacementModeConverter.Instance;
        object[] values = [SnackbarActionButtonPlacementMode.Auto, 55d, 56d];

        await Assert.That(converter.Convert(values, typeof(Dock), null!, CultureInfo.InvariantCulture))
            .IsEqualTo(Dock.Bottom);
        await Assert.That(converter.Convert([.. values, DependencyProperty.UnsetValue], typeof(Dock), null!, CultureInfo.InvariantCulture))
            .IsEqualTo(Dock.Bottom);
    }
}
