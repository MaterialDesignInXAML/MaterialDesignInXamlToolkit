using System.Windows.Media;
using MaterialColorUtilities;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class DynamicSchemeTests
{
    [Test]
    public async Task BundledAndCustomThemeDictionariesAcceptTheSameOptions()
    {
        var options = new MaterialDesign3Options { SeedColor = Colors.Crimson, Variant = Variant.Vibrant, ContrastLevel = 0.5 };
        var bundled = new BundledTheme
        {
            BaseTheme = BaseTheme.Light, PrimaryColor = MaterialDesignColors.PrimaryColor.Indigo,
            SecondaryColor = MaterialDesignColors.SecondaryColor.Lime, MaterialDesign3 = options
        };
        var custom = new CustomColorTheme
        {
            MaterialDesign3 = options, BaseTheme = BaseTheme.Light, PrimaryColor = Colors.Teal, SecondaryColor = Colors.Orange
        };
        var scheme = new SchemeVibrant(Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Crimson)), false, 0.5);
        foreach (var resources in new ResourceDictionary[] { bundled, custom })
            await Assert.That(BrushColor(resources, "MaterialDesign3.Brush.Primary")).IsEqualTo(new MaterialDynamicColors().Primary.GetColor(scheme));
    }

    private static Color BrushColor(ResourceDictionary resources, string key)
        => ((SolidColorBrush)resources[key]).Color;

    [Test]
    public async Task ExistingControlsFollowLiveSeedContrastAndModeChanges()
    {
        var panel = new StackPanel();
        panel.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml"));
        var filled = new Button { Style = (Style)panel.FindResource("MaterialDesignFilledButton") };
        var outlined = new Button { Style = (Style)panel.FindResource("MaterialDesignOutlinedButton") };
        panel.Children.Add(filled);
        panel.Children.Add(outlined);
        var theme = Theme.Create(BaseTheme.Light, Colors.Indigo, Colors.Lime);
        var colors = new MaterialDynamicColors();

        foreach (var seed in new[] { Colors.Gold, Colors.Crimson, Colors.Teal, Colors.Gray })
        foreach (var contrast in new[] { -1d, 0d, 0.5d, 1d })
        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            theme.SetBaseTheme(mode);
            theme.MaterialDesign3 = new MaterialDesign3Options { SeedColor = seed, ContrastLevel = contrast };
            panel.Resources.SetTheme(theme);
            panel.Measure(new Size(400, 200));
            panel.Arrange(new Rect(panel.DesiredSize));
            var scheme = new SchemeTonalSpot(Hct.FromInt(ColorUtils.ArgbFromColor(seed)), mode == BaseTheme.Dark, contrast);
            await Assert.That(((SolidColorBrush)filled.Background).Color).IsEqualTo(colors.Primary.GetColor(scheme));
            await Assert.That(((SolidColorBrush)filled.Foreground).Color).IsEqualTo(colors.OnPrimary.GetColor(scheme));
            await Assert.That(((SolidColorBrush)outlined.BorderBrush).Color).IsEqualTo(colors.Outline.GetColor(scheme));
        }
    }

    [Test]
    public async Task VariantsAndContrastUseTheSelectedSeedWithoutChangingLegacyColors()
    {
        var colors = new MaterialDynamicColors();
        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            var theme = Theme.Create(mode, Colors.Indigo, Colors.Lime);
            var resources = new ResourceDictionary();
            resources.SetTheme(theme);
            var primary = BrushColor(resources, "MaterialDesign.Brush.Primary");
            var secondary = BrushColor(resources, "MaterialDesign.Brush.Secondary");
            var background = BrushColor(resources, "MaterialDesign.Brush.Background");
            foreach (var variant in Enum.GetValues<Variant>())
            foreach (double contrast in new[] { -1d, 0d, 0.5d, 1d })
            {
                theme.MaterialDesign3 = new MaterialDesign3Options
                {
                    SeedColor = Colors.Crimson, Variant = variant, ContrastLevel = contrast
                };
                resources.SetTheme(theme);
                var scheme = DynamicSchemeFactory.Create(Colors.Crimson, variant, mode == BaseTheme.Dark, contrast,
                    Platform.Phone, SpecVersion.Spec2021, null, null, null, null, null, null);
                await Assert.That(BrushColor(resources, "MaterialDesign3.Brush.Primary")).IsEqualTo(colors.Primary.GetColor(scheme));
                await Assert.That(BrushColor(resources, "MaterialDesign3.Brush.OnPrimary")).IsEqualTo(colors.OnPrimary.GetColor(scheme));
                await Assert.That(BrushColor(resources, "MaterialDesign3.Brush.Surface")).IsEqualTo(colors.Surface.GetColor(scheme));
                await Assert.That(BrushColor(resources, "MaterialDesign3.Brush.Outline")).IsEqualTo(colors.Outline.GetColor(scheme));
                await Assert.That(BrushColor(resources, "MaterialDesign.Brush.Secondary.Container")).IsEqualTo(colors.SecondaryContainer.GetColor(scheme));
                await Assert.That(BrushColor(resources, "MaterialDesign.Brush.Primary")).IsEqualTo(primary);
                await Assert.That(BrushColor(resources, "MaterialDesign.Brush.Secondary")).IsEqualTo(secondary);
                await Assert.That(BrushColor(resources, "MaterialDesign.Brush.Background")).IsEqualTo(background);
            }
        }
    }

    [Test]
    public async Task IndependentPaletteSourcesSurviveBrightnessChangesAndReset()
    {
        var resources = new ResourceDictionary();
        var theme = Theme.Create(BaseTheme.Light, Colors.Teal, Colors.Red);
        var colors = new MaterialDynamicColors();
        theme.MaterialDesign3 = new MaterialDesign3Options
        {
            Variant = Variant.Expressive, SpecVersion = SpecVersion.Spec2025, Secondary = Colors.Gold,
            Tertiary = Colors.Blue, ContrastLevel = 0.5
        };
        resources.SetTheme(theme);
        theme = resources.GetTheme();
        theme.SetBaseTheme(BaseTheme.Dark);
        resources.SetTheme(theme);
        var scheme = DynamicSchemeFactory.Create(Colors.Teal, Variant.Expressive, true, 0.5, Platform.Phone,
            SpecVersion.Spec2025, null, Colors.Gold, Colors.Blue, null, null, null);
        await Assert.That(BrushColor(resources, "MaterialDesign3.Brush.Secondary")).IsEqualTo(colors.Secondary.GetColor(scheme));
        await Assert.That(BrushColor(resources, "MaterialDesign.Brush.Tertiary.Container")).IsEqualTo(colors.TertiaryContainer.GetColor(scheme));
        theme.MaterialDesign3 = null;
        resources.SetTheme(theme);
        var standard = new SchemeTonalSpot(Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Teal)), true, 0);
        await Assert.That(BrushColor(resources, "MaterialDesign3.Brush.Primary")).IsEqualTo(colors.Primary.GetColor(standard));
    }
}
