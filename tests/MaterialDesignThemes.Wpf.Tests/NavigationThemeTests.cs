using System.Windows.Media;
using System.Windows.Threading;
using MaterialColorUtilities;
using MaterialDesignThemes.Wpf.Behaviors.Internal;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class NavigationThemeTests
{
    private static void Layout(FrameworkElement panel)
    {
        panel.Measure(new Size(480, 900));
        panel.Arrange(new Rect(panel.DesiredSize));
        panel.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
        panel.UpdateLayout();
    }

    private static SchemeTonalSpot ApplyTheme(FrameworkElement panel, BaseTheme mode)
    {
        panel.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
        Layout(panel);
        return new SchemeTonalSpot(Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo)), mode == BaseTheme.Dark, 0);
    }

    [Test]
    public async Task DestinationsFollowSelectionAndSchemeChanges()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var colors = new MaterialDynamicColors();
        foreach (var (variant, width, height) in new[] { ("Bar", 64d, 32d), ("Rail", 56d, 32d), ("Drawer", 336d, 56d) })
        {
            var list = new ListBox { Style = (Style)styles[$"MaterialDesign3.Navigation{variant}ListBox"] };
            var row = new ListBoxItem { Content = "Home" };
            list.Items.Add(row);
            list.Items.Add("Library");
            foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
            {
                list.SelectedIndex = 0;
                var scheme = ApplyTheme(list, mode);
                var focus = (Border)row.Template.FindName("FocusRing", row);
                await Assert.That(KeyboardFocusAssist.GetTrack(row)).IsTrue();
                await Assert.That(focus.Visibility).IsEqualTo(Visibility.Collapsed);
                await Assert.That(focus.BorderBrush).IsEqualTo(row.Foreground);
                await Assert.That(row.FontSize).IsEqualTo(variant == "Drawer" ? 14d : 12d);
                await Assert.That(TextBlock.GetLineStackingStrategy(row)).IsEqualTo(LineStackingStrategy.BlockLineHeight);
                await Assert.That(TextBlock.GetLineHeight(row)).IsEqualTo(variant == "Drawer" ? 20d : 16d);
                var indicator = (Border)row.Template.FindName("Indicator", row);
                var icon = (PackIcon)row.Template.FindName("Icon", row);
                await Assert.That(indicator.ActualWidth).IsEqualTo(width);
                await Assert.That(indicator.ActualHeight).IsEqualTo(height);
                await Assert.That(((SolidColorBrush)indicator.Background).Color).IsEqualTo(colors.SecondaryContainer.GetColor(scheme));
                await Assert.That(((SolidColorBrush)row.Foreground).Color).IsEqualTo(colors.OnSecondaryContainer.GetColor(scheme));
                await Assert.That(icon.Kind).IsEqualTo(PackIconKind.Circle);
                list.SelectedIndex = 1;
                Layout(list);
                await Assert.That(indicator.Visibility).IsEqualTo(Visibility.Collapsed);
                await Assert.That(focus.BorderBrush).IsEqualTo(row.Foreground);
                await Assert.That(icon.Kind).IsEqualTo(PackIconKind.CircleOutline);
                await Assert.That(((SolidColorBrush)row.Foreground).Color).IsEqualTo(colors.OnSurfaceVariant.GetColor(scheme));
            }
        }
    }

    [Test]
    public async Task RailKeepsCustomIconsLabelsAndIndicatorSize()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.NavigationRail.xaml");
        var rail = new ListBox { Style = (Style)styles["MaterialDesign3.NavigationRailListBox"] };
        var row = new ListBoxItem { Content = "Mail" };
        NavigationRailAssist.SetSelectedIcon(row, PackIconKind.Email);
        NavigationRailAssist.SetIsTextVisible(row, false);
        NavigationRailAssist.SetSelectionWidth(row, 48);
        rail.Items.Add(row);
        rail.SelectedIndex = 0;
        Layout(rail);
        await Assert.That(((PackIcon)row.Template.FindName("Icon", row)).Kind).IsEqualTo(PackIconKind.Email);
        await Assert.That(((Border)row.Template.FindName("Indicator", row)).ActualWidth).IsEqualTo(48d);
        await Assert.That(((ContentPresenter)row.Template.FindName("Label", row)).Visibility).IsEqualTo(Visibility.Collapsed);
    }

    [Test]
    public async Task AppBarsChangeSurfaceWhenScrolledAndDrawerFollowsOpenMode()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var colors = new MaterialDynamicColors();
        var panel = new StackPanel();
        var host = new DrawerHost { Style = (Style)styles[typeof(DrawerHost)] };
        panel.Children.Add(host);
        foreach (var (variant, height) in new[] { ("Small", 64d), ("CenterAligned", 64d), ("Medium", 112d), ("Large", 152d) })
        {
            var bar = new TopAppBar { Title = "Library", Style = (Style)styles[$"MaterialDesign3.{variant}TopAppBar"] };
            panel.Children.Add(bar);
            foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
            {
                host.OpenMode = DrawerHostOpenMode.Standard;
                bar.ScrollOffset = 0;
                var scheme = ApplyTheme(panel, mode);
                await Assert.That(bar.ActualHeight).IsEqualTo(height);
                await Assert.That(((SolidColorBrush)bar.Background).Color).IsEqualTo(colors.Surface.GetColor(scheme));
                await Assert.That(((SolidColorBrush)host.LeftDrawerBackground!).Color).IsEqualTo(colors.Surface.GetColor(scheme));
                host.OpenMode = DrawerHostOpenMode.Modal;
                bar.ScrollOffset = 1;
                Layout(panel);
                await Assert.That(bar.ActualHeight).IsEqualTo(Math.Max(64, height - 1));
                await Assert.That(((SolidColorBrush)bar.Background).Color).IsEqualTo(colors.SurfaceContainer.GetColor(scheme));
                await Assert.That(((SolidColorBrush)host.LeftDrawerBackground!).Color).IsEqualTo(colors.SurfaceContainerLow.GetColor(scheme));

                var compact = (TextBlock)bar.Template.FindName("TitleText", bar);
                var expanded = (TextBlock)bar.Template.FindName("ExpandedTitle", bar);
                bar.ScrollOffset = 200;
                Layout(panel);
                await Assert.That(bar.ActualHeight).IsEqualTo(64d);
                await Assert.That(compact.Opacity).IsEqualTo(1d);
                await Assert.That(expanded.Opacity).IsEqualTo(0d);
                bar.ScrollOffset = 0;
                Layout(panel);
                await Assert.That(bar.ActualHeight).IsEqualTo(height);
                await Assert.That(compact.Opacity).IsEqualTo(height == 64 ? 1d : 0d);
                await Assert.That(expanded.Opacity).IsEqualTo(height == 64 ? 0d : 1d);
            }
        }

        var legacy = MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml");
        await Assert.That(legacy.Contains(typeof(TopAppBar))).IsFalse();
        await Assert.That(legacy.Contains("MaterialDesign3.NavigationDrawerHost")).IsFalse();
    }
}
