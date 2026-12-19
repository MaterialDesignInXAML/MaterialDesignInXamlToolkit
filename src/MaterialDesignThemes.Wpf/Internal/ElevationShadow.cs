using System.Windows.Media;
using System.Windows.Media.Effects;

namespace MaterialDesignThemes.Wpf.Internal;

// Only MD3 shadow layers opt in. The public ElevationAssist values remain valid.
internal static class ElevationShadow
{
    public static readonly DependencyProperty ElevationProperty = DependencyProperty.RegisterAttached(
        "Elevation", typeof(Elevation), typeof(ElevationShadow), new PropertyMetadata(Elevation.Dp0, OnElevationChanged));

    public static Elevation GetElevation(FrameworkElement element) => (Elevation)element.GetValue(ElevationProperty);
    public static void SetElevation(FrameworkElement element, Elevation value) => element.SetValue(ElevationProperty, value);

    private static void OnElevationChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var layer = (FrameworkElement)d;
        int level = (Elevation)e.NewValue switch
        {
            Elevation.Dp0 => 0,
            Elevation.Dp1 or Elevation.Dp2 => 1,
            Elevation.Dp3 or Elevation.Dp4 => 2,
            Elevation.Dp5 or Elevation.Dp6 or Elevation.Dp7 => 3,
            Elevation.Dp8 => 4,
            _ => 5
        };
        if (level == 0)
            layer.ClearValue(UIElement.EffectProperty);
        else
            layer.SetResourceReference(UIElement.EffectProperty, $"MaterialDesign3.Shadow.Level{level}");
    }

    internal static void SetResources(ResourceDictionary resources, Color shadow)
    {
        // WPF supports one drop shadow per layer. Approximate the key and ambient shadows together.
        SetLevel(1, 3, 1, 0.24);
        SetLevel(2, 6, 2, 0.26);
        SetLevel(3, 10, 3, 0.26);
        SetLevel(4, 14, 4, 0.28);
        SetLevel(5, 20, 6, 0.30);

        void SetLevel(int level, double blur, double depth, double opacity)
        {
            var effect = new DropShadowEffect
            {
                Color = shadow, BlurRadius = blur, ShadowDepth = depth, Direction = 270,
                Opacity = opacity, RenderingBias = RenderingBias.Performance
            };
            effect.Freeze();
            resources[$"MaterialDesign3.Shadow.Level{level}"] = effect;
        }
    }
}
