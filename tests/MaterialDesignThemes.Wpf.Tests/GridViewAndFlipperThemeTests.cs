using System.ComponentModel;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Threading;
using MaterialColorUtilities;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class GridViewAndFlipperThemeTests
{
    private static Color ColorOf(Brush brush) => ((SolidColorBrush)brush).Color;

    [Test]
    public async Task ControlsFollowTheActiveScheme()
    {
        var panel = new StackPanel();
        panel.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml"));
        var header = new GridViewColumnHeader { Content = "Name" };
        var indicator = new ListSortDirectionIndicator();
        var handle = new Thumb();
        var flipper = new Flipper { FrontContent = "Front", BackContent = "Back" };
        foreach (var child in new Control[] { header, indicator, handle, flipper })
            panel.Children.Add(child);

        var colors = new MaterialDynamicColors();
        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            panel.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
            panel.Measure(new Size(600, 480));
            panel.Arrange(new Rect(panel.DesiredSize));
            panel.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
            panel.UpdateLayout();

            var scheme = new SchemeTonalSpot(Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo)), mode == BaseTheme.Dark, 0);
            var gripper = (Thumb)header.Template.FindName("PART_HeaderGripper", header);
            await Assert.That(ColorOf(header.Background)).IsEqualTo(colors.SurfaceContainer.GetColor(scheme));
            await Assert.That(ColorOf(gripper.Foreground)).IsEqualTo(colors.OutlineVariant.GetColor(scheme));
            await Assert.That(ColorOf(handle.Foreground)).IsEqualTo(colors.OnSurfaceVariant.GetColor(scheme));
            await Assert.That(ColorOf(indicator.Foreground)).IsEqualTo(colors.Primary.GetColor(scheme));
            var arrow = (PackIcon)indicator.Template.FindName("Arrow", indicator);
            indicator.ListSortDirection = ListSortDirection.Descending;
            await Assert.That(arrow.Kind).IsEqualTo(PackIconKind.ArrowDown);
            indicator.ListSortDirection = ListSortDirection.Ascending;
            await Assert.That(arrow.Kind).IsEqualTo(PackIconKind.ArrowUp);
            indicator.ListSortDirection = null;
            await Assert.That(arrow.Opacity).IsEqualTo(0d);
            foreach (var name in new[] { "PART_FrontContent", "PART_BackContent" })
            {
                var face = (Card)flipper.Template.FindName(name, flipper);
                await Assert.That(face.UniformCornerRadius).IsEqualTo(12d);
                await Assert.That(ColorOf(face.Background)).IsEqualTo(colors.SurfaceContainerLow.GetColor(scheme));
            }
        }
    }

    [Test]
    public async Task LegacyThemeKeepsItsOriginalTemplates()
    {
        var legacy = MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml");
        await Assert.That(legacy.Contains("MaterialDesignFlipper")).IsFalse();
        await Assert.That(legacy.Contains("MaterialDesignGridViewColumnHeader")).IsFalse();
        await Assert.That(legacy.Contains("MaterialDesignListSortDirectionIndicator")).IsFalse();
        var thumb = new Thumb { Style = (Style)legacy["MaterialDesignThumb"] };
        thumb.ApplyTemplate();
        var border = (Border)thumb.Template.FindName("PART_Border", thumb);
        await Assert.That(border.Child).IsNull();
    }
}
