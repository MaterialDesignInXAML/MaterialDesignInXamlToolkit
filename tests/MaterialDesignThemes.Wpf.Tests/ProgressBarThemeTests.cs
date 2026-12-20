using System.Windows.Media;
using MaterialColorUtilities;
using MaterialDesignThemes.Wpf.Internal;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class ProgressBarThemeTests
{
    [Test]
    public async Task ButtonProgressUsesTheButtonPaletteAndLeavesTheLabelClear()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        foreach (var (variant, size) in new[] { ("Filled", 4), ("FilledTonal", 4), ("Outlined", 4), ("Text", 18), ("Icon", 24), ("FloatingAction", 24) })
        {
            var button = new Button { Style = (Style)styles[$"MaterialDesign{variant}Button"], Content = "Go" };
            button.Resources.MergedDictionaries.Add(styles);
            ButtonProgressAssist.SetMinimum(button, 10);
            ButtonProgressAssist.SetMaximum(button, 50);
            ButtonProgressAssist.SetValue(button, 20);
            foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
            {
                button.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
                ButtonProgressAssist.SetIsIndicatorVisible(button, true);
                button.Measure(new Size(200, 100));
                button.Arrange(new Rect(button.DesiredSize));
                var bar = (ProgressBar)button.Template.FindName("ProgressBar", button);
                var ripple = (Ripple)button.Template.FindName("ripple", button);
                var indicator = (ProgressIndicator)bar.Template.FindName("Indicator", bar);
                await Assert.That(indicator.ActualHeight).IsEqualTo((double)size);
                await Assert.That(indicator.IsCircular).IsEqualTo(size != 4);
                await Assert.That(indicator.Fraction).IsEqualTo(.25);
                await Assert.That(indicator.Active).IsEqualTo(button.Foreground);
                await Assert.That(((SolidColorBrush)indicator.Track).Color).IsEqualTo(((SolidColorBrush)button.Foreground).Color);
                await Assert.That(ripple.Visibility).IsEqualTo(size == 24 ? Visibility.Hidden : Visibility.Visible);
                ButtonProgressAssist.SetIsIndeterminate(button, true);
                await Assert.That(indicator.IsIndeterminate).IsTrue();
                ButtonProgressAssist.SetIsIndeterminate(button, false);
                ButtonProgressAssist.SetIsIndicatorVisible(button, false);
                await Assert.That(bar.Visibility).IsEqualTo(Visibility.Collapsed);
                await Assert.That(ripple.Visibility).IsEqualTo(Visibility.Visible);
            }
        }
    }

    [Test]
    public async Task CircularMotionAdvancesSmoothlyAcrossTheLoop()
    {
        const double turn = 2 * Math.PI;
        var first = ProgressIndicator.CircularMotion(0);
        var previous = first;
        double largestStep = 0;
        double smallestStep = turn;
        for (int frame = 1; frame <= 360; frame++)
        {
            var current = ProgressIndicator.CircularMotion(frame / 360d);
            double step = current.Start - previous.Start;
            largestStep = Math.Max(largestStep, step);
            smallestStep = Math.Min(smallestStep, step);
            previous = current;
        }

        await Assert.That(smallestStep).IsGreaterThan(0d);
        await Assert.That(largestStep).IsLessThan(11 * Math.PI / 180);
        await Assert.That(previous.Start - first.Start).IsEqualTo(4 * turn);
        await Assert.That(previous.Sweep).IsEqualTo(first.Sweep);
        await Assert.That(ProgressIndicator.CircularMotion(.05).Start).IsEqualTo(.4 * turn);
    }

    [Test]
    public async Task CircularTrackRemainsVisibleAtMaximumIndeterminateSweep()
    {
        double sweep = ProgressIndicator.CircularMotion(.5).Sweep;
        await Assert.That(sweep).IsEqualTo(.87 * 2 * Math.PI);
        foreach (double diameter in new[] { 18d, 24d, 40d, 48d })
        {
            var (stroke, gap) = ProgressIndicator.CircularMetrics(diameter, sweep);
            await Assert.That(stroke).IsEqualTo(Math.Min(4, diameter / 10));
            await Assert.That(2 * Math.PI - sweep - 2 * gap).IsGreaterThan(0d);
            await Assert.That(ProgressIndicator.CircularMetrics(diameter, 0).GapAngle).IsEqualTo(0d);
        }
    }

    private static ProgressIndicator Layout(ProgressBar bar)
    {
        bar.Measure(new Size(240, 240));
        bar.Arrange(new Rect(0, 0, 240, 240));
        bar.UpdateLayout();
        return (ProgressIndicator)bar.Template.FindName("Indicator", bar);
    }

    [Test]
    public async Task BothIndicatorsFollowTheMaterialSchemeAndCustomRange()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var colors = new MaterialDynamicColors();
        var seed = Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo));
        foreach (bool circular in new[] { false, true })
        {
            var bar = new ProgressBar
            {
                Style = (Style)(circular ? styles["MaterialDesignCircularProgressBar"] : styles[typeof(ProgressBar)]),
                Minimum = -20,
                Maximum = 60
            };
            foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
            {
                bar.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
                var scheme = new SchemeTonalSpot(seed, mode == BaseTheme.Dark, 0);
                bar.Value = 0;
                var indicator = Layout(bar);
                await Assert.That(indicator.IsCircular).IsEqualTo(circular);
                await Assert.That(indicator.ActualHeight).IsEqualTo(circular ? 40d : 4d);
                await Assert.That(indicator.Fraction).IsEqualTo(.25);
                await Assert.That(((SolidColorBrush)indicator.Active).Color).IsEqualTo(colors.Primary.GetColor(scheme));
                await Assert.That(((SolidColorBrush)indicator.Track).Color).IsEqualTo(colors.SecondaryContainer.GetColor(scheme));
                bar.Value = bar.Maximum;
                await Assert.That(Layout(bar).Fraction).IsEqualTo(1d);
                bar.Value = bar.Minimum;
                await Assert.That(Layout(bar).Fraction).IsEqualTo(0d);
                bar.IsIndeterminate = true;
                await Assert.That(Layout(bar).IsIndeterminate).IsTrue();
                bar.IsIndeterminate = false;
                await Assert.That(Layout(bar).IsIndeterminate).IsFalse();
            }
        }
    }

    [Test]
    public async Task VerticalBarKeepsItsThicknessAndCustomColors()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var bar = new ProgressBar
        {
            Style = (Style)styles["MaterialDesignLinearProgressBar"],
            Orientation = Orientation.Vertical,
            Foreground = Brushes.Blue,
            Background = Brushes.Gray
        };
        var indicator = Layout(bar);
        await Assert.That(bar.ActualWidth).IsEqualTo(4d);
        await Assert.That(indicator.ActualWidth).IsEqualTo(240d);
        await Assert.That(indicator.Active).IsSameReferenceAs(Brushes.Blue);
        await Assert.That(indicator.Track).IsSameReferenceAs(Brushes.Gray);
    }

    [Test]
    public async Task MaterialDesign2KeepsItsOriginalProgressStyles()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml");
        var circular = new ProgressBar { Style = (Style)styles["MaterialDesignCircularProgressBar"] };
        var linear = new ProgressBar { Style = (Style)styles[typeof(ProgressBar)] };
        await Assert.That(circular.Width).IsEqualTo(20d);
        await Assert.That(circular.Height).IsEqualTo(20d);
        await Assert.That(linear.BorderThickness).IsEqualTo(new Thickness(1));
    }
}
