using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using MaterialColorUtilities;
using MaterialDesignThemes.Wpf.Behaviors.Internal;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class CheckBoxTests
{
    [Test]
    public async Task CheckBoxStatesFollowThemeChanges()
    {
        var panel = new StackPanel();
        panel.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml"));
        var theme = Theme.Create(BaseTheme.Light, Colors.Indigo, Colors.Lime);
        var seed = Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo));
        var colors = new MaterialDynamicColors();
        var check = new CheckBox { Content = "Options", IsThreeState = true };
        panel.Children.Add(check);
        panel.Measure(new Size(300, 100));
        panel.Arrange(new Rect(panel.DesiredSize));
        var box = (Rectangle)check.Template.FindName("Box", check);
        var mark = (System.Windows.Shapes.Path)check.Template.FindName("Mark", check);
        var state = (Ellipse)check.Template.FindName("StateLayer", check);
        var host = (Viewbox)check.Template.FindName("IconHost", check);
        await Assert.That(check.ActualHeight).IsEqualTo(48d);
        await Assert.That(state.Width).IsEqualTo(40d);
        await Assert.That(host.Width).IsEqualTo(18d);
        await Assert.That(KeyboardFocusAssist.GetTrack(check)).IsTrue();

        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            theme.SetBaseTheme(mode);
            panel.Resources.SetTheme(theme);
            var scheme = new SchemeTonalSpot(seed, mode == BaseTheme.Dark, 0);
            check.IsChecked = false;
            await Assert.That(mark.Visibility).IsEqualTo(Visibility.Collapsed);
            await Assert.That(box.StrokeThickness).IsEqualTo(2d);
            await Assert.That(((SolidColorBrush)box.Stroke).Color).IsEqualTo(colors.OnSurfaceVariant.GetColor(scheme));

            check.IsChecked = true;
            panel.Dispatcher.Invoke(() => { }, DispatcherPriority.DataBind);
            await Assert.That(mark.Visibility).IsEqualTo(Visibility.Visible);
            await Assert.That(mark.Data.Bounds.Height).IsGreaterThan(0d);
            await Assert.That(((SolidColorBrush)box.Fill).Color).IsEqualTo(colors.Primary.GetColor(scheme));
            await Assert.That(((SolidColorBrush)mark.Stroke).Color).IsEqualTo(colors.OnPrimary.GetColor(scheme));
            await Assert.That(((SolidColorBrush)state.Fill).Color).IsEqualTo(colors.Primary.GetColor(scheme));

            check.IsChecked = null;
            panel.Dispatcher.Invoke(() => { }, DispatcherPriority.DataBind);
            await Assert.That(mark.Data.Bounds.Height).IsEqualTo(0d);
            await Assert.That(((SolidColorBrush)box.Fill).Color).IsEqualTo(colors.Primary.GetColor(scheme));
            check.IsEnabled = false;
            await Assert.That(box.Opacity).IsEqualTo(0.38);
            await Assert.That(((SolidColorBrush)box.Fill).Color).IsEqualTo(colors.OnSurface.GetColor(scheme));
            await Assert.That(((SolidColorBrush)mark.Stroke).Color).IsEqualTo(colors.Surface.GetColor(scheme));
            check.IsEnabled = true;
        }

        CheckBoxAssist.SetCheckBoxSize(check, 30);
        CheckBoxAssist.SetContentPlacement(check, Dock.Left);
        await Assert.That(host.Width).IsEqualTo(30d);
        await Assert.That(DockPanel.GetDock((Grid)check.Template.FindName("IconWrapper", check))).IsEqualTo(Dock.Right);
    }

    [Test]
    public async Task MaterialDesign2KeepsItsCheckBoxStyle()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml");
        var check = new CheckBox { Style = (Style)styles[typeof(CheckBox)] };
        check.Resources.SetTheme(Theme.Create(BaseTheme.Dark, Colors.Indigo, Colors.Lime));
        await Assert.That(KeyboardFocusAssist.GetTrack(check)).IsFalse();
        await Assert.That(((SolidColorBrush)check.Background).Color).IsEqualTo(Colors.Indigo);
    }
}
