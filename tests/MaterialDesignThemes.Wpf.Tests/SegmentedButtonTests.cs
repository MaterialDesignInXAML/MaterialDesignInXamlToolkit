using System.Windows.Media;
using MaterialColorUtilities;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class SegmentedButtonTests
{
    [Test]
    public async Task SegmentsKeepTheirSizeAndUseTheCurrentScheme()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var theme = Theme.Create(BaseTheme.Light, Colors.Indigo, Colors.Lime);
        var seed = Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo));
        var colors = new MaterialDynamicColors();
        var list = new ListBox
        {
            Style = (Style)styles["SegmentedListBox"],
            ItemsSource = new[] { "Day", "Week", "Month" },
            SelectedIndex = 1
        };

        ListBoxItem Segment(int index) => (ListBoxItem)list.ItemContainerGenerator.ContainerFromIndex(index);
        void Layout()
        {
            list.Measure(new Size(800, 100));
            list.Arrange(new Rect(list.DesiredSize));
        }

        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            theme.SetBaseTheme(mode);
            list.Resources.SetTheme(theme);
            var scheme = new SchemeTonalSpot(seed, mode == BaseTheme.Dark, 0);
            Layout();
            var width = list.ActualWidth;
            await Assert.That(list.ActualHeight).IsEqualTo(40d);
            await Assert.That(((SolidColorBrush)list.BorderBrush).Color).IsEqualTo(colors.Outline.GetColor(scheme));
            await Assert.That(Segment(0).BorderThickness.Left).IsEqualTo(0d);
            await Assert.That(Segment(1).BorderThickness.Left).IsEqualTo(1d);
            await Assert.That(Segment(0).ActualWidth).IsEqualTo(Segment(1).ActualWidth);

            foreach (int index in new[] { 2, 0, 1 })
            {
                list.SelectedIndex = index;
                Layout();
                await Assert.That(list.ActualWidth).IsEqualTo(width);
                await Assert.That(list.SelectedItems.Count).IsEqualTo(1);
                var selected = Segment(index);
                var other = Segment((index + 1) % 3);
                await Assert.That(((SolidColorBrush)selected.Background).Color).IsEqualTo(colors.SecondaryContainer.GetColor(scheme));
                await Assert.That(((SolidColorBrush)selected.Foreground).Color).IsEqualTo(colors.OnSecondaryContainer.GetColor(scheme));
                await Assert.That(((SolidColorBrush)other.Foreground).Color).IsEqualTo(colors.OnSurface.GetColor(scheme));
                await Assert.That(((PackIcon)selected.Template.FindName("Check", selected)).Visibility).IsEqualTo(Visibility.Visible);
                await Assert.That(((PackIcon)other.Template.FindName("Check", other)).Visibility).IsEqualTo(Visibility.Collapsed);
            }
        }

        list.SelectionMode = SelectionMode.Multiple;
        Segment(0).IsSelected = true;
        await Assert.That(list.SelectedItems.Count).IsEqualTo(2);
        list.IsEnabled = false;
        await Assert.That(((Ripple)Segment(0).Template.FindName("Ripple", Segment(0))).Opacity).IsEqualTo(0.38);
    }

    [Test]
    public async Task MaterialDesign2KeepsTheOriginalSegmentedStyle()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml");
        var list = new ListBox { Style = (Style)styles["SegmentedListBox"] };
        await Assert.That(ListBoxItemAssist.GetCornerRadius(list)).IsEqualTo(new CornerRadius(8));
        await Assert.That(list.BorderThickness).IsEqualTo(new Thickness(0));
    }
}
