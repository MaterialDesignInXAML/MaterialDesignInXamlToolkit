using System.Windows.Media;
using MaterialColorUtilities;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class ToolTipThemeTests
{
    [Test]
    public async Task ToolTipsFollowMaterialColorRolesAcrossThemeChanges()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var plain = new ToolTip { Style = (Style)styles[typeof(ToolTip)], Content = "Save" };
        var rich = new ToolTip { Style = (Style)styles["MaterialDesignRichToolTip"], Content = "Work offline" };
        var seed = Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo));
        var colors = new MaterialDynamicColors();

        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            var scheme = new SchemeTonalSpot(seed, mode == BaseTheme.Dark, 0);
            foreach (var tip in new[] { plain, rich })
            {
                tip.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
                tip.Measure(new Size(600, 400));
                tip.Arrange(new Rect(tip.DesiredSize));
                var container = (Border)tip.Template.FindName("Container", tip);
                await Assert.That(container.CornerRadius).IsEqualTo(new CornerRadius(tip == plain ? 4 : 12));
            }

            await Assert.That(plain.ActualHeight).IsEqualTo(24d);
            await Assert.That(((SolidColorBrush)plain.Background).Color).IsEqualTo(colors.InverseSurface.GetColor(scheme));
            await Assert.That(((SolidColorBrush)plain.Foreground).Color).IsEqualTo(colors.InverseOnSurface.GetColor(scheme));
            await Assert.That(((SolidColorBrush)rich.Background).Color).IsEqualTo(colors.SurfaceContainer.GetColor(scheme));
            await Assert.That(((SolidColorBrush)rich.Foreground).Color).IsEqualTo(colors.OnSurfaceVariant.GetColor(scheme));
        }
    }

    [Test]
    public async Task OnlyMaterialDesign3UsesCompactPlacementWithAnAboveTargetFallback()
    {
        var md2 = MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml");
        var md3 = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var legacy = new ToolTip { Style = (Style)md2[typeof(ToolTip)] };
        var plain = new ToolTip { Style = (Style)md3[typeof(ToolTip)] };
        var popup = new Size(80, 24);
        var target = new Size(40, 40);
        var placements = plain.CustomPopupPlacementCallback!(popup, target, default);

        await Assert.That(placements[0].Point).IsEqualTo(new Point(-20, 44));
        await Assert.That(placements[1].Point).IsEqualTo(new Point(-20, -28));
        await Assert.That(legacy.CustomPopupPlacementCallback!(popup, target, default).Single().Point).IsEqualTo(new Point(-20, 54));
        await Assert.That(legacy.Padding).IsEqualTo(new Thickness(8));
    }
}
