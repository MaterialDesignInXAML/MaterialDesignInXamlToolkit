using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Threading;
using MaterialColorUtilities;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class TabControlTests
{
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task TabHeadersFollowSelectionAndTheme(bool secondary)
    {
        try
        {
            await CheckTabHeaders(secondary);
        }
        finally
        {
            // Release the header ScrollViewer's weak event handlers on their owning STA thread.
            Dispatcher.CurrentDispatcher.InvokeShutdown();
        }
    }

    private static async Task CheckTabHeaders(bool secondary)
    {
        var panel = new StackPanel();
        panel.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml"));
        var tabs = new TabControl();
        if (secondary)
            tabs.Style = (Style)panel.FindResource("MaterialDesignSecondaryTabControl");

        var first = new TabItem { Header = "Flights", Content = new TextBlock { Text = "Flight details" } };
        var second = new TabItem { Header = "Hotels", Content = new TextBlock { Text = "Hotel details" } };
        TabAssist.SetHeaderIcon(first, PackIconKind.Airplane);
        tabs.Items.Add(first);
        tabs.Items.Add(second);
        panel.Children.Add(tabs);

        void Arrange()
        {
            panel.Measure(new Size(600, 300));
            panel.Arrange(new Rect(0, 0, 600, 300));
            panel.Dispatcher.Invoke(() => { }, DispatcherPriority.Loaded);
            panel.UpdateLayout();
        }

        var colors = new MaterialDynamicColors();
        var seed = Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo));
        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            panel.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
            var scheme = new SchemeTonalSpot(seed, mode == BaseTheme.Dark, 0);
            tabs.SelectedIndex = 0;
            Arrange();

            var header = (DockPanel)first.Template.FindName("Header", first);
            var label = (ContentPresenter)first.Template.FindName("Label", first);
            await Assert.That(TextBlock.GetLineStackingStrategy(label)).IsEqualTo(LineStackingStrategy.BlockLineHeight);
            await Assert.That(TextBlock.GetLineHeight(label)).IsEqualTo(20d);
            var indicator = (Border)first.Template.FindName("SelectionHighlightBorder", first);
            var host = (ContentPresenter)tabs.Template.FindName("PART_SelectedContentHost", tabs);
            await Assert.That(first.ActualHeight).IsEqualTo(secondary ? 48d : 64d);
            await Assert.That(indicator.Visibility).IsEqualTo(Visibility.Visible);
            await Assert.That(indicator.ActualHeight).IsEqualTo(secondary ? 2d : 3d);
            await Assert.That(indicator.ActualWidth).IsEqualTo(secondary ? first.ActualWidth : header.ActualWidth);
            await Assert.That(((SolidColorBrush)indicator.Background).Color).IsEqualTo(colors.Primary.GetColor(scheme));
            var selectedColor = secondary ? colors.OnSurface.GetColor(scheme) : colors.Primary.GetColor(scheme);
            await Assert.That(((SolidColorBrush)TextElement.GetForeground(header)).Color).IsEqualTo(selectedColor);
            await Assert.That(((SolidColorBrush)((TextBlock)first.Content).Foreground).Color).IsEqualTo(colors.OnSurface.GetColor(scheme));

            tabs.SelectedIndex = 1;
            Arrange();
            await Assert.That(host.Content).IsEqualTo(second.Content);
            await Assert.That(indicator.Visibility).IsEqualTo(Visibility.Hidden);
            await Assert.That(((SolidColorBrush)TextElement.GetForeground(header)).Color).IsEqualTo(colors.OnSurfaceVariant.GetColor(scheme));
            first.IsEnabled = false;
            await Assert.That(((Ripple)first.Template.FindName("Ripple", first)).Opacity).IsEqualTo(0.38);
            first.IsEnabled = true;
        }
    }

    [Test]
    public async Task MaterialDesign2KeepsLegacyTabStyles()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml");
        var tab = new TabItem { Style = (Style)styles[typeof(TabItem)] };
        await Assert.That(tab.MinWidth).IsEqualTo(90d);
        await Assert.That(tab.Height).IsEqualTo(48d);
        await Assert.That(styles.Contains("MaterialDesignSecondaryTabControl")).IsFalse();
    }
}
