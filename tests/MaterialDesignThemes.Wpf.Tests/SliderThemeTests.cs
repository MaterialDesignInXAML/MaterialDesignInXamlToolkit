using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Threading;
using MaterialColorUtilities;
using MaterialDesignThemes.Wpf.Internal;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class SliderThemeTests
{
    private static Track Layout(Slider slider)
    {
        slider.Measure(new Size(240, 240));
        slider.Arrange(new Rect(0, 0, 240, 240));
        slider.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
        slider.UpdateLayout();
        return (Track)slider.Template.FindName("PART_Track", slider);
    }

    [Test]
    public async Task SliderColorsFollowTheCurrentScheme()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var slider = new Slider { Style = (Style)styles[typeof(Slider)], Value = 5 };
        var colors = new MaterialDynamicColors();
        var seed = Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo));
        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            slider.IsEnabled = true;
            slider.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
            var scheme = new SchemeTonalSpot(seed, mode == BaseTheme.Dark, 0);
            var thumb = Layout(slider).Thumb;
            var rail = (SliderTrack)slider.Template.FindName("Rail", slider);
            var handle = (Border)thumb.Template.FindName("Handle", thumb);
            var indicator = (Border)thumb.Template.FindName("Indicator", thumb);
            await Assert.That(handle.ActualWidth).IsEqualTo(4d);
            await Assert.That(handle.ActualHeight).IsEqualTo(44d);
            await Assert.That(((SolidColorBrush)handle.Background).Color).IsEqualTo(colors.Primary.GetColor(scheme));
            await Assert.That(((SolidColorBrush)rail.Fill).Color).IsEqualTo(colors.Primary.GetColor(scheme));
            await Assert.That(((SolidColorBrush)rail.InactiveFill).Color).IsEqualTo(colors.SecondaryContainer.GetColor(scheme));
            await Assert.That(((SolidColorBrush)rail.ActiveStop).Color).IsEqualTo(colors.OnPrimary.GetColor(scheme));
            await Assert.That(((SolidColorBrush)rail.InactiveStop).Color).IsEqualTo(colors.OnSecondaryContainer.GetColor(scheme));
            await Assert.That(((SolidColorBrush)indicator.Background).Color).IsEqualTo(colors.InverseSurface.GetColor(scheme));
            slider.IsEnabled = false;
            Layout(slider);
            await Assert.That(((SolidColorBrush)rail.Fill).Color).IsEqualTo(colors.OnSurface.GetColor(scheme));
            await Assert.That(handle.Opacity).IsEqualTo(.38);
        }
    }

    [Test]
    public async Task DiscreteTrackFollowsNativeSliderAndKeepsExplicitTicks()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var slider = new Slider
        {
            Style = (Style)styles["MaterialDesign3.MaterialDesignDiscreteVerticalSlider"],
            Ticks = new DoubleCollection { 0, 2, 7, 10 },
            Value = 2,
            IsDirectionReversed = true
        };
        var track = Layout(slider);
        var rail = (SliderTrack)slider.Template.FindName("Rail", slider);
        await Assert.That(track.Orientation).IsEqualTo(Orientation.Vertical);
        await Assert.That(rail.IsDirectionReversed).IsTrue();
        await Assert.That(rail.ShowTicks).IsTrue();
        await Assert.That(rail.Ticks.Count).IsEqualTo(4);
        await Assert.That(track.Thumb.ActualHeight).IsEqualTo(rail.ReservedSpace);
        Slider.IncreaseSmall.Execute(null, slider);
        Layout(slider);
        await Assert.That(slider.Value).IsEqualTo(7d);
        await Assert.That(rail.Value).IsEqualTo(7d);
    }

    [Test]
    public async Task MaterialDesign2RetainsItsSliderTemplate()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml");
        var slider = new Slider { Style = (Style)styles[typeof(Slider)] };
        await Assert.That(slider.Template).IsSameReferenceAs(styles["MaterialDesignSliderHorizontal"]);
    }
}
