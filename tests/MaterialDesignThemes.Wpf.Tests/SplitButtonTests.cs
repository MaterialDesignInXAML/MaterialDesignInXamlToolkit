using System.Windows.Media;
using MaterialColorUtilities;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class SplitButtonTests
{
    [Test]
    public async Task OnlyMaterialDesign3DefaultsOverrideTheLegacySplitButton()
    {
        var defaults = MdixHelper.GetResourceDictionary("Generic.xaml");
        SplitButton Create(string dictionary)
        {
            var host = new StackPanel();
            host.Resources.MergedDictionaries.Add(defaults);
            host.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary(dictionary));
            var split = new SplitButton();
            host.Children.Add(split);
            split.ApplyTemplate();
            return split;
        }

        var legacy = Create("MaterialDesign2.Defaults.xaml");
        var modern = Create("MaterialDesign3.Defaults.xaml");

        await Assert.That(legacy.Height).IsEqualTo(32d);
        await Assert.That(ButtonAssist.GetCornerRadius(legacy)).IsEqualTo(new CornerRadius(2));
        await Assert.That(modern.Height).IsEqualTo(40d);
        await Assert.That(ButtonAssist.GetCornerRadius(modern)).IsEqualTo(new CornerRadius(20));
    }

    [Test]
    public async Task BothSegmentsFollowMaterialDesign3ThemeChanges()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.SplitButton.xaml");
        var theme = Theme.Create(BaseTheme.Light, Colors.Indigo, Colors.Lime);
        var seed = Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo));
        var colors = new MaterialDynamicColors();
        var panel = new StackPanel();

        SplitButton Add(string variant)
        {
            var split = new SplitButton
            {
                Content = "Save",
                Style = (Style)styles[$"MaterialDesign{variant}SplitButton"]
            };
            panel.Children.Add(split);
            split.ApplyTemplate();
            return split;
        }

        var filled = Add("Filled");
        var tonal = Add("FilledTonal");
        var elevated = Add("Elevated");
        var outlined = Add("Outlined");

        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            theme.SetBaseTheme(mode);
            panel.Resources.SetTheme(theme);
            panel.Measure(new Size(600, 400));
            panel.Arrange(new Rect(panel.DesiredSize));
            var scheme = new SchemeTonalSpot(seed, mode == BaseTheme.Dark, 0);
            await CheckSegments(filled, colors.Primary.GetColor(scheme), colors.OnPrimary.GetColor(scheme));
            await CheckSegments(tonal, colors.SecondaryContainer.GetColor(scheme), colors.OnSecondaryContainer.GetColor(scheme));
            await CheckSegments(elevated, colors.SurfaceContainerLow.GetColor(scheme), colors.Primary.GetColor(scheme));
            await CheckSegments(outlined, Colors.Transparent, colors.Primary.GetColor(scheme), colors.Outline.GetColor(scheme));
        }
    }

    private static async Task CheckSegments(SplitButton split, Color background, Color foreground, Color? outline = null)
    {
        var leading = (Button)split.Template.FindName("PART_LeftButton", split);
        var trailing = (Button)split.Template.FindName(SplitButton.RightButtonPartName, split);
        await Assert.That(leading.ActualHeight).IsEqualTo(40d);
        await Assert.That(trailing.ActualWidth).IsEqualTo(48d);
        await Assert.That(ButtonAssist.GetCornerRadius(leading)).IsEqualTo(new CornerRadius(20, 4, 4, 20));
        await Assert.That(ButtonAssist.GetCornerRadius(trailing)).IsEqualTo(new CornerRadius(4, 20, 20, 4));
        foreach (var segment in new[] { leading, trailing })
        {
            await Assert.That(((SolidColorBrush)segment.Background).Color).IsEqualTo(background);
            await Assert.That(((SolidColorBrush)segment.Foreground).Color).IsEqualTo(foreground);
            if (outline is Color border)
            {
                await Assert.That(((SolidColorBrush)segment.BorderBrush).Color).IsEqualTo(border);
            }
        }
    }
}
