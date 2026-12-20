using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using MaterialColorUtilities;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class SwitchThemeTests
{
    private static void Layout(ToggleButton button)
    {
        button.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
        button.Measure(new Size(100, 100));
        button.Arrange(new Rect(button.DesiredSize));
        button.UpdateLayout();
    }

    [Test]
    public async Task SwitchUsesSchemeColorsAndMovesImmediatelyWhenTransitionsAreDisabled()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var button = new ToggleButton { Style = (Style)styles[typeof(ToggleButton)] };
        TransitionAssist.SetDisableTransitions(button, true);
        var colors = new MaterialDynamicColors();
        var seed = Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo));

        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            button.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
            var scheme = new SchemeTonalSpot(seed, mode == BaseTheme.Dark, 0);
            Layout(button);
            var track = (Border)button.Template.FindName("Track", button);
            var thumb = (Ellipse)button.Template.FindName("Thumb", button);
            var grid = (Grid)button.Template.FindName("ThumbGrid", button);
            await Assert.That(button.ActualHeight).IsEqualTo(48d);
            await Assert.That(track.ActualWidth).IsEqualTo(52d);
            await Assert.That(track.ActualHeight).IsEqualTo(32d);
            await Assert.That(track.BorderThickness).IsEqualTo(new Thickness(2));
            await Assert.That(thumb.ActualWidth).IsEqualTo(16d);
            await Assert.That(((SolidColorBrush)thumb.Fill).Color).IsEqualTo(colors.Outline.GetColor(scheme));
            await Assert.That(((SolidColorBrush)track.Background).Color).IsEqualTo(colors.SurfaceContainerHighest.GetColor(scheme));

            button.IsChecked = true;
            Layout(button);
            await Assert.That(grid.TranslatePoint(default, button).X).IsEqualTo(20d);
            await Assert.That(thumb.ActualWidth).IsEqualTo(24d);
            await Assert.That(((SolidColorBrush)thumb.Fill).Color).IsEqualTo(colors.OnPrimary.GetColor(scheme));
            await Assert.That(((SolidColorBrush)track.Background).Color).IsEqualTo(colors.Primary.GetColor(scheme));

            button.IsEnabled = false;
            Layout(button);
            await Assert.That(track.Opacity).IsEqualTo(.12);
            await Assert.That(((SolidColorBrush)track.Background).Color).IsEqualTo(colors.OnSurface.GetColor(scheme));
            await Assert.That(((SolidColorBrush)thumb.Fill).Color).IsEqualTo(colors.Surface.GetColor(scheme));
            button.IsChecked = false;
            Layout(button);
            await Assert.That(grid.TranslatePoint(default, button).X).IsEqualTo(0d);
            await Assert.That(thumb.Opacity).IsEqualTo(.38);
            button.IsEnabled = true;
        }
    }

    [Test]
    public async Task OffIconUsesContainerColorAndLargerHandle()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var icon = new PackIcon { Kind = PackIconKind.AirplaneOff };
        var button = new ToggleButton { Content = icon, Style = (Style)styles["MaterialDesignSwitchToggleButton"] };
        button.Resources.SetTheme(Theme.Create(BaseTheme.Light, Colors.Indigo, Colors.Lime));
        Layout(button);
        var thumb = (Ellipse)button.Template.FindName("Thumb", button);
        var track = (Border)button.Template.FindName("Track", button);
        await Assert.That(thumb.ActualWidth).IsEqualTo(24d);
        await Assert.That(((SolidColorBrush)icon.Foreground).Color).IsEqualTo(((SolidColorBrush)track.Background).Color);
    }

    [Test]
    public async Task MaterialDesign2RetainsOriginalSwitchDimensions()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml");
        var button = new ToggleButton { Style = (Style)styles["MaterialDesignSwitchToggleButton"] };
        await Assert.That(button.Width).IsEqualTo(34d);
        await Assert.That(button.BorderThickness).IsEqualTo(new Thickness(1));
    }
}
