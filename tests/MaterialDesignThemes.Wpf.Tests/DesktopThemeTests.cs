using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Threading;
using MaterialColorUtilities;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class DesktopThemeTests
{
    private static Color ColorOf(Brush brush) => ((SolidColorBrush)brush).Color;

    [Test]
    public async Task DesktopControlsFollowThemeChanges()
    {
        var panel = new StackPanel();
        panel.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml"));
        var group = new GroupBox { Header = "Settings" };
        var card = new GroupBox { Header = "Card", Style = (Style)panel.FindResource("MaterialDesignCardGroupBox") };
        var expander = new Expander { Header = "Options", Content = "Details", IsExpanded = true };
        var tree = new TreeView();
        var node = new TreeViewItem { Header = "Projects", IsSelected = true };
        tree.Items.Add(node);
        var list = new TreeListView { ItemsSource = new[] { "Files" }, SelectedIndex = 0 };
        var grid = new DataGrid { ItemsSource = new[] { new { Name = "Report" } }, SelectedIndex = 0 };
        foreach (var control in new Control[] { group, card, expander, tree, list, grid })
            panel.Children.Add(control);

        var colors = new MaterialDynamicColors();
        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            panel.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
            panel.Measure(new Size(640, 900));
            panel.Arrange(new Rect(panel.DesiredSize));
            panel.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
            panel.UpdateLayout();
            var scheme = new SchemeTonalSpot(Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo)), mode == BaseTheme.Dark, 0);
            var header = (ToggleButton)expander.Template.FindName("HeaderSite", expander);
            var item = (TreeListViewItem)list.ItemContainerGenerator.ContainerFromIndex(0);
            var row = (DataGridRow)grid.ItemContainerGenerator.ContainerFromIndex(0);
            var border = (Border)row.Template.FindName("DGR_Border", row);
            await Assert.That(ColorOf(group.BorderBrush)).IsEqualTo(colors.OutlineVariant.GetColor(scheme));
            await Assert.That(ColorOf(card.Background)).IsEqualTo(colors.SurfaceContainerHighest.GetColor(scheme));
            await Assert.That(ColorOf(header.Foreground)).IsEqualTo(colors.Primary.GetColor(scheme));
            await Assert.That(ColorOf((Brush)grid.FindResource("MaterialDesign.Brush.Primary"))).IsEqualTo(colors.Primary.GetColor(scheme));
            await Assert.That(ColorOf(grid.Background)).IsEqualTo(colors.Surface.GetColor(scheme));
            await Assert.That(ColorOf(border.Background)).IsEqualTo(colors.SecondaryContainer.GetColor(scheme));
            await Assert.That(ColorOf(node.Background)).IsEqualTo(colors.SecondaryContainer.GetColor(scheme));
            await Assert.That(ColorOf(item.Background)).IsEqualTo(colors.SecondaryContainer.GetColor(scheme));
            foreach (var selected in new Control[] { node, item, row })
                await Assert.That(ColorOf(selected.Foreground)).IsEqualTo(colors.OnSecondaryContainer.GetColor(scheme));

            header.SetCurrentValue(ToggleButton.IsCheckedProperty, false);
            await Assert.That(expander.IsExpanded).IsFalse();
            await Assert.That(ColorOf(header.Foreground)).IsEqualTo(colors.OnSurface.GetColor(scheme));
            header.SetCurrentValue(ToggleButton.IsCheckedProperty, true);
            await Assert.That(expander.IsExpanded).IsTrue();
        }
    }

    [Test]
    public async Task EditorsScrollbarsAndAlertsFollowTheActiveScheme()
    {
        var panel = new StackPanel();
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        panel.Resources.MergedDictionaries.Add(styles);
        var field = new AutoSuggestBox { Suggestions = new[] { "Berlin", "Brussels" } };
        var outlined = new AutoSuggestBox { Style = (Style)styles["MaterialDesignOutlinedAutoSuggestBox"] };
        var number = new NumericUpDown { Value = 3, Maximum = 4 };
        var viewer = new ScrollViewer
        {
            Height = 140, Width = 160, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            Content = new Border { Width = 320, Height = 400 }
        };
        var alert = new Alert { Severity = Severity.Error, ShowCloseButton = true, Content = "Try again" };
        foreach (var control in new Control[] { field, outlined, number, viewer, alert })
            panel.Children.Add(control);

        var colors = new MaterialDynamicColors();
        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            panel.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
            panel.Measure(new Size(640, 900));
            panel.Arrange(new Rect(panel.DesiredSize));
            panel.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
            panel.UpdateLayout();
            var scheme = new SchemeTonalSpot(Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo)), mode == BaseTheme.Dark, 0);
            await Assert.That(ColorOf(field.DropDownBackground!)).IsEqualTo(colors.SurfaceContainer.GetColor(scheme));
            await Assert.That(ColorOf(field.Background)).IsEqualTo(colors.SurfaceContainerHighest.GetColor(scheme));
            await Assert.That(ColorOf(outlined.BorderBrush)).IsEqualTo(colors.Outline.GetColor(scheme));
            await Assert.That(ColorOf(number.Background)).IsEqualTo(colors.SurfaceContainerHighest.GetColor(scheme));
            await Assert.That(ColorOf(alert.Background)).IsEqualTo(colors.ErrorContainer.GetColor(scheme));
            await Assert.That(ColorOf(alert.Foreground)).IsEqualTo(colors.OnErrorContainer.GetColor(scheme));
            foreach (string name in new[] { "PART_HorizontalScrollBar", "PART_VerticalScrollBar" })
            {
                var bar = (ScrollBar)viewer.Template.FindName(name, viewer);
                await Assert.That(ScrollBarAssist.GetThumbCornerRadius(bar)).IsEqualTo(new CornerRadius(6));
                await Assert.That(ColorOf((Brush)bar.FindResource("MaterialDesign.Brush.Foreground"))).IsEqualTo(colors.OnSurfaceVariant.GetColor(scheme));
            }
        }

        var increment = (RepeatButton)number.Template.FindName("PART_IncreaseButton", number);
        increment.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        await Assert.That(number.Value).IsEqualTo(4);
        await Assert.That(increment.IsEnabled).IsFalse();
        bool closed = false;
        alert.CloseClick += (_, _) => closed = true;
        Alert.CloseCommand.Execute(null, alert);
        await Assert.That(closed).IsTrue();
    }

    [Test]
    public async Task RatingsAndDesktopLayoutUseSchemeColorsInBothModes()
    {
        var panel = new StackPanel();
        panel.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml"));
        var rating = new RatingBar { Min = 0, ValueIncrements = 0.5, Value = 2.5 };
        var status = new StatusBar();
        var item = new StatusBarItem { Content = "Saved" };
        status.Items.Add(item);
        var label = new Label { Content = "_Title" };
        var link = new Hyperlink(new Run("Reset"));
        var row = new GridSplitter { Height = 12, HorizontalAlignment = HorizontalAlignment.Stretch };
        var column = new GridSplitter { Width = 12, Height = 100, ResizeDirection = GridResizeDirection.Columns };
        foreach (var control in new FrameworkElement[] { rating, status, label, new TextBlock(link), row, column })
            panel.Children.Add(control);

        var colors = new MaterialDynamicColors();
        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            panel.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
            panel.Measure(new Size(640, 900));
            panel.Arrange(new Rect(panel.DesiredSize));
            panel.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
            panel.UpdateLayout();
            var scheme = new SchemeTonalSpot(Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo)), mode == BaseTheme.Dark, 0);
            var half = rating.RatingButtons[2];
            var icon = (Ripple)half.Template.FindName("Icon", half);
            var stops = ((LinearGradientBrush)icon.Foreground).GradientStops;
            await Assert.That(stops[0].Offset).IsEqualTo(0.5);
            await Assert.That(stops[0].Color).IsEqualTo(colors.Primary.GetColor(scheme));
            await Assert.That(stops[1].Color.A).IsEqualTo((byte)0);
            await Assert.That(ColorOf(status.Background)).IsEqualTo(colors.SurfaceContainer.GetColor(scheme));
            await Assert.That(ColorOf(item.Foreground)).IsEqualTo(colors.OnSurfaceVariant.GetColor(scheme));
            await Assert.That(ColorOf(label.Foreground)).IsEqualTo(colors.OnSurfaceVariant.GetColor(scheme));
            await Assert.That(ColorOf(link.Foreground)).IsEqualTo(colors.Primary.GetColor(scheme));
            await Assert.That(ColorOf(column.Foreground)).IsEqualTo(colors.Outline.GetColor(scheme));
            await Assert.That(((Border)column.Template.FindName("Handle", column)).Height).IsEqualTo(32d);
            await Assert.That(((Border)row.Template.FindName("Handle", row)).Width).IsEqualTo(32d);
        }
    }

    [Test]
    public async Task LegacyDesktopControlsKeepTheirOriginalStyles()
    {
        var legacy = MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml");
        foreach (string key in new[] { "MaterialDesign3.SuggestionField", "MaterialDesign3.NumericEditorBase", "MaterialDesign3.ScrollBarBase", "MaterialDesign3.ScrollViewerBase" })
            await Assert.That(legacy.Contains(key)).IsFalse();
        await Assert.That(legacy.Contains(typeof(Alert))).IsFalse();
        await Assert.That(legacy.Contains("MaterialDesignRatingBar")).IsFalse();
        await Assert.That(legacy.Contains("MaterialDesign3.StatusBarBase")).IsFalse();
        await Assert.That(legacy.Contains("MaterialDesign3.LabelBase")).IsFalse();
        foreach (string type in new[] { "GroupBox", "Expander", "DataGrid", "TreeView", "TreeListView" })
        {
            await Assert.That(legacy.Contains("MaterialDesign" + type)).IsTrue();
            await Assert.That(legacy.Contains("MaterialDesign3." + type + "Base")).IsFalse();
        }
    }
}
