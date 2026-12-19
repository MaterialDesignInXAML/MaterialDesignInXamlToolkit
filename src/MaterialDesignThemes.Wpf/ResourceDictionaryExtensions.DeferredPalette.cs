using System.Windows.Media;

namespace MaterialDesignThemes.Wpf;

public static partial class ResourceDictionaryExtensions
{
    private sealed class DeferredPalette : ResourceDictionary
    {
        private ResourceDictionary? _palette;
        public Color Seed { get; set; }
        public BaseTheme Mode { get; set; }
        public bool IsRealized => _palette != null;

        public DeferredPalette()
        {
            // WPF only calls OnGettingValue for registered keys.
            foreach (string key in KeysToDefer)
                Add(key, DependencyProperty.UnsetValue);
        }

        protected override void OnGettingValue(object key, ref object value, out bool canCache)
        {
            if (_palette is null)
            {
                var palette = new ResourceDictionary();
                SetScheme(palette, new MaterialDesign3Options().Resolve(Seed), Mode);
                _palette = palette;
            }
            value = _palette[key];
            canCache = false;
        }

        private static readonly string[] KeysToDefer =
        {
            "MaterialDesign3.Color.Seed",
            "MaterialDesign3.Options",
            "MaterialDesign3.Color.Primary",
            "MaterialDesign3.Color.Error",
            "MaterialDesign3.Color.OnSurface",
            "MaterialDesign3.Color.SurfaceContainer",
            "MaterialDesign3.Color.Shadow",
            "MaterialDesign3.Brush.LightSurface",
            "MaterialDesign3.Brush.OnLightSurface",
            "MaterialDesign3.Brush.DarkSurface",
            "MaterialDesign3.Brush.OnDarkSurface",
            "MaterialDesign3.Brush.Scrim",
            "MaterialDesign3.Brush.DrawerScrim",
            "MaterialDesign3.Brush.Primary",
            "MaterialDesign3.Brush.Primary.Light",
            "MaterialDesign3.Brush.Primary.LightText",
            "MaterialDesign3.Brush.Primary.Dark",
            "MaterialDesign3.Brush.OnPrimary",
            "MaterialDesign3.Brush.Secondary",
            "MaterialDesign3.Brush.Secondary.Light",
            "MaterialDesign3.Brush.Secondary.Dark",
            "MaterialDesign3.Brush.OnSecondary",
            "MaterialDesign3.Brush.Surface",
            "MaterialDesign3.Brush.InverseSurface",
            "MaterialDesign3.Brush.InversePrimary",
            "MaterialDesign3.Brush.InverseOnSurface",
            "MaterialDesign3.Brush.OnSurface",
            "MaterialDesign3.Brush.SurfaceContainer",
            "MaterialDesign3.Brush.SurfaceContainerHighest",
            "MaterialDesign3.Brush.PrimaryHover",
            "MaterialDesign3.Brush.OnSurfaceDisabled",
            "MaterialDesign3.Brush.TextField.DisabledFill",
            "MaterialDesign3.Brush.TextField.DisabledBorder",
            "MaterialDesign3.Brush.TextField.Hover",
            "MaterialDesign3.Brush.OnSurfaceVariant",
            "MaterialDesign3.Brush.Error",
            "MaterialDesign3.Brush.OnError",
            "MaterialDesign3.Brush.Outline",
            "MaterialDesign3.Color.OutlineVariant",
            "MaterialDesign3.Brush.OutlineVariant",
            "MaterialDesign3.Brush.PrimaryFixed",
            "MaterialDesign3.Brush.OnPrimaryFixed",
            "MaterialDesign3.Brush.PrimaryFixedDim",
            "MaterialDesign3.Brush.OnPrimaryFixedVariant",
            "MaterialDesign3.Brush.SecondaryFixed",
            "MaterialDesign3.Brush.OnSecondaryFixed",
            "MaterialDesign3.Brush.SecondaryFixedDim",
            "MaterialDesign3.Brush.OnSecondaryFixedVariant",
            "MaterialDesign.Brush.Primary.Container",
            "MaterialDesign.Brush.Primary.Container.Foreground",
            "MaterialDesign.Brush.Secondary.Container",
            "MaterialDesign.Brush.Secondary.Container.Foreground",
            "MaterialDesign.Brush.Tertiary.Container",
            "MaterialDesign.Brush.Tertiary.Container.Foreground",
            "MaterialDesign.Brush.Surface.ContainerLow",
            "MaterialDesign.Brush.Surface.ContainerHigh",
            "MaterialDesign3.Brush.ErrorContainer",
            "MaterialDesign3.Brush.OnErrorContainer",
            "MaterialDesign3.Editor.Brushes",
            "MaterialDesign3.ScrollViewer.Brushes",
            "MaterialDesign3.ScrollBar.Brushes",
            "MaterialDesign3.DataGrid.Brushes",
            "MaterialDesign3.Shadow.Level1",
            "MaterialDesign3.Shadow.Level2",
            "MaterialDesign3.Shadow.Level3",
            "MaterialDesign3.Shadow.Level4",
            "MaterialDesign3.Shadow.Level5",
            "MaterialDesign3.Brush.SuccessContainer",
            "MaterialDesign3.Brush.OnSuccessContainer",
            "MaterialDesign3.Brush.WarningContainer",
            "MaterialDesign3.Brush.OnWarningContainer",
        };
    }
}
