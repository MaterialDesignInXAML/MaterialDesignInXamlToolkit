using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using MaterialColorUtilities;
using MaterialDesignThemes.Wpf.Behaviors.Internal;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class RadioButtonTests
{
    [Test]
    public async Task RadioButtonsFollowSelectionAndThemeChanges()
    {
        var panel = new StackPanel();
        panel.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml"));
        var theme = Theme.Create(BaseTheme.Light, Colors.Indigo, Colors.Lime);
        var colors = new MaterialDynamicColors();
        var seed = Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo));
        var first = new RadioButton { Content = "First", GroupName = "Options" };
        var second = new RadioButton { Content = "Second", GroupName = "Options" };
        panel.Children.Add(first);
        panel.Children.Add(second);
        panel.Measure(new Size(400, 200));
        panel.Arrange(new Rect(panel.DesiredSize));
        panel.Dispatcher.Invoke(() => { }, DispatcherPriority.DataBind);

        var ring = (Ellipse)first.Template.FindName("Ring", first);
        var dot = (Ellipse)first.Template.FindName("Dot", first);
        var focusRing = (Ellipse)first.Template.FindName("FocusRing", first);
        await Assert.That(KeyboardFocusAssist.GetTrack(first)).IsTrue();
        var state = (Ellipse)first.Template.FindName("StateLayer", first);
        var host = (Viewbox)first.Template.FindName("IconHost", first);
        await Assert.That(first.ActualHeight).IsEqualTo(48d);
        await Assert.That(state.Width).IsEqualTo(40d);
        await Assert.That(host.Width).IsEqualTo(20d);
        await Assert.That(dot.Width).IsEqualTo(10d);

        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            theme.SetBaseTheme(mode);
            panel.Resources.SetTheme(theme);
            var scheme = new SchemeTonalSpot(seed, mode == BaseTheme.Dark, 0);
            first.IsChecked = true;
            await Assert.That(focusRing.Visibility).IsEqualTo(Visibility.Collapsed);
            await Assert.That(dot.Visibility).IsEqualTo(Visibility.Visible);
            await Assert.That(((SolidColorBrush)ring.Stroke).Color).IsEqualTo(colors.Primary.GetColor(scheme));
            await Assert.That(((SolidColorBrush)state.Fill).Color).IsEqualTo(colors.Primary.GetColor(scheme));
            await Assert.That(((SolidColorBrush)first.Foreground).Color).IsEqualTo(colors.OnSurface.GetColor(scheme));

            first.IsEnabled = false;
            await Assert.That(host.Opacity).IsEqualTo(0.38);
            await Assert.That(((SolidColorBrush)ring.Stroke).Color).IsEqualTo(colors.OnSurface.GetColor(scheme));
            first.IsEnabled = true;
            second.IsChecked = true;
            await Assert.That(first.IsChecked).IsFalse();
            await Assert.That(dot.Visibility).IsEqualTo(Visibility.Collapsed);
            await Assert.That(((SolidColorBrush)ring.Stroke).Color).IsEqualTo(colors.OnSurfaceVariant.GetColor(scheme));
        }

        RadioButtonAssist.SetRadioButtonSize(first, 32);
        RadioButtonAssist.SetContentPlacement(first, Dock.Top);
        await Assert.That(host.Width).IsEqualTo(32d);
        await Assert.That(DockPanel.GetDock((Grid)first.Template.FindName("IconWrapper", first))).IsEqualTo(Dock.Bottom);
    }

    [Test]
    public async Task MaterialDesign2RetainsItsRadioButtonSizeAndSwatch()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml");
        var radio = new RadioButton { Style = (Style)styles[typeof(RadioButton)] };
        radio.Resources.SetTheme(Theme.Create(BaseTheme.Dark, Colors.Indigo, Colors.Lime));
        await Assert.That(KeyboardFocusAssist.GetTrack(radio)).IsFalse();
        await Assert.That(RadioButtonAssist.GetRadioButtonSize(radio)).IsEqualTo(18d);
        await Assert.That(((SolidColorBrush)radio.Background).Color).IsEqualTo(Colors.Indigo);
    }
}
