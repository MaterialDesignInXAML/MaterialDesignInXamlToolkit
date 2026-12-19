using System.Windows.Media;
using MaterialColorUtilities;

namespace MaterialDesignThemes.Wpf;

/// <summary>Options for generating Material 3 color roles. Reapply the theme after editing these values.</summary>
public sealed class MaterialDesign3Options
{
    /// <summary>Defaults to the theme's unadjusted primary color.</summary>
    public Color? SeedColor { get; set; }
    public Variant Variant { get; set; } = Variant.TonalSpot;
    public SpecVersion SpecVersion { get; set; } = DynamicScheme.DEFAULT_SPEC_VERSION;
    public Platform Platform { get; set; } = DynamicScheme.DEFAULT_PLATFORM;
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
