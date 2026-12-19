using System.Windows.Controls.Primitives;
using System.Windows.Media;
using MaterialColorUtilities;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class ToggleButtonTests
{
    [Test]
    public async Task ToggleButtonsFollowSelectionAndThemeChanges()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.ToggleButton.xaml");
        var theme = Theme.Create(BaseTheme.Light, Colors.Indigo, Colors.Lime);
        var colors = new MaterialDynamicColors();
        var seed = Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo));
        var panel = new StackPanel();

        ToggleButton Add(string variant)
        {
            var toggle = new ToggleButton
            {
                Content = "Off",
                Style = (Style)styles[$"MaterialDesign{variant}ToggleButton"]
            };
            ToggleButtonAssist.SetOnContent(toggle, "On");
            panel.Children.Add(toggle);
            toggle.ApplyTemplate();
            return toggle;
        }

        var filled = Add("Filled");
        var tonal = Add("FilledTonal");
        var elevated = Add("Elevated");
        var outlined = Add("Outlined");
        var icon = Add("FilledIcon");
        var standard = Add("Icon");
        var switchButton = Add("Switch");

        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            theme.SetBaseTheme(mode);
            panel.Resources.SetTheme(theme);
            var scheme = new SchemeTonalSpot(seed, mode == BaseTheme.Dark, 0);
            Color Role(DynamicColor role) => role.GetColor(scheme);

            await Check(filled, Role(colors.SurfaceContainer), Role(colors.OnSurfaceVariant), Role(colors.Primary), Role(colors.OnPrimary));
            await Check(tonal, Role(colors.SecondaryContainer), Role(colors.OnSecondaryContainer), Role(colors.Secondary), Role(colors.OnSecondary));
            await Check(elevated, Role(colors.SurfaceContainerLow), Role(colors.Primary), Role(colors.Primary), Role(colors.OnPrimary));
            await Check(outlined, Colors.Transparent, Role(colors.OnSurfaceVariant), Role(colors.InverseSurface), Role(colors.InverseOnSurface));
            await Check(icon, Role(colors.SurfaceContainer), Role(colors.OnSurfaceVariant), Role(colors.Primary), Role(colors.OnPrimary));
            await Assert.That(((SolidColorBrush)outlined.BorderBrush).Color).IsEqualTo(Role(colors.OutlineVariant));
            await Assert.That(standard.Width).IsEqualTo(48d);
            await Assert.That(ToggleButtonAssist.GetSwitchTrackOnBackground(switchButton).Color).IsEqualTo(Role(colors.Primary));
            await Assert.That(ToggleButtonAssist.GetSwitchTrackOffBackground(switchButton).Color).IsEqualTo(Role(colors.SurfaceContainerHighest));

            async Task Check(ToggleButton toggle, Color off, Color onOff, Color selected, Color onSelected)
            {
                var ripple = (Ripple)toggle.Template.FindName("ripple", toggle);
                var state = (Border)toggle.Template.FindName("stateLayer", toggle);
                foreach (bool isChecked in new[] { false, true })
                {
                    toggle.IsChecked = isChecked;
                    Color foreground = isChecked ? onSelected : onOff;
                    await Assert.That(((SolidColorBrush)toggle.Background).Color).IsEqualTo(isChecked ? selected : off);
                    await Assert.That(((SolidColorBrush)toggle.Foreground).Color).IsEqualTo(foreground);
                    await Assert.That(((SolidColorBrush)state.Background).Color).IsEqualTo(foreground);
                    await Assert.That(ButtonAssist.GetCornerRadius(toggle)).IsEqualTo(new CornerRadius(isChecked ? 12 : 20));
                    await Assert.That(ripple.Content).IsEqualTo(isChecked ? "On" : "Off");
                    toggle.IsEnabled = false;
                    await Assert.That(((SolidColorBrush)toggle.Foreground).Color).IsEqualTo(Role(colors.OnSurface));
                    toggle.IsEnabled = true;
                }
            }
        }
    }

    [Test]
    public async Task MaterialDesign2KeepsItsActionToggleAndSwatch()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesignTheme.ToggleButton.xaml");
        var toggle = new ToggleButton { Style = (Style)styles["MaterialDesignActionToggleButton"] };
        toggle.Resources.SetTheme(Theme.Create(BaseTheme.Dark, Colors.Indigo, Colors.Lime));
        await Assert.That(((SolidColorBrush)toggle.Background).Color).IsEqualTo(Colors.Indigo);
    }
}
