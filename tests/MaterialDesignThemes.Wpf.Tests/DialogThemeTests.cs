using System.Windows.Media;
using System.Windows.Threading;
using MaterialColorUtilities;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
[NotInParallel(nameof(DialogHost))]
public class DialogThemeTests
{
    [Test]
    public async Task PopupAndEmbeddedDialogsUseTheCurrentScheme()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var seed = Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo));
        var colors = new MaterialDynamicColors();
        foreach (var key in new object[] { typeof(DialogHost), "MaterialDesignEmbeddedDialogHost" })
        {
            var host = new DialogHost { Style = (Style)styles[key] };
            host.Resources.SetTheme(Theme.Create(BaseTheme.Light, Colors.Indigo, Colors.Lime));
            host.ApplyTemplate();
            var card = (Card)host.Template.FindName(DialogHost.PopupContentPartName, host);
            await Assert.That(card.Padding).IsEqualTo(new Thickness(24));
            await Assert.That(card.UniformCornerRadius).IsEqualTo(28d);
            await Assert.That(ElevationAssist.GetElevation(card)).IsEqualTo(Elevation.Dp6);

            foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
            {
                host.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
                var scheme = new SchemeTonalSpot(seed, mode == BaseTheme.Dark, 0);
                host.Dispatcher.Invoke(() => { }, DispatcherPriority.DataBind);
                await Assert.That(((SolidColorBrush)host.OverlayBackground!).Color).IsEqualTo(colors.Scrim.GetColor(scheme));
                await Assert.That(((SolidColorBrush)card.Background).Color).IsEqualTo(colors.SurfaceContainerHigh.GetColor(scheme));
                await Assert.That(((SolidColorBrush)card.Foreground).Color).IsEqualTo(colors.OnSurfaceVariant.GetColor(scheme));

                host.DialogTheme = mode == BaseTheme.Light ? BaseTheme.Dark : BaseTheme.Light;
                var opposite = new SchemeTonalSpot(seed, mode == BaseTheme.Light, 0);
                await Assert.That(((SolidColorBrush)card.Background).Color).IsEqualTo(colors.SurfaceContainerHigh.GetColor(opposite));
                host.DialogTheme = BaseTheme.Inherit;
                await Assert.That(((SolidColorBrush)card.Background).Color).IsEqualTo(colors.SurfaceContainerHigh.GetColor(scheme));
            }

            var custom = Theme.Create(BaseTheme.Light, Colors.Indigo, Colors.Lime);
            custom.MaterialDesign3 = new MaterialDesign3Options
            {
                Variant = Variant.Expressive, SeedColor = Colors.Crimson, ContrastLevel = 0.5
            };
            host.DialogTheme = BaseTheme.Dark;
            host.Resources.SetTheme(custom);
            host.Dispatcher.Invoke(() => { }, DispatcherPriority.DataBind);
            var dark = new SchemeExpressive(Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Crimson)), true, 0.5);
            await Assert.That(((SolidColorBrush)card.Background).Color).IsEqualTo(colors.SurfaceContainerHigh.GetColor(dark));
            await Assert.That(((SolidColorBrush)card.Foreground).Color).IsEqualTo(colors.OnSurfaceVariant.GetColor(dark));
            host.DialogTheme = BaseTheme.Inherit;
            host.DialogBackground = Brushes.Teal;
            host.Dispatcher.Invoke(() => { }, DispatcherPriority.DataBind);
            await Assert.That(card.Background).IsEqualTo(Brushes.Teal);
        }
    }

    [Test]
    public async Task MaterialDesign2PreservesDialogGeometryAndBrushes()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml");
        foreach (var key in new object[] { typeof(DialogHost), "MaterialDesignEmbeddedDialogHost" })
        {
            var host = new DialogHost { Style = (Style)styles[key] };
            host.Resources["MaterialDesign.Brush.Background"] = Brushes.Bisque;
            host.Resources["MaterialDesign.Brush.Foreground"] = Brushes.Maroon;
            host.ApplyTemplate();
            var card = (Card)host.Template.FindName(DialogHost.PopupContentPartName, host);
            host.Dispatcher.Invoke(() => { }, DispatcherPriority.DataBind);
            await Assert.That(card.Background).IsEqualTo(Brushes.Bisque);
            await Assert.That(card.Foreground).IsEqualTo(Brushes.Maroon);
            await Assert.That(card.Padding).IsEqualTo(new Thickness(0));
            await Assert.That(card.UniformCornerRadius).IsEqualTo(4d);
            await Assert.That(ElevationAssist.GetElevation(card)).IsEqualTo(Elevation.Dp24);
        }
    }
}
