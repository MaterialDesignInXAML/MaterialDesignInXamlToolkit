using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Threading;
using MaterialColorUtilities;
using MaterialDesignThemes.Wpf.Transitions;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class FoundationThemeTests
{
    private static Color ColorOf(Brush brush) => ((SolidColorBrush)brush).Color;

    [Test]
    public async Task SurfacesAndShadowsFollowThemeChanges()
    {
        var panel = new StackPanel();
        panel.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml"));
        var zone = new ColorZone();
        ColorZoneAssist.SetMode(zone, ColorZoneMode.PrimaryMid);
        var inverted = new ColorZone { Mode = ColorZoneMode.Inverted };
        var card = new Card { Style = (Style)panel.FindResource("MaterialDesignElevatedCard"), Content = "Surface" };
        panel.Children.Add(zone);
        panel.Children.Add(inverted);
        panel.Children.Add(card);

        var colors = new MaterialDynamicColors();
        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            panel.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
            ElevationAssist.SetElevation(card, Elevation.Dp6);
            panel.Measure(new Size(640, 900));
            panel.Arrange(new Rect(panel.DesiredSize));
            panel.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
            panel.UpdateLayout();
            var scheme = new SchemeTonalSpot(Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo)), mode == BaseTheme.Dark, 0);
            await Assert.That(ColorOf(zone.Background)).IsEqualTo(colors.Primary.GetColor(scheme));
            await Assert.That(ColorOf(zone.Foreground)).IsEqualTo(colors.OnPrimary.GetColor(scheme));
            await Assert.That(ColorOf(inverted.Background)).IsEqualTo(colors.InverseSurface.GetColor(scheme));
            await Assert.That(ColorOf(inverted.Foreground)).IsEqualTo(colors.InverseOnSurface.GetColor(scheme));
            await Assert.That(ColorOf(card.Background)).IsEqualTo(colors.SurfaceContainerHigh.GetColor(scheme));
            var shadow = (Border)card.Template.FindName("Shadow", card);
            await Assert.That(((DropShadowEffect)shadow.Effect).Color).IsEqualTo(colors.Shadow.GetColor(scheme));
            ElevationAssist.SetElevation(card, Elevation.Dp0);
            await Assert.That(shadow.Effect).IsNull();
            await Assert.That(ColorOf(card.Background)).IsEqualTo(colors.Surface.GetColor(scheme));
        }
    }

    [Test]
    public async Task StandaloneButtonStylesSetIconSizeAndRespectLocalOverrides()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Button.xaml");
        foreach (var (name, size) in new[]
        {
            ("MaterialDesignFilledButton", 18d),
            ("MaterialDesignIconButton", 24d),
            ("MaterialDesignFloatingActionLargeButton", 36d)
        })
        {
            var icon = new PackIcon { Kind = PackIconKind.Plus };
            var button = new Button { Content = icon, Style = (Style)styles[name] };
            button.Measure(new Size(200, 200));
            button.Arrange(new Rect(button.DesiredSize));
            await Assert.That(icon.Width).IsEqualTo(size);
            await Assert.That(icon.Height).IsEqualTo(size);
            icon.Width = 32;
            await Assert.That(icon.Width).IsEqualTo(32d);
        }
    }

    [Test]
    public async Task BatchedPalettePublishesUpdatedButtonColorsBeforeNotification()
    {
        var panel = new StackPanel();
        var palette = new ResourceDictionary();
        panel.Resources.MergedDictionaries.Add(palette);
        panel.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml"));
        await Assert.That((bool)panel.FindResource("MaterialDesign3.BatchThemeUpdates")).IsTrue();
        palette.SetTheme(Theme.Create(BaseTheme.Light, Colors.Indigo, Colors.Lime));
        var icon = new PackIcon { Kind = PackIconKind.PencilOutline };
        var button = new Button { Style = (Style)panel.FindResource("MaterialDesignFloatingActionSecondaryButton"), Content = icon };
        panel.Children.Add(button);
        panel.Measure(new Size(200, 200));
        panel.Arrange(new Rect(panel.DesiredSize));
        await Assert.That(button.ActualWidth).IsEqualTo(56d);
        await Assert.That(button.ActualHeight).IsEqualTo(56d);
        await Assert.That(icon.Width).IsEqualTo(24d);
        await Assert.That(icon.Height).IsEqualTo(24d);

        var observed = new List<Color>();
        palette.GetThemeManager()!.ThemeChanged += (_, _) => observed.Add(ColorOf(button.Background));
        foreach (var mode in new[] { BaseTheme.Dark, BaseTheme.Light })
        {
            palette.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime), batch: true);
            var scheme = new SchemeTonalSpot(Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo)), mode == BaseTheme.Dark, 0);
            var roles = new MaterialDynamicColors();
            await Assert.That(observed.Last()).IsEqualTo(roles.SecondaryContainer.GetColor(scheme));
            await Assert.That(ColorOf(button.Foreground)).IsEqualTo(roles.OnSecondaryContainer.GetColor(scheme));
        }
        await Assert.That(observed.Count).IsEqualTo(2);
    }

    [Test]
    public async Task MotionDefaultsAreScopedToMaterialDesign3()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var slide = new TransitionerSlide { Style = (Style)styles[typeof(TransitionerSlide)] };
        await Assert.That(slide.ForwardWipe).IsEqualTo((ITransitionWipe)styles["MaterialDesign3.FadeThrough"]);
        await Assert.That(slide.BackwardWipe).IsEqualTo(slide.ForwardWipe);
        var content = new TransitioningContent { Style = (Style)styles[typeof(TransitioningContent)] };
        TransitionAssist.SetDisableTransitions(content, true);
        await Assert.That(content.OpeningEffect!.Build(content)).IsNull();

        var legacy = MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml");
        await Assert.That(legacy.Contains("MaterialDesign3.FadeThrough")).IsFalse();
        await Assert.That(legacy.Contains("MaterialDesign3.Entrance")).IsFalse();
        await Assert.That(legacy.Contains("MaterialDesign3.Card")).IsFalse();
        await Assert.That(legacy.Contains("MaterialDesign3.BatchThemeUpdates")).IsFalse();
    }
}
