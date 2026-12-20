using System.Windows.Media;
using MaterialColorUtilities;

namespace MaterialDesignThemes.Wpf.Tests;

public class ThemeTests
{
    [Test]
    [TestExecutor<STAThreadExecutor>]
    public async Task MaterialDesign3BrushesFollowThemeModeAndSeed()
    {
        var resources = new ResourceDictionary();
        var theme = Theme.Create(BaseTheme.Light, Colors.Indigo, Colors.Lime);
        theme.ColorAdjustment = new ColorAdjustment();
        var colors = new MaterialDynamicColors();

        await CheckColors(Colors.Indigo, false);
        theme.SetBaseTheme(BaseTheme.Dark);
        await CheckColors(Colors.Indigo, true);
        theme.SetPrimaryColor(Colors.Teal);
        await CheckColors(Colors.Teal, true);
        theme.SetBaseTheme(BaseTheme.Light);
        await CheckColors(Colors.Teal, false);

        async Task CheckColors(Color seed, bool isDark)
        {
            resources.SetTheme(theme);
            var scheme = DynamicSchemeFactory.Create(seed, Variant.TonalSpot, isDark, 0,
                Platform.Phone, SpecVersion.Spec2021, null, null, null, null, null, null);

            Color BrushColor(string role) => ((SolidColorBrush)resources[$"MaterialDesign.Brush.{role}"]).Color;
            Color Md3Color(string role) => ((SolidColorBrush)resources[$"MaterialDesign3.Brush.{role}"]).Color;

            await Assert.That(Md3Color("Primary")).IsEqualTo(colors.Primary.GetColor(scheme));
            await Assert.That(Md3Color("OnPrimary")).IsEqualTo(colors.OnPrimary.GetColor(scheme));
            await Assert.That(Md3Color("OnSurface")).IsEqualTo(colors.OnSurface.GetColor(scheme));
            await Assert.That(Md3Color("SurfaceContainer")).IsEqualTo(colors.SurfaceContainer.GetColor(scheme));
            await Assert.That(Md3Color("OnSurfaceVariant")).IsEqualTo(colors.OnSurfaceVariant.GetColor(scheme));
            await Assert.That(Md3Color("Outline")).IsEqualTo(colors.Outline.GetColor(scheme));
            await Assert.That(Md3Color("PrimaryFixed")).IsEqualTo(colors.PrimaryFixed.GetColor(scheme));
            await Assert.That(Md3Color("OnPrimaryFixed")).IsEqualTo(colors.OnPrimaryFixed.GetColor(scheme));
            await Assert.That(Md3Color("PrimaryFixedDim")).IsEqualTo(colors.PrimaryFixedDim.GetColor(scheme));
            await Assert.That(Md3Color("OnPrimaryFixedVariant")).IsEqualTo(colors.OnPrimaryFixedVariant.GetColor(scheme));
            await Assert.That(Md3Color("SecondaryFixed")).IsEqualTo(colors.SecondaryFixed.GetColor(scheme));
            await Assert.That(Md3Color("OnSecondaryFixed")).IsEqualTo(colors.OnSecondaryFixed.GetColor(scheme));
            await Assert.That(Md3Color("SecondaryFixedDim")).IsEqualTo(colors.SecondaryFixedDim.GetColor(scheme));
            await Assert.That(Md3Color("OnSecondaryFixedVariant")).IsEqualTo(colors.OnSecondaryFixedVariant.GetColor(scheme));
            await Assert.That(BrushColor("Primary.Container")).IsEqualTo(colors.PrimaryContainer.GetColor(scheme));
            await Assert.That(BrushColor("Primary.Container.Foreground")).IsEqualTo(colors.OnPrimaryContainer.GetColor(scheme));
            await Assert.That(BrushColor("Secondary.Container")).IsEqualTo(colors.SecondaryContainer.GetColor(scheme));
            await Assert.That(BrushColor("Secondary.Container.Foreground")).IsEqualTo(colors.OnSecondaryContainer.GetColor(scheme));
            await Assert.That(BrushColor("Tertiary.Container")).IsEqualTo(colors.TertiaryContainer.GetColor(scheme));
            await Assert.That(BrushColor("Tertiary.Container.Foreground")).IsEqualTo(colors.OnTertiaryContainer.GetColor(scheme));
            await Assert.That(BrushColor("Surface.ContainerLow")).IsEqualTo(colors.SurfaceContainerLow.GetColor(scheme));
            await Assert.That(BrushColor("Surface.ContainerHigh")).IsEqualTo(colors.SurfaceContainerHigh.GetColor(scheme));
        }
    }

