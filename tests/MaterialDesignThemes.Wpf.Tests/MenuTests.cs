using System.Windows.Controls.Primitives;
using System.Windows.Media;
using MaterialColorUtilities;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class MenuTests
{
    [Test]
    public async Task MenusAndDropdownsFollowThemeChanges()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var panel = new StackPanel();
        panel.Resources.MergedDictionaries.Add(styles);
        var combo = new ComboBox { Items = { "One", "Two" } };
        var popup = new PopupBox { TabIndex = 4 };
        var labeledPopup = new PopupBox { ToggleContent = "More actions" };
        System.Windows.Automation.AutomationProperties.SetName(popup, "More actions");
        var action = new Button { Style = (Style)styles["MaterialDesignPopupBoxButton"] };
        var item = new MenuItem { Header = "Open", IsCheckable = true };
        panel.Children.Add(combo);
        panel.Children.Add(popup);
        panel.Children.Add(labeledPopup);
        panel.Children.Add(action);
        panel.Children.Add(item);
        var menu = new ContextMenu { Style = (Style)styles[typeof(ContextMenu)] };
        var seed = Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo));
        var colors = new MaterialDynamicColors();

        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            var theme = Theme.Create(mode, Colors.Indigo, Colors.Lime);
            var scheme = new SchemeTonalSpot(seed, mode == BaseTheme.Dark, 0);
            panel.Resources.SetTheme(theme);
            menu.Resources.SetTheme(theme);
            panel.Measure(new Size(500, 500));
            panel.Arrange(new Rect(panel.DesiredSize));

            await Assert.That(((SolidColorBrush)menu.Background).Color).IsEqualTo(colors.SurfaceContainer.GetColor(scheme));
            await Assert.That(MenuAssist.GetMenuItemsPresenterMargin(menu)).IsEqualTo(new Thickness(0, 8, 0, 8));
            await Assert.That(((SolidColorBrush)item.Foreground).Color).IsEqualTo(colors.OnSurface.GetColor(scheme));
            await Assert.That(item.ActualHeight).IsEqualTo(48d);
            var check = (PackIcon)item.Template.FindName("Check", item);
            item.IsChecked = true;
            await Assert.That(check.Visibility).IsEqualTo(Visibility.Visible);
            await Assert.That(((SolidColorBrush)check.Foreground).Color).IsEqualTo(colors.Primary.GetColor(scheme));
            item.IsChecked = false;
            await Assert.That(check.Visibility).IsEqualTo(Visibility.Hidden);

            var drop = (ComboBoxPopup)combo.Template.FindName("PART_Popup", combo);
            await Assert.That(((ContentControl)drop.Child).Template).IsEqualTo((ControlTemplate)styles["MaterialDesign3.DropDownTemplate"]);
            var option = new ComboBoxItem { Style = combo.ItemContainerStyle, IsSelected = true };
            panel.Children.Add(option);
            await Assert.That(option.MinHeight).IsEqualTo(48d);
            await Assert.That(((SolidColorBrush)option.Background).Color).IsEqualTo(colors.SecondaryContainer.GetColor(scheme));
            await Assert.That(((SolidColorBrush)option.Foreground).Color).IsEqualTo(colors.OnSecondaryContainer.GetColor(scheme));
            panel.Children.Remove(option);

            var toggle = (ToggleButton)popup.Template.FindName(PopupBox.TogglePartName, popup);
            var stateLayer = (Border)toggle.Template.FindName("stateLayer", toggle);
            await Assert.That(toggle.RenderSize).IsEqualTo(new Size(48, 48));
            await Assert.That(stateLayer.RenderSize).IsEqualTo(new Size(40, 40));
            await Assert.That(stateLayer.CornerRadius).IsEqualTo(new CornerRadius(20));
            var labeledToggle = (ToggleButton)labeledPopup.Template.FindName(PopupBox.TogglePartName, labeledPopup);
            await Assert.That(labeledToggle.ActualWidth).IsGreaterThan(48d);
            await Assert.That(toggle.TabIndex).IsEqualTo(4);
            await Assert.That(System.Windows.Automation.AutomationProperties.GetName(toggle)).IsEqualTo("More actions");
            await Assert.That(popup.PopupElevation).IsEqualTo(Elevation.Dp3);
            await Assert.That(((SolidColorBrush)popup.Foreground).Color).IsEqualTo(colors.OnSurfaceVariant.GetColor(scheme));
            await Assert.That(action.Height).IsEqualTo(48d);
            await Assert.That(((SolidColorBrush)action.Foreground).Color).IsEqualTo(colors.OnSurface.GetColor(scheme));
        }
    }

    [Test]
    public async Task MaterialDesign2RetainsClassicDropdownAndPopup()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml");
        var combo = new ComboBox { Style = (Style)styles[typeof(ComboBox)] };
        combo.ApplyTemplate();
        var drop = (ComboBoxPopup)combo.Template.FindName("PART_Popup", combo);
        await Assert.That(((ContentControl)drop.Child).Template).IsEqualTo((ControlTemplate)styles["PopupContentClassicTemplate"]);
        var popup = new PopupBox { Style = (Style)MdixHelper.GetResourceDictionary("Generic.xaml")[typeof(PopupBox)] };
        await Assert.That(popup.PopupElevation).IsEqualTo(Elevation.Dp6);
        var menu = new ContextMenu { Style = (Style)styles[typeof(ContextMenu)] };
        await Assert.That(MenuAssist.GetMenuItemsPresenterMargin(menu)).IsEqualTo(new Thickness(0, 16, 0, 16));
    }
}
