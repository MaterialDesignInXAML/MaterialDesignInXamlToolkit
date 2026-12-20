using System.Windows.Controls.Primitives;
using System.Windows.Media;
using MaterialColorUtilities;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class ChipTests
{
    [Test]
    public async Task ChipRolesFollowThemeAndSelection()
    {
        var panel = new StackPanel();
        panel.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("Generic.xaml"));
        panel.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml"));
        Style StyleFor(string name) => (Style)panel.FindResource($"MaterialDesign{name}Chip");

        var assist = new Chip { Content = "Add", Icon = new PackIcon { Kind = PackIconKind.Plus } };
        var filter = new CheckBox { Content = "Open", Style = StyleFor("Filter") };
        var input = new Chip { Content = "Alex", Icon = "A", Style = StyleFor("Input") };
        ChipAssist.SetIsAvatar(input, true);
        var suggestion = new Chip { Content = "Yes", Style = StyleFor("ElevatedSuggestion") };
        panel.Children.Add(assist);
        panel.Children.Add(filter);
        panel.Children.Add(input);
        panel.Children.Add(suggestion);

        var seed = Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo));
        var colors = new MaterialDynamicColors();
        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            panel.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
            panel.Measure(new Size(500, 300));
            panel.Arrange(new Rect(panel.DesiredSize));
            var scheme = new SchemeTonalSpot(seed, mode == BaseTheme.Dark, 0);
            var container = (Border)assist.Template.FindName("Container", assist);
            await Assert.That(container.CornerRadius).IsEqualTo(new CornerRadius(8));
            await Assert.That(assist.ActualHeight).IsEqualTo(32d);
            await Assert.That(((SolidColorBrush)assist.Foreground).Color).IsEqualTo(colors.OnSurface.GetColor(scheme));
            await Assert.That(((SolidColorBrush)assist.IconForeground!).Color).IsEqualTo(colors.Primary.GetColor(scheme));
            await Assert.That(((SolidColorBrush)assist.BorderBrush).Color).IsEqualTo(colors.OutlineVariant.GetColor(scheme));
            await Assert.That(((SolidColorBrush)suggestion.Background).Color).IsEqualTo(colors.SurfaceContainerLow.GetColor(scheme));
            await Assert.That(((SolidColorBrush)suggestion.Foreground).Color).IsEqualTo(colors.OnSurfaceVariant.GetColor(scheme));
            await Assert.That(((Border)input.Template.FindName("IconHost", input)).Width).IsEqualTo(24d);
            await Assert.That(((SolidColorBrush)input.IconBackground!).Color).IsEqualTo(colors.PrimaryContainer.GetColor(scheme));

            var mark = (PackIcon)filter.Template.FindName("Check", filter);
            filter.IsChecked = true;
            await Assert.That(mark.Visibility).IsEqualTo(Visibility.Visible);
            await Assert.That(((SolidColorBrush)filter.Background).Color).IsEqualTo(colors.SecondaryContainer.GetColor(scheme));
            await Assert.That(((SolidColorBrush)filter.Foreground).Color).IsEqualTo(colors.OnSecondaryContainer.GetColor(scheme));
            filter.IsEnabled = false;
            await Assert.That(((Border)filter.Template.FindName("Container", filter)).Opacity).IsEqualTo(0.12);
            filter.IsEnabled = true;
            filter.IsChecked = false;
            await Assert.That(mark.Visibility).IsEqualTo(Visibility.Collapsed);
            await Assert.That(filter.BorderThickness).IsEqualTo(new Thickness(1));
        }

        int deletes = 0;
        int clicks = 0;
        input.DeleteClick += (_, _) => deletes++;
        input.Click += (_, _) => clicks++;
        var remove = (Button)input.Template.FindName(Chip.DeleteButtonPartName, input);
        await Assert.That(remove.Visibility).IsEqualTo(Visibility.Visible);
        remove.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent, remove));
        await Assert.That(deletes).IsEqualTo(1);
        await Assert.That(clicks).IsEqualTo(0);
    }

    [Test]
    public async Task MaterialDesign2RetainsLegacyChipDefaults()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml");
        var chip = new Chip { Style = (Style)styles[typeof(Chip)] };
        await Assert.That(chip.FontSize).IsEqualTo(13d);
        await Assert.That(styles.Contains("MaterialDesignInputChip")).IsFalse();
    }
}
