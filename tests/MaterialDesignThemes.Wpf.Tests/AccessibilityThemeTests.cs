using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using MaterialDesignColors.ColorManipulation;
using MaterialDesignThemes.Wpf.Behaviors.Internal;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class AccessibilityThemeTests
{
    [Test]
    public async Task EnabledTextHasContrastAcrossSeedsAndSurfaces()
    {
        foreach (var seed in new[] { Colors.Indigo, Colors.Teal, Colors.Gold, Colors.Crimson, Colors.Black, Colors.White })
        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            var resources = new ResourceDictionary();
            resources.SetTheme(Theme.Create(mode, seed, Colors.Lime));
            Color Role(string name) => ((SolidColorBrush)resources["MaterialDesign3.Brush." + name]).Color;
            foreach (var (foreground, background) in new[]
            {
                ("OnSurface", "Surface"), ("OnSurfaceVariant", "SurfaceContainer"),
                ("OnPrimary", "Primary"), ("OnSecondary", "Secondary"), ("OnError", "Error"),
                ("InverseOnSurface", "InverseSurface"), ("InversePrimary", "InverseSurface"),
                ("Primary", "Surface"), ("OnSurfaceVariant", "Surface"),
                ("OnErrorContainer", "ErrorContainer"), ("Error", "Surface"),
                ("Primary.LightText", "SurfaceContainerHighest"), ("Secondary.Light", "SurfaceContainerHighest")
            })
            {
                float ratio = Role(foreground).ContrastRatio(Role(background));
                await Assert.That(ratio >= 4.5f).IsTrue().Because($"{foreground} on {background} has contrast {ratio} with {mode} seed {seed}");
            }
            await Assert.That(Role("Secondary").ContrastRatio(Role("Surface")) >= 3f).IsTrue();
            await Assert.That(Role("OnSurfaceDisabled").A).IsEqualTo((byte)97);
        }
    }

    [Test]
    [Arguments(BaseTheme.Light)]
    [Arguments(BaseTheme.Dark)]
    public async Task TouchTargetsPreserveTheVisualSurfaceAndDesktopDefaults(BaseTheme mode)
    {
        var panel = new StackPanel();
        panel.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml"));
        panel.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
        var button = new Button { Content = "Action" };
        var chip = new ToggleButton { Style = (Style)panel.FindResource("MaterialDesignFilterChip"), Content = "Filter" };
        var check = new CheckBox();
        panel.Children.Add(button);
        panel.Children.Add(chip);
        panel.Children.Add(check);
        foreach (bool touch in new[] { false, true, false })
        {
            ButtonAssist.SetUseTouchTarget(panel, touch);
            TransitionAssist.SetDisableTransitions(panel, touch);
            panel.Measure(new Size(400, 300));
            panel.Arrange(new Rect(panel.DesiredSize));
            panel.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
            panel.UpdateLayout();
            await Assert.That(button.ActualHeight).IsEqualTo(touch ? 48d : 40d);
            await Assert.That(chip.ActualHeight).IsEqualTo(touch ? 48d : 32d);
            await Assert.That(((Border)button.Template.FindName("border", button)).ActualHeight).IsEqualTo(40d);
            await Assert.That(((Border)chip.Template.FindName("Container", chip)).ActualHeight).IsEqualTo(32d);
            await Assert.That(KeyboardFocusAssist.GetTrack(button)).IsTrue();
            await Assert.That(((Border)button.Template.FindName("FocusRing", button)).Visibility).IsEqualTo(Visibility.Collapsed);
            if (touch)
                await Assert.That(((UIElement)check.Template.FindName("Ripple", check)).Visibility).IsEqualTo(Visibility.Collapsed);
        }
    }

    [Test]
    [Arguments(BaseTheme.Light)]
    [Arguments(BaseTheme.Dark)]
    public async Task NavigationToggleExposesItsStateWithoutMotion(BaseTheme mode)
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var button = new ToggleButton { Style = (Style)styles["MaterialDesignHamburgerToggleButton"] };
        AutomationProperties.SetName(button, "Open navigation");
        var root = new Border { Child = button, UseLayoutRounding = true };
        root.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
        TransitionAssist.SetDisableTransitions(root, true);
        using var source = new HwndSource(new HwndSourceParameters("Navigation test", 100, 100)
        {
            WindowStyle = 0
        }) { RootVisual = root };
        root.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
        root.UpdateLayout();
        var icon = (Canvas)button.Template.FindName("canvas", button);
        var ring = (FrameworkElement)button.Template.FindName("FocusRing", button);
        await Assert.That(button.RenderSize).IsEqualTo(new Size(48, 48));
        await Assert.That(icon.RenderSize).IsEqualTo(new Size(24, 24));
        await Assert.That(button.Focusable && button.IsTabStop && KeyboardFocusAssist.GetTrack(button)).IsTrue();
        await Assert.That(ring.Visibility).IsEqualTo(Visibility.Collapsed);
        var peer = new ToggleButtonAutomationPeer(button);
        await Assert.That(peer.GetName()).IsEqualTo("Open navigation");
        var provider = (IToggleProvider)peer.GetPattern(PatternInterface.Toggle)!;
        provider.Toggle();
        root.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
        await Assert.That(provider.ToggleState).IsEqualTo(ToggleState.On);
        RotateTransform Rotation() => (RotateTransform)((TransformGroup)icon.RenderTransform).Children[2];
        await Assert.That(Rotation().Angle).IsEqualTo(-180d);
        provider.Toggle();
        root.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
        await Assert.That(provider.ToggleState).IsEqualTo(ToggleState.Off);
        await Assert.That(Rotation().Angle).IsEqualTo(0d);
    }

    [Test]
    [Arguments(BaseTheme.Light)]
    [Arguments(BaseTheme.Dark)]
    public async Task KeyboardNavigationSkipsDisabledButtons(BaseTheme mode)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal };
        row.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml"));
        row.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
        var first = new Button { Content = "Previous" };
        var last = new Button { Content = "Next" };
        row.Children.Add(first);
        row.Children.Add(new Button { Content = "Unavailable", IsEnabled = false });
        row.Children.Add(last);
        using var source = new HwndSource(new HwndSourceParameters("Focus test", 420, 72) { WindowStyle = 0 })
        {
            RootVisual = row
        };
        row.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
        row.UpdateLayout();
        await Assert.That(first.PredictFocus(FocusNavigationDirection.Right)).IsSameReferenceAs(last);
        await Assert.That(last.PredictFocus(FocusNavigationDirection.Left)).IsSameReferenceAs(first);
    }

    [Test]
    public async Task ReducedMotionOverridesPopupAnimationWithoutChangingTheRequestedValue()
    {
        var panel = new StackPanel();
        panel.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml"));
        panel.Resources.SetTheme(Theme.Create(BaseTheme.Dark, Colors.Teal, Colors.Lime));
        var box = new PopupBox { PopupAnimation = PopupAnimation.Fade };
        panel.Children.Add(box);
        panel.Measure(new Size(400, 300));
        panel.Arrange(new Rect(panel.DesiredSize));
        var popup = (Popup)box.Template.FindName("PART_Popup", box);
        TransitionAssist.SetDisableTransitions(panel, true);
        await Assert.That(popup.PopupAnimation).IsEqualTo(PopupAnimation.None);
        await Assert.That(box.PopupAnimation).IsEqualTo(PopupAnimation.Fade);
        TransitionAssist.SetDisableTransitions(panel, false);
        await Assert.That(popup.PopupAnimation).IsEqualTo(SystemParameters.ClientAreaAnimation ? PopupAnimation.Fade : PopupAnimation.None);
    }

    [Test]
    public async Task LegacyButtonIgnoresMaterialDesign3TouchTargets()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml");
        var button = new Button { Style = (Style)styles[typeof(Button)] };
        ButtonAssist.SetUseTouchTarget(button, true);
        await Assert.That(KeyboardFocusAssist.GetTrack(button)).IsFalse();
        await Assert.That(button.MinHeight < 48).IsTrue();
    }
}
