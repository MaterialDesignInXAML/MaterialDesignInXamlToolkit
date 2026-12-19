using System.Windows.Media;
using MaterialColorUtilities;

namespace MaterialDesignThemes.Wpf;

/// <summary>Options for generating Material 3 color roles. Reapply the theme after editing these values.</summary>
public sealed class MaterialDesign3Options
{
    /// <summary>Defaults to the theme's unadjusted primary color.</summary>
    public Color? SeedColor { get; set; }

    // Keep generator value types off the layout of options referenced by MD2 themes.
    // The CLR can then load the generator only when MD3 options are instantiated.
    private sealed record SchemeSettings(Variant Variant, SpecVersion SpecVersion, Platform Platform);
    private SchemeSettings _settings = new(Variant.TonalSpot, DynamicScheme.DEFAULT_SPEC_VERSION, DynamicScheme.DEFAULT_PLATFORM);

    public Variant Variant
    {
        get => _settings.Variant;
        set => _settings = _settings with { Variant = value };
    }

    public SpecVersion SpecVersion
    {
        get => _settings.SpecVersion;
        set => _settings = _settings with { SpecVersion = value };
    }

    public Platform Platform
    {
        get => _settings.Platform;
        set => _settings = _settings with { Platform = value };
    }

    public Color? Primary { get; set; }
    public Color? Secondary { get; set; }
    public Color? Tertiary { get; set; }

    private double _contrastLevel;

    /// <summary>Material Color Utilities contrast, from -1 to 1. Zero is standard contrast.</summary>
    public double ContrastLevel
    {
        get => _contrastLevel;
        set => _contrastLevel = value is >= -1 and <= 1
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), value, "Contrast must be between -1 and 1.");
    }

    internal MaterialDesign3Options Resolve(Color primary)
    {
        var snapshot = (MaterialDesign3Options)MemberwiseClone();
        snapshot.SeedColor ??= primary;
        return snapshot;
    }

    internal DynamicScheme CreateScheme(bool dark) =>
        DynamicSchemeFactory.Create(SeedColor!.Value, Variant, dark, ContrastLevel, Platform, SpecVersion,
            Primary, Secondary, Tertiary, null, null, null);
}