    [Test]
    [TestExecutor<STAThreadExecutor>]
    public async Task ButtonColorsAndStateLayersAreScopedToMaterialDesign3()
    {
        var md3 = MdixHelper.GetResourceDictionary("MaterialDesign3.Button.xaml");
        var md2 = MdixHelper.GetResourceDictionary("MaterialDesignTheme.Button.xaml");
        var panel = new StackPanel();
        var theme = Theme.Create(BaseTheme.Light, Colors.Indigo, Colors.Lime);
        var colors = new MaterialDynamicColors();
        var seed = Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo));

        Button Add(ResourceDictionary styles, string key)
        {
            var button = new Button { Style = (Style)styles[key] };
            panel.Children.Add(button);
            button.ApplyTemplate();
            return button;
        }

        var filled = Add(md3, "MaterialDesignFilledButton");
        var outlined = Add(md3, "MaterialDesignOutlinedButton");
        var icon = Add(md3, "MaterialDesignOutlinedIconButton");
        var raised = Add(md2, "MaterialDesignRaisedButton");
        var legacyOutline = Add(md2, "MaterialDesignOutlinedButton");

        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark, BaseTheme.Light })
        {
            theme.SetBaseTheme(mode);
            panel.Resources.SetTheme(theme);
            var scheme = new SchemeTonalSpot(seed, mode == BaseTheme.Dark, 0);
            await Assert.That(((SolidColorBrush)filled.Background).Color).IsEqualTo(colors.Primary.GetColor(scheme));
            await Assert.That(((SolidColorBrush)outlined.BorderBrush).Color).IsEqualTo(colors.Outline.GetColor(scheme));
            await Assert.That(((SolidColorBrush)icon.BorderBrush).Color).IsEqualTo(colors.Outline.GetColor(scheme));
            await Assert.That(((SolidColorBrush)raised.Background).Color).IsEqualTo(Colors.Indigo);
            await Assert.That(((SolidColorBrush)legacyOutline.BorderBrush).Color).IsEqualTo(Colors.Indigo);

            foreach (var (button, role) in new[] { (filled, colors.OnPrimary), (outlined, colors.Primary), (icon, colors.OnSurfaceVariant) })
            {
                var layer = (Border)button.Template.FindName("stateLayer", button);
                Color expected = role.GetColor(scheme);
                await Assert.That(((SolidColorBrush)button.Foreground).Color).IsEqualTo(expected);
                await Assert.That(((SolidColorBrush)layer.Background).Color).IsEqualTo(expected);
                await Assert.That(((SolidColorBrush)RippleAssist.GetFeedback(button)).Color).IsEqualTo(expected);
                button.IsEnabled = false;
                await Assert.That(((SolidColorBrush)button.Foreground).Color).IsEqualTo(colors.OnSurface.GetColor(scheme));
                button.IsEnabled = true;
            }
        }
    }

    [Test]
    public async Task CanSetForegroundWithColor()
    {
        var theme = Theme.Create(BaseTheme.Dark, Colors.Red, Colors.Blue);
        theme.Foreground = Colors.Green;

        await Assert.That(theme.Foreground.Color).IsEqualTo(Colors.Green);
    }

    [Test]
    public async Task CanSetForegroundWithThemeColorReference()
    {
        var theme = Theme.Create(BaseTheme.Dark, Colors.Red, Colors.Blue);
        theme.Foreground = ThemeColorReference.PrimaryMid;

        await Assert.That(theme.Foreground.Color).IsEqualTo(Colors.Red);
    }

    [Test]
    public async Task CanSetForegroundWithColorReference()
    {
        var theme = Theme.Create(BaseTheme.Dark, Colors.Red, Colors.Blue);
        theme.Foreground = ColorReference.PrimaryMid;

        await Assert.That(theme.Foreground.Color).IsEqualTo(Colors.Red);
    }
}
