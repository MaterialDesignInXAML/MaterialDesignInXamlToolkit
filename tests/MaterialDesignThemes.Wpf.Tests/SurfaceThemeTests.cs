using System.Windows.Media;
using System.Windows.Threading;
using MaterialColorUtilities;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class SurfaceThemeTests
{
    private static StackPanel CreatePanel(params UIElement[] controls)
    {
        var panel = new StackPanel();
        panel.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml"));
        foreach (var control in controls) panel.Children.Add(control);
        return panel;
    }

    private static void Layout(StackPanel panel)
    {
        panel.Measure(new Size(500, 1000));
        panel.Arrange(new Rect(panel.DesiredSize));
        panel.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
        panel.UpdateLayout();
    }

    private static SchemeTonalSpot ApplyTheme(StackPanel panel, BaseTheme mode)
    {
        panel.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
        Layout(panel);
        return new SchemeTonalSpot(Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo)), mode == BaseTheme.Dark, 0);
    }

    [Test]
    public async Task CardsAndDividersFollowSurfaceRoles()
    {
        var elevated = new Card();
        var filled = new Card();
        var outlined = new Card();
        var horizontal = new Separator();
        var vertical = new Separator { Height = 24 };
        var panel = CreatePanel(elevated, filled, outlined, horizontal, vertical);
        filled.Style = (Style)panel.FindResource("MaterialDesignFilledCard");
        outlined.Style = (Style)panel.FindResource("MaterialDesignOutlinedCard");
        vertical.Style = (Style)panel.FindResource("MaterialDesignVerticalSeparator");
        var colors = new MaterialDynamicColors();

        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            var scheme = ApplyTheme(panel, mode);
            await Assert.That(((SolidColorBrush)elevated.Background).Color).IsEqualTo(colors.SurfaceContainerLow.GetColor(scheme));
            await Assert.That(ElevationAssist.GetElevation(elevated)).IsEqualTo(Elevation.Dp1);
            await Assert.That(elevated.UniformCornerRadius).IsEqualTo(12d);
            await Assert.That(((SolidColorBrush)filled.Background).Color).IsEqualTo(colors.SurfaceContainerHighest.GetColor(scheme));
            await Assert.That(ElevationAssist.GetElevation(filled)).IsEqualTo(Elevation.Dp0);
            await Assert.That(((SolidColorBrush)outlined.Background).Color).IsEqualTo(colors.Surface.GetColor(scheme));
            await Assert.That(((SolidColorBrush)outlined.BorderBrush).Color).IsEqualTo(colors.OutlineVariant.GetColor(scheme));
            await Assert.That(outlined.BorderThickness).IsEqualTo(new Thickness(1));
            await Assert.That(horizontal.ActualHeight).IsEqualTo(1d);
            await Assert.That(vertical.ActualWidth).IsEqualTo(1d);
            await Assert.That(((SolidColorBrush)horizontal.Background).Color).IsEqualTo(colors.OutlineVariant.GetColor(scheme));
        }
    }

    [Test]
    public async Task BadgeSizesColorsAndVisibilityFollowContent()
    {
        var badge = new Badged { Badge = "3" };
        var dot = new Badged { Badge = true };
        var panel = CreatePanel(badge, dot);
        dot.Style = (Style)panel.FindResource("MaterialDesignMiniBadge");
        var colors = new MaterialDynamicColors();
        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            var scheme = ApplyTheme(panel, mode);
            var pill = (Border)badge.Template.FindName("PART_BadgeContainer", badge);
            var small = (Border)dot.Template.FindName("PART_BadgeContainer", dot);
            await Assert.That(small.ActualWidth).IsEqualTo(6d);
            await Assert.That(pill.ActualHeight).IsEqualTo(16d);
            await Assert.That(((SolidColorBrush)pill.Background).Color).IsEqualTo(colors.Error.GetColor(scheme));
            await Assert.That((badge.BadgeForeground as SolidColorBrush)?.Color).IsEqualTo(colors.OnError.GetColor(scheme));
        }
        badge.Badge = null;
        Layout(panel);
        var container = (Border)badge.Template.FindName("PART_BadgeContainer", badge);
        await Assert.That(container.Visibility).IsEqualTo(Visibility.Collapsed);
    }

    [Test]
    public async Task ListsPreserveSelectionAndRowSizes()
    {
        var list = new ListBox();
        var view = new ListView();
        var panel = CreatePanel(list, view);
        var row = new ListBoxItem { Content = "Inbox" };
        list.Items.Add(row);
        list.Items.Add(new ListBoxItem { Style = (Style)panel.FindResource("MaterialDesignTwoLineListBoxItem") });
        list.Items.Add(new ListBoxItem { Style = (Style)panel.FindResource("MaterialDesignThreeLineListBoxItem") });
        list.SelectedIndex = 0;
        view.Items.Add("Documents");
        var colors = new MaterialDynamicColors();

        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            var scheme = ApplyTheme(panel, mode);
            var selection = (Border)row.Template.FindName("Selection", row);
            await Assert.That(selection.Visibility).IsEqualTo(Visibility.Visible);
            await Assert.That(((SolidColorBrush)selection.Background).Color).IsEqualTo(colors.SecondaryContainer.GetColor(scheme));
            await Assert.That(((SolidColorBrush)row.Foreground).Color).IsEqualTo(colors.OnSecondaryContainer.GetColor(scheme));
            await Assert.That(row.ActualHeight).IsEqualTo(56d);
            await Assert.That(((ListBoxItem)list.Items[1]).ActualHeight).IsEqualTo(72d);
            await Assert.That(((ListBoxItem)list.Items[2]).ActualHeight).IsEqualTo(88d);
            await Assert.That(((ListViewItem)view.ItemContainerGenerator.ContainerFromIndex(0)).ActualHeight).IsEqualTo(56d);
        }
        ListBoxItemAssist.SetShowSelection(list, false);
        Layout(panel);
        await Assert.That(((Border)row.Template.FindName("Selection", row)).Visibility).IsEqualTo(Visibility.Collapsed);
    }

    [Test]
    public async Task RoundedListsClipTheSurfaceAndRespondToSelection()
    {
        var continuous = new ListBox();
        var segmented = new ListBox();
        var navigation = new ListBox();
        var panel = CreatePanel(continuous, segmented, navigation);
        continuous.Style = (Style)panel.FindResource("MaterialDesignRoundedListBox");
        segmented.Style = (Style)panel.FindResource("MaterialDesignSegmentedListBox");
        navigation.Style = (Style)panel.FindResource("MaterialDesignNavigationPrimaryListBox");
        foreach (var list in new[] { continuous, segmented, navigation })
        {
            list.Items.Add("First");
            list.Items.Add("Second");
            list.SelectedIndex = 0;
        }

        var colors = new MaterialDynamicColors();
        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            var scheme = ApplyTheme(panel, mode);
            await Assert.That(continuous.Clip.FillContains(new Point(1, 1))).IsFalse();
            await Assert.That(continuous.Clip.FillContains(new Point(20, 20))).IsTrue();
            var first = (ListBoxItem)segmented.ItemContainerGenerator.ContainerFromIndex(0);
            var second = (ListBoxItem)segmented.ItemContainerGenerator.ContainerFromIndex(1);
            await Assert.That(first.BorderThickness).IsEqualTo(new Thickness(0));
            await Assert.That(ListBoxItemAssist.GetCornerRadius(first)).IsEqualTo(new CornerRadius(16));
            await Assert.That(ListBoxItemAssist.GetCornerRadius(second)).IsEqualTo(new CornerRadius(4));
            segmented.SelectedIndex = 1;
            Layout(panel);
            await Assert.That(ListBoxItemAssist.GetCornerRadius(first)).IsEqualTo(new CornerRadius(4));
            await Assert.That(ListBoxItemAssist.GetCornerRadius(second)).IsEqualTo(new CornerRadius(16));
            var row = (ListBoxItem)navigation.ItemContainerGenerator.ContainerFromIndex(0);
            var selection = (Border)row.Template.FindName("Selection", row);
            await Assert.That(((SolidColorBrush)selection.Background).Color).IsEqualTo(colors.PrimaryContainer.GetColor(scheme));
            await Assert.That(((SolidColorBrush)row.Foreground).Color).IsEqualTo(colors.OnPrimaryContainer.GetColor(scheme));
            segmented.SelectedIndex = 0;
        }
    }

    [Test]
    public async Task MaterialDesign2KeepsLegacyStyles()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml");
        var badge = new Badged { Style = (Style)styles["MaterialDesignBadge"] };
        var row = new ListBoxItem { Style = (Style)styles[typeof(ListBoxItem)] };
        await Assert.That(badge.BadgeColorZoneMode).IsEqualTo(ColorZoneMode.PrimaryLight);
        await Assert.That(row.Padding).IsEqualTo(new Thickness(8));
        await Assert.That(styles.Contains("MaterialDesignFilledCard")).IsFalse();
        await Assert.That(styles.Contains("MaterialDesignInsetSeparator")).IsFalse();
        await Assert.That(styles.Contains("MaterialDesignRoundedListBox")).IsFalse();
        await Assert.That(styles.Contains("MaterialDesignSegmentedListBox")).IsFalse();
    }
}
