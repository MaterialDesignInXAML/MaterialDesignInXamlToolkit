using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Threading;
using MaterialColorUtilities;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class SnackbarThemeTests
{
    [Test]
    public async Task ReducedMotionShowsAndDismissesImmediately()
    {
        var panel = new StackPanel();
        panel.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml"));
        var snackbar = new Snackbar { Message = new SnackbarMessage { Content = "Saved" } };
        panel.Children.Add(snackbar);
        TransitionAssist.SetDisableTransitions(panel, true);
        panel.Measure(new Size(440, 200));
        panel.Arrange(new Rect(panel.DesiredSize));
        var root = (Grid)snackbar.Template.FindName("Root", snackbar);
        snackbar.IsActive = true;
        await Assert.That(root.Visibility).IsEqualTo(Visibility.Visible);
        await Assert.That(root.Opacity).IsEqualTo(1d);
        await Assert.That(root.HasAnimatedProperties).IsFalse();
        snackbar.IsActive = false;
        await Assert.That(root.Visibility).IsEqualTo(Visibility.Collapsed);
        await Assert.That(root.HasAnimatedProperties).IsFalse();
    }

    [Test]
    public async Task SnackbarUsesInverseColorsAndSupportsDismissal()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var message = new SnackbarMessage { Content = "Archived", ActionContent = "Undo" };
        var snackbar = new Snackbar { Message = message, HasCloseButton = true, IsActive = true, Width = 340 };
        var panel = new StackPanel();
        panel.Resources.MergedDictionaries.Add(styles);
        panel.Children.Add(snackbar);
        var colors = new MaterialDynamicColors();
        var seed = Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo));

        void Layout()
        {
            panel.Measure(new Size(440, 200));
            panel.Arrange(new Rect(panel.DesiredSize));
            panel.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
        }

        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            panel.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
            var scheme = new SchemeTonalSpot(seed, mode == BaseTheme.Dark, 0);
            Layout();
            Layout();
            await Assert.That(snackbar.CornerRadius).IsEqualTo(new CornerRadius(4));
            await Assert.That(snackbar.ActualHeight).IsEqualTo(48d);
            await Assert.That(((SolidColorBrush)snackbar.Background).Color).IsEqualTo(colors.InverseSurface.GetColor(scheme));
            await Assert.That(((SolidColorBrush)message.Foreground).Color).IsEqualTo(colors.InverseOnSurface.GetColor(scheme));
            var action = (Button)message.Template.FindName(SnackbarMessage.ActionButtonPartName, message);
            await Assert.That(((SolidColorBrush)action.Foreground).Color).IsEqualTo(colors.InversePrimary.GetColor(scheme));
            await Assert.That(DockPanel.GetDock(action)).IsEqualTo(Dock.Right);
        }

        snackbar.ActionButtonPlacement = SnackbarActionButtonPlacementMode.Inline;
        message.Content = "First line\nSecond line";
        Layout();
        await Assert.That(snackbar.ActualHeight).IsEqualTo(68d);
        snackbar.ActionButtonPlacement = SnackbarActionButtonPlacementMode.SeparateLine;
        Layout();
        await Assert.That(snackbar.ActualHeight).IsGreaterThan(68d);

        bool actionInvoked = false;
        message.ActionClick += (_, _) => actionInvoked = true;
        var close = (Button)snackbar.Template.FindName(Snackbar.CloseButtonPartName, snackbar);
        await Assert.That(close.Visibility).IsEqualTo(Visibility.Visible);
        close.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        await Assert.That(actionInvoked).IsFalse();
        await Assert.That(snackbar.IsActive).IsFalse();
    }

    [Test]
    public async Task MaterialDesign2KeepsItsSnackbarTemplate()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesignTheme.Snackbar.xaml");
        var snackbar = new Snackbar { Style = (Style)styles[typeof(Snackbar)] };
        var message = new SnackbarMessage { Style = (Style)styles[typeof(SnackbarMessage)] };
        snackbar.ApplyTemplate();
        await Assert.That(snackbar.CornerRadius).IsEqualTo(new CornerRadius(3));
        await Assert.That(message.Margin).IsEqualTo(new Thickness(16));
        await Assert.That(snackbar.Template.FindName(Snackbar.CloseButtonPartName, snackbar)).IsNull();
    }
}
