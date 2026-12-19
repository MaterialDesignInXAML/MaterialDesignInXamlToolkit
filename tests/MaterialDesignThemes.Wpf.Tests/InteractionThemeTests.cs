using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using MaterialColorUtilities;
using MaterialDesignThemes.Wpf.Transitions;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class InteractionThemeTests
{
    [Test]
    public async Task MaterialDesign3TextRolesUseTheirFullLineBox()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        foreach (var role in new[] { "Body", "Label", "Title", "Headline", "Display" })
        foreach (var size in new[] { "Small", "Medium", "Large" })
        {
            var label = new TextBlock
            {
                Style = (Style)styles[$"MaterialDesign{role}{size}TextBlock"],
                Text = "First\nSecond"
            };
            label.Measure(new Size(600, 300));
            var lineHeight = (double)styles[$"MaterialDesign3.Type.{role}{size}.LineHeight"];
            await Assert.That(label.LineStackingStrategy).IsEqualTo(LineStackingStrategy.BlockLineHeight);
            await Assert.That(label.DesiredSize.Height).IsEqualTo(2 * lineHeight);
        }

        var supporting = new TextBlock { Style = (Style)styles["MaterialDesignListSupportingText"] };
        await Assert.That(supporting.LineStackingStrategy).IsEqualTo(LineStackingStrategy.BlockLineHeight);
    }

    [Test]
    public async Task StandaloneRippleCentersItsContentByDefault()
    {
        var label = new TextBlock { Text = "Press and hold" };
        var ripple = new Ripple { Content = label, Padding = new Thickness(20, 12, 20, 12) };
        ripple.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml"));
        ripple.Measure(new Size(240, 64));
        ripple.Arrange(new Rect(0, 0, 240, 64));
        var center = label.TranslatePoint(new Point(0, label.ActualHeight / 2), ripple);
        await Assert.That(Math.Abs(center.Y - ripple.ActualHeight / 2)).IsLessThan(0.5);
    }

    [Test]
    public async Task RippleUsesSchemeAndHonorsExplicitFeedback()
    {
        var panel = new StackPanel();
        panel.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml"));
        var ripple = new Ripple { Content = "Press" };
        panel.Children.Add(ripple);
        var colors = new MaterialDynamicColors();
        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            panel.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
            panel.Measure(new Size(400, 240));
            panel.Arrange(new Rect(panel.DesiredSize));
            panel.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
            var ellipse = (Ellipse)ripple.Template.FindName("ClickEllipse", ripple);
            var scheme = new SchemeTonalSpot(Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo)), mode == BaseTheme.Dark, 0);
            await Assert.That(((SolidColorBrush)ellipse.Fill).Color).IsEqualTo(colors.Primary.GetColor(scheme));
            var root = (FrameworkElement)System.Windows.Media.VisualTreeHelper.GetChild(ripple, 0);
            var states = (VisualStateGroup)VisualStateManager.GetVisualStateGroups(root)[0]!;
            foreach (var state in new[] { Ripple.TemplateStateMousePressed, Ripple.TemplateStateMouseOut, Ripple.TemplateStateNormal })
            {
                await Assert.That(VisualStateManager.GoToState(ripple, state, false)).IsTrue();
                await Assert.That(states.CurrentState.Name).IsEqualTo(state);
                await Assert.That(MaterialDesign3StateManager.GetIsRippling(ripple))
                    .IsEqualTo(state == Ripple.TemplateStateMousePressed);
            }
            RippleAssist.SetFeedback(panel, Brushes.Teal);
            panel.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
            await Assert.That(((SolidColorBrush)ellipse.Fill).Color).IsEqualTo(Colors.Teal);
            panel.ClearValue(RippleAssist.FeedbackProperty);
        }
    }

    [Test]
    [Arguments(BaseTheme.Light)]
    [Arguments(BaseTheme.Dark)]
    public async Task ReducedMotionKeepsPressedFeedbackWithoutGrowingTheRipple(BaseTheme mode)
    {
        var ripple = new Ripple { Content = "Press" };
        ripple.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
        ripple.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml"));
        TransitionAssist.SetDisableTransitions(ripple, true);
        ripple.Measure(new Size(120, 48));
        ripple.Arrange(new Rect(0, 0, 120, 48));
        var ellipse = (Ellipse)ripple.Template.FindName("ClickEllipse", ripple);
        ripple.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
        await Assert.That(VisualStateManager.GoToState(ripple, Ripple.TemplateStateMousePressed, true)).IsTrue();
        ripple.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
        await Assert.That(ellipse.Opacity).IsEqualTo(0.10);
        await Assert.That(((ScaleTransform)ellipse.RenderTransform).ScaleX).IsEqualTo(1d);
        VisualStateManager.GoToState(ripple, Ripple.TemplateStateNormal, true);
        ripple.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
        await Assert.That(ellipse.Opacity).IsEqualTo(0d);
    }

    [Test]
    public async Task DisabledElevatedControlsLoseAndRegainTheirShadow()
    {
        var panel = new StackPanel();
        panel.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml"));
        var button = new Button { Style = (Style)panel.FindResource("MaterialDesignElevatedButton"), Content = "Save" };
        var chip = new Chip { Style = (Style)panel.FindResource("MaterialDesignElevatedAssistChip"), Content = "Assist" };
        panel.Children.Add(button);
        panel.Children.Add(chip);
        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            panel.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
            panel.Measure(new Size(400, 240));
            panel.Arrange(new Rect(panel.DesiredSize));
            foreach (var control in new Control[] { button, chip })
            {
                var layer = (Border)control.Template.FindName(control is Chip ? "Container" : "border", control);
                await Assert.That(layer.Effect).IsNotNull();
                control.IsEnabled = false;
                await Assert.That(layer.Effect).IsNull();
                control.IsEnabled = true;
                await Assert.That(layer.Effect).IsNotNull();
            }
        }
    }

    [Test]
    public async Task NumericActionsRespectTheInheritedTouchTarget()
    {
        var panel = new StackPanel();
        panel.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml"));
        var action = new System.Windows.Controls.Primitives.RepeatButton
        {
            Style = (Style)panel.FindResource("MaterialDesignNumericUpDownButtonsStyle")
        };
        panel.Children.Add(action);
        foreach (var touch in new[] { false, true, false })
        {
            ButtonAssist.SetUseTouchTarget(panel, touch);
            await Assert.That(ButtonAssist.GetUseTouchTarget(action)).IsEqualTo(touch);
            await Assert.That(action.MinWidth).IsEqualTo(touch ? 48d : 32d);
            action.Measure(new Size(200, 100));
            action.Arrange(new Rect(action.DesiredSize));
            await Assert.That(action.ActualWidth).IsEqualTo(touch ? 48d : 32d);
            await Assert.That(action.ActualHeight).IsEqualTo(action.ActualWidth);
        }

        var custom = new System.Windows.Controls.Primitives.RepeatButton
        {
            Style = action.Style,
            Content = new TextBlock { Text = "Decrease", Padding = new Thickness(4) }
        };
        panel.Children.Add(custom);
        custom.Measure(new Size(200, 100));
        await Assert.That(custom.DesiredSize.Width).IsGreaterThan(32d);
    }

    [Test]
    public async Task SupportingTextSizeIsScopedToMaterialDesign3()
    {
        var modern = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var legacy = MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml");
        foreach (var control in new Control[] { new CheckBox(), new RadioButton(), new TextBox() })
        {
            control.Style = (Style)modern[control.GetType()];
            await Assert.That(ValidationAssist.GetFontSize(control)).IsEqualTo(12d);
            control.Style = (Style)legacy[control.GetType()];
            await Assert.That(ValidationAssist.GetFontSize(control)).IsEqualTo(10d);
        }
        await Assert.That(legacy.Contains("MaterialDesignRipple")).IsFalse();
    }
}
