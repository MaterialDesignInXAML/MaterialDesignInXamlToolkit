using System.Windows.Controls.Primitives;
using System.Windows.Media;
using MaterialColorUtilities;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class LegacyButtonTests
{
    [Test]
    public async Task LegacyVariantsUseMaterialDesign3ButtonGeometry()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        foreach (var family in new[] { "Raised", "Flat", "Outlined", "Paper" })
        foreach (var variant in new[] { "Light", "Dark", "Secondary", "SecondaryLight", "SecondaryDark" })
        {
            var key = $"MaterialDesign{family}{variant}";
            var button = new Button { Style = (Style)styles[key + "Button"] };
            var split = new SplitButton { Style = (Style)styles[key + "SplitButton"] };
            var segment = new Button { Style = split.ButtonStyle };
            await Assert.That(button.Height).IsEqualTo(40d);
            await Assert.That(ButtonAssist.GetCornerRadius(button)).IsEqualTo(new CornerRadius(20));
            await Assert.That(split.Height).IsEqualTo(40d);
            await Assert.That(segment.Height).IsEqualTo(40d);
        }
    }

    [Test]
    public async Task LegacyAndToolbarActionsFollowThemeChanges()
    {
        var panel = new StackPanel();
        panel.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml"));
        var secondary = new Button { Style = (Style)panel.FindResource("MaterialDesignRaisedSecondaryButton") };
        var flat = new Button { Style = (Style)panel.FindResource("MaterialDesignFlatSecondaryLightBgButton") };
        var bar = new ToolBar();
        var action = new Button();
        var toggle = new ToggleButton { IsChecked = true };
        var group = new ListBox { Items = { "A", "B" }, SelectedIndex = 0 };
        var radio = new RadioButton { Style = (Style)panel.FindResource("MaterialDesignToolRadioButton"), IsChecked = true };
        bar.Items.Add(action);
        bar.Items.Add(toggle);
        bar.Items.Add(radio);
        bar.Items.Add(group);
        panel.Children.Add(secondary);
        panel.Children.Add(flat);
        panel.Children.Add(bar);
        var colors = new MaterialDynamicColors();
        var seed = Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo));
        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            panel.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
            panel.Measure(new Size(600, 300));
            panel.Arrange(new Rect(panel.DesiredSize));
            var scheme = new SchemeTonalSpot(seed, mode == BaseTheme.Dark, 0);
            await Assert.That(((SolidColorBrush)secondary.Background).Color).IsEqualTo(colors.Secondary.GetColor(scheme));
            await Assert.That(((SolidColorBrush)secondary.Foreground).Color).IsEqualTo(colors.OnSecondary.GetColor(scheme));
            await Assert.That(((SolidColorBrush)flat.Background).Color).IsEqualTo(colors.SecondaryFixed.GetColor(scheme));
            await Assert.That(((SolidColorBrush)flat.Foreground).Color).IsEqualTo(colors.OnSecondaryFixed.GetColor(scheme));
            await Assert.That(((SolidColorBrush)bar.Background).Color).IsEqualTo(colors.SurfaceContainer.GetColor(scheme));
            await Assert.That(action.ActualHeight).IsEqualTo(48d);
            await Assert.That(group.ActualHeight).IsEqualTo(48d);
            await Assert.That(group.ActualWidth).IsEqualTo(96d);
            await Assert.That(ListBoxAssist.GetIsToggle(group)).IsTrue();
            await Assert.That(((SolidColorBrush)action.Foreground).Color).IsEqualTo(colors.OnSurfaceVariant.GetColor(scheme));
            foreach (var selected in new ToggleButton[] { toggle, radio })
            {
                await Assert.That(((SolidColorBrush)selected.Background).Color).IsEqualTo(colors.SecondaryContainer.GetColor(scheme));
                await Assert.That(((SolidColorBrush)selected.Foreground).Color).IsEqualTo(colors.OnSecondaryContainer.GetColor(scheme));
            }
        }
    }

    [Test]
    public async Task MaterialDesign2KeepsLegacyButtonsAndToolbar()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml");
        var button = new Button { Style = (Style)styles["MaterialDesignRaisedSecondaryButton"] };
        button.Resources.SetTheme(Theme.Create(BaseTheme.Light, Colors.Indigo, Colors.Lime));
        var toggle = new ToggleButton { Style = (Style)styles[ToolBar.ToggleButtonStyleKey] };
        await Assert.That(button.Height).IsEqualTo(32d);
        await Assert.That(((SolidColorBrush)button.Background).Color).IsEqualTo(Colors.Lime);
        await Assert.That(toggle.MinWidth).IsEqualTo(54d);
    }
}
