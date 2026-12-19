using System.Windows.Media;
using System.Windows.Media.Animation;
using MaterialColorUtilities;
using MaterialDesignColors;
using MaterialDesignColors.ColorManipulation;

namespace MaterialDesignThemes.Wpf;

public static partial class ResourceDictionaryExtensions
{
    private const string CurrentThemeKey = nameof(MaterialDesignThemes) + "." + nameof(CurrentThemeKey);
    private const string ThemeManagerKey = nameof(MaterialDesignThemes) + "." + nameof(ThemeManagerKey);

    public static void SetTheme(this ResourceDictionary resourceDictionary, Theme theme)
        => resourceDictionary.SetTheme(theme, batch: false);

    internal static void SetTheme(this ResourceDictionary resourceDictionary, Theme theme, bool batch)
    {
        if (resourceDictionary is null) throw new ArgumentNullException(nameof(resourceDictionary));
        if (theme is null) throw new ArgumentNullException(nameof(theme));

        // WPF otherwise walks the entire visual tree for each individual brush replacement.
        if (batch) resourceDictionary.BeginInit();
        try
        {
            ApplyPalette(resourceDictionary, theme);
        }
        finally
        {
            if (batch) resourceDictionary.EndInit();
        }

        if (resourceDictionary.GetThemeManager() is not ThemeManager themeManager)
        {
            resourceDictionary[ThemeManagerKey] = themeManager = new ThemeManager(resourceDictionary);
        }
        Theme oldTheme = resourceDictionary.GetTheme();
        resourceDictionary[CurrentThemeKey] = theme;

        themeManager.OnThemeChange(oldTheme, theme);
    }

    private static void ApplyPalette(ResourceDictionary resourceDictionary, Theme theme)
    {
        Color primaryLight = theme.PrimaryLight.Color;
        Color primaryMid = theme.PrimaryMid.Color;
        Color primaryDark = theme.PrimaryDark.Color;

        Color secondaryLight = theme.SecondaryLight.Color;
        Color secondaryMid = theme.SecondaryMid.Color;
        Color secondaryDark = theme.SecondaryDark.Color;

        if (theme.ColorAdjustment is { } colorAdjustment)
        {
            if (colorAdjustment.Colors.HasFlag(ColorSelection.Primary))
            {
                AdjustColors(theme.Background, colorAdjustment, ref primaryLight, ref primaryMid, ref primaryDark);
            }
            if (colorAdjustment.Colors.HasFlag(ColorSelection.Secondary))
            {
                AdjustColors(theme.Background, colorAdjustment, ref secondaryLight, ref secondaryMid, ref secondaryDark);
            }
        }

        SetSolidColorBrush(resourceDictionary, "MaterialDesign.Brush.Primary.Light", primaryLight);
        SetSolidColorBrush(resourceDictionary, "MaterialDesign.Brush.Primary.Light.Foreground", theme.PrimaryLight.ForegroundColor ?? primaryLight.ContrastingForegroundColor());
        SetSolidColorBrush(resourceDictionary, "MaterialDesign.Brush.Primary", primaryMid);
        SetSolidColorBrush(resourceDictionary, "MaterialDesign.Brush.Primary.Foreground", theme.PrimaryMid.ForegroundColor ?? primaryMid.ContrastingForegroundColor());
        SetSolidColorBrush(resourceDictionary, "MaterialDesign.Brush.Primary.Dark", primaryDark);
        SetSolidColorBrush(resourceDictionary, "MaterialDesign.Brush.Primary.Dark.Foreground", theme.PrimaryDark.ForegroundColor ?? primaryDark.ContrastingForegroundColor());

        SetSolidColorBrush(resourceDictionary, "MaterialDesign.Brush.Secondary.Light", secondaryLight);
        SetSolidColorBrush(resourceDictionary, "MaterialDesign.Brush.Secondary.Light.Foreground", theme.SecondaryLight.ForegroundColor ?? secondaryLight.ContrastingForegroundColor());
        SetSolidColorBrush(resourceDictionary, "MaterialDesign.Brush.Secondary", secondaryMid);
        SetSolidColorBrush(resourceDictionary, "MaterialDesign.Brush.Secondary.Foreground", theme.SecondaryMid.ForegroundColor ?? secondaryMid.ContrastingForegroundColor());
        SetSolidColorBrush(resourceDictionary, "MaterialDesign.Brush.Secondary.Dark", secondaryDark);
        SetSolidColorBrush(resourceDictionary, "MaterialDesign.Brush.Secondary.Dark.Foreground", theme.SecondaryDark.ForegroundColor ?? secondaryDark.ContrastingForegroundColor());

        ApplyScheme(resourceDictionary, theme);
        ApplyThemeColors(resourceDictionary, theme);
    }

    private static void ApplyScheme(ResourceDictionary resources, Theme theme)
    {
        // A theme can be constructed before its sibling defaults are loaded. Looking at
        // Application.Current here would also miss MD3 islands inside an MD2 application.
        var pending = resources.MergedDictionaries.OfType<DeferredPalette>().FirstOrDefault();
        if (theme.MaterialDesign3 is null && pending?.IsRealized != true &&
            !resources.Contains("MaterialDesign3.BatchThemeUpdates") &&
            (pending != null || !resources.Contains("MaterialDesign3.Options")))
        {
            bool attach = pending is null;
            pending ??= new DeferredPalette();
            pending.Seed = theme.PrimaryMid.Color;
            pending.Mode = theme.GetBaseTheme();
            if (attach) resources.MergedDictionaries.Insert(0, pending);
            return;
        }

        var options = (theme.MaterialDesign3 ?? new MaterialDesign3Options()).Resolve(theme.PrimaryMid.Color);
        if (pending != null)
        {
            // Promote the palette once so WPF sends normal resource change notifications.
            resources.MergedDictionaries.Remove(pending);
        }
        SetScheme(resources, options, theme.GetBaseTheme());
    }

    private static void SetScheme(ResourceDictionary resources, MaterialDesign3Options options, BaseTheme mode)
    {
        resources["MaterialDesign3.Color.Seed"] = options.SeedColor!.Value;
        resources["MaterialDesign3.Options"] = options;
        ApplyMaterialDesign3Colors(resources, options, mode);
    }

    private static partial void ApplyThemeColors(ResourceDictionary resourceDictionary, Theme theme);

    internal static void ApplyMaterialDesign3Colors(ResourceDictionary resources, MaterialDesign3Options options, BaseTheme mode)
    {
        // Seed both modes from the same color, before contrast adjustments to the legacy brushes.
        var scheme = options.CreateScheme(mode == BaseTheme.Dark);
        var colors = new MaterialDynamicColors();

        // The shared field template uses scoped brushes. Publish their colors under MD3-only keys.
        resources["MaterialDesign3.Color.Primary"] = colors.Primary.GetColor(scheme);
        resources["MaterialDesign3.Color.Error"] = colors.Error.GetColor(scheme);
        resources["MaterialDesign3.Color.OnSurface"] = colors.OnSurface.GetColor(scheme);
        resources["MaterialDesign3.Color.SurfaceContainer"] = colors.SurfaceContainer.GetColor(scheme);
        var shadow = colors.Shadow.GetColor(scheme);
        resources["MaterialDesign3.Color.Shadow"] = shadow;
        Internal.ElevationShadow.SetResources(resources, shadow);

        // Explicit Light and Dark zones retain their requested brightness when the surrounding theme switches.
        var opposite = options.CreateScheme(mode != BaseTheme.Dark);
        var light = mode == BaseTheme.Light ? scheme : opposite;
        var dark = mode == BaseTheme.Dark ? scheme : opposite;
        resources.SetSolidColorBrush("MaterialDesign3.Brush.LightSurface", colors.Surface.GetColor(light));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.OnLightSurface", colors.OnSurface.GetColor(light));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.DarkSurface", colors.Surface.GetColor(dark));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.OnDarkSurface", colors.OnSurface.GetColor(dark));
        var scrim = colors.Scrim.GetColor(scheme);
        resources.SetSolidColorBrush("MaterialDesign3.Brush.Scrim", scrim);
        // DrawerHost animates its overlay to 56%. Compose with that opacity for a 32% modal scrim.
        resources.SetSolidColorBrush("MaterialDesign3.Brush.DrawerScrim", Color.FromArgb((byte)(255 * .32 / .56 + .5), scrim.R, scrim.G, scrim.B));

        // Keep generated roles separate from the swatch brushes used by MD2.
        resources.SetSolidColorBrush("MaterialDesign3.Brush.Primary", colors.Primary.GetColor(scheme));
        // The legacy light and dark variants flank the standard Tonal Spot primary (40 / 80).
        resources.SetSolidColorBrush("MaterialDesign3.Brush.Primary.Light", ColorUtils.ColorFromArgb(scheme.PrimaryPalette.Tone(scheme.IsDark ? 90 : 50)));
        // Light text variants must also work on the darkest of the light surface containers.
        var highest = colors.SurfaceContainerHighest.GetColor(scheme);
        int lightTextTone = scheme.IsDark ? 90 : (int)MaterialColorUtilities.Contrast.Darker(Hct.FromInt(ColorUtils.ArgbFromColor(highest)).Tone, 4.5);
        resources.SetSolidColorBrush("MaterialDesign3.Brush.Primary.LightText", ColorUtils.ColorFromArgb(scheme.PrimaryPalette.Tone(lightTextTone)));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.Primary.Dark", ColorUtils.ColorFromArgb(scheme.PrimaryPalette.Tone(scheme.IsDark ? 70 : 30)));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.OnPrimary", colors.OnPrimary.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.Secondary", colors.Secondary.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.Secondary.Light", ColorUtils.ColorFromArgb(scheme.SecondaryPalette.Tone(lightTextTone)));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.Secondary.Dark", ColorUtils.ColorFromArgb(scheme.SecondaryPalette.Tone(scheme.IsDark ? 70 : 30)));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.OnSecondary", colors.OnSecondary.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.Surface", colors.Surface.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.InverseSurface", colors.InverseSurface.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.InversePrimary", colors.InversePrimary.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.InverseOnSurface", colors.InverseOnSurface.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.OnSurface", colors.OnSurface.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.SurfaceContainer", colors.SurfaceContainer.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.SurfaceContainerHighest", highest);
        // Composite the 8% on-surface state layer behind the field content.
        var onSurface = colors.OnSurface.GetColor(scheme);
        var primaryColor = colors.Primary.GetColor(scheme);
        resources.SetSolidColorBrush("MaterialDesign3.Brush.PrimaryHover", Color.FromArgb(20, primaryColor.R, primaryColor.G, primaryColor.B));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.OnSurfaceDisabled", Color.FromArgb(97, onSurface.R, onSurface.G, onSurface.B));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.TextField.DisabledFill", Color.FromArgb(10, onSurface.R, onSurface.G, onSurface.B));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.TextField.DisabledBorder", Color.FromArgb(31, onSurface.R, onSurface.G, onSurface.B));
        static byte Hover(byte background, byte foreground) => (byte)Math.Round(background * 0.92 + foreground * 0.08);
        resources.SetSolidColorBrush("MaterialDesign3.Brush.TextField.Hover", Color.FromRgb(
            Hover(highest.R, onSurface.R), Hover(highest.G, onSurface.G), Hover(highest.B, onSurface.B)));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.OnSurfaceVariant", colors.OnSurfaceVariant.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.Error", colors.Error.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.OnError", colors.OnError.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.Outline", colors.Outline.GetColor(scheme));
        var outlineVariant = colors.OutlineVariant.GetColor(scheme);
        resources["MaterialDesign3.Color.OutlineVariant"] = outlineVariant;
        resources.SetSolidColorBrush("MaterialDesign3.Brush.OutlineVariant", outlineVariant);
        resources.SetSolidColorBrush("MaterialDesign3.Brush.PrimaryFixed", colors.PrimaryFixed.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.OnPrimaryFixed", colors.OnPrimaryFixed.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.PrimaryFixedDim", colors.PrimaryFixedDim.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.OnPrimaryFixedVariant", colors.OnPrimaryFixedVariant.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.SecondaryFixed", colors.SecondaryFixed.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.OnSecondaryFixed", colors.OnSecondaryFixed.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.SecondaryFixedDim", colors.SecondaryFixedDim.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.OnSecondaryFixedVariant", colors.OnSecondaryFixedVariant.GetColor(scheme));

        resources.SetSolidColorBrush("MaterialDesign.Brush.Primary.Container", colors.PrimaryContainer.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign.Brush.Primary.Container.Foreground", colors.OnPrimaryContainer.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign.Brush.Secondary.Container", colors.SecondaryContainer.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign.Brush.Secondary.Container.Foreground", colors.OnSecondaryContainer.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign.Brush.Tertiary.Container", colors.TertiaryContainer.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign.Brush.Tertiary.Container.Foreground", colors.OnTertiaryContainer.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign.Brush.Surface.ContainerLow", colors.SurfaceContainerLow.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign.Brush.Surface.ContainerHigh", colors.SurfaceContainerHigh.GetColor(scheme));

        // Alerts use stable success and warning hues with the same contrast and tone rules as the app.
        void SetAlertColors(string severity, Color source)
        {
            var alertScheme = new SchemeTonalSpot(Hct.FromInt(ColorUtils.ArgbFromColor(source)), mode == BaseTheme.Dark, options.ContrastLevel);
            resources.SetSolidColorBrush($"MaterialDesign3.Brush.{severity}Container", colors.PrimaryContainer.GetColor(alertScheme));
            resources.SetSolidColorBrush($"MaterialDesign3.Brush.On{severity}Container", colors.OnPrimaryContainer.GetColor(alertScheme));
        }

        SetAlertColors("Success", Colors.SeaGreen);
        SetAlertColors("Warning", Colors.Orange);
        resources.SetSolidColorBrush("MaterialDesign3.Brush.ErrorContainer", colors.ErrorContainer.GetColor(scheme));
        resources.SetSolidColorBrush("MaterialDesign3.Brush.OnErrorContainer", colors.OnErrorContainer.GetColor(scheme));

        resources["MaterialDesign3.Editor.Brushes"] = new ResourceDictionary
        {
            ["MaterialDesign.Brush.Primary"] = resources["MaterialDesign3.Brush.Primary"],
            ["MaterialDesign.Brush.Error"] = resources["MaterialDesign3.Brush.Error"],
            ["MaterialDesign.Brush.TextBox.HoverBackground"] = new SolidColorBrush(onSurface) { Opacity = 0.08 },
            ["MaterialDesign.Brush.TextBox.HoverBorder"] = resources["MaterialDesign3.Brush.OnSurface"],
            ["MaterialDesign.Brush.TextBox.OutlineInactiveBorder"] = resources["MaterialDesign3.Brush.TextField.DisabledBorder"],
            ["MaterialDesignBody"] = resources["MaterialDesign3.Brush.OnSurface"]
        };
        resources["MaterialDesign3.ScrollViewer.Brushes"] = new ResourceDictionary
        {
            ["MaterialDesign.Brush.ScrollBar.Foreground"] = resources["MaterialDesign3.Brush.SurfaceContainer"],
            ["MaterialDesign.Brush.Separator.Background"] = resources["MaterialDesign3.Brush.OutlineVariant"]
        };
        resources["MaterialDesign3.ScrollBar.Brushes"] = new ResourceDictionary
        {
            ["MaterialDesign.Brush.ScrollBar.RepeatButtonBackground"] = Brushes.Transparent,
            ["MaterialDesign.Brush.ScrollBar.ActiveBackground"] = new SolidColorBrush(onSurface) { Opacity = 0.10 },
            ["MaterialDesign.Brush.Foreground"] = resources["MaterialDesign3.Brush.OnSurfaceVariant"]
        };

        // Resolve the shared grid templates against this scheme without replacing MD2 resources.
        resources["MaterialDesign3.DataGrid.Brushes"] = new ResourceDictionary
        {
            ["MaterialDesign.Brush.DataGrid.Selected"] = resources["MaterialDesign.Brush.Secondary.Container"],
            ["MaterialDesign.Brush.DataGrid.RowHoverBackground"] = new SolidColorBrush(onSurface) { Opacity = 0.08 },
            ["MaterialDesign.Brush.DataGrid.ButtonPressed"] = new SolidColorBrush(onSurface) { Opacity = 0.10 },
            ["MaterialDesign.Brush.DataGrid.PopupBorder"] = resources["MaterialDesign3.Brush.OutlineVariant"],
            ["MaterialDesign.Brush.Primary"] = resources["MaterialDesign3.Brush.Primary"],
            ["MaterialDesign.Brush.Error"] = resources["MaterialDesign3.Brush.Error"],
            ["MaterialDesign.Brush.Foreground"] = resources["MaterialDesign3.Brush.OnSurface"],
            ["MaterialDesign.Brush.Background"] = resources["MaterialDesign3.Brush.SurfaceContainer"]
        };
    }

    public static void SetObsoleteBrushes(this ResourceDictionary resourceDictionary, Theme theme)
    {
        if (resourceDictionary is null) throw new ArgumentNullException(nameof(resourceDictionary));
        if (theme is null) throw new ArgumentNullException(nameof(theme));

        foreach (object? key in resourceDictionary.Keys)
        {
            if (resourceDictionary[key] is MaterialDesignColors.StaticResourceExtension staticResource)
            {
                resourceDictionary[key] = new MaterialDesignColors.StaticResourceExtension(staticResource.ResourceKey);
            }
        }
    }


    public static Theme GetTheme(this ResourceDictionary resourceDictionary)
    {
        if (resourceDictionary is null) throw new ArgumentNullException(nameof(resourceDictionary));
        if (resourceDictionary[CurrentThemeKey] is Theme theme)
        {
            return theme;
        }

        theme = new Theme
        {
            PrimaryLight = new ColorPair(GetColor(resourceDictionary, "MaterialDesign.Brush.Primary.Light"),
                                         GetColor(resourceDictionary, "MaterialDesign.Brush.Primary.Light.Foreground")),
            PrimaryMid = new ColorPair(GetColor(resourceDictionary, "MaterialDesign.Brush.Primary"),
                                       GetColor(resourceDictionary, "MaterialDesign.Brush.Primary.Foreground")),
            PrimaryDark = new ColorPair(GetColor(resourceDictionary, "MaterialDesign.Brush.Primary.Dark"),
                                        GetColor(resourceDictionary, "MaterialDesign.Brush.Primary.Dark.Foreground")),

            SecondaryLight = new ColorPair(GetColor(resourceDictionary, "MaterialDesign.Brush.Secondary.Light"),
                                           GetColor(resourceDictionary, "MaterialDesign.Brush.Secondary.Light.Foreground")),
            SecondaryMid = new ColorPair(GetColor(resourceDictionary, "MaterialDesign.Brush.Secondary"),
                                         GetColor(resourceDictionary, "MaterialDesign.Brush.Secondary.Foreground")),
            SecondaryDark = new ColorPair(GetColor(resourceDictionary, "MaterialDesign.Brush.Secondary.Dark"),
                                          GetColor(resourceDictionary, "MaterialDesign.Brush.Secondary.Dark.Foreground")),
        };
        LoadThemeColors(resourceDictionary, theme);
        return theme;
    }

    private static partial void LoadThemeColors(ResourceDictionary resourceDictionary, Theme theme);

    private static Color GetColor(ResourceDictionary resourceDictionary, params string[] keys)
    {
        foreach (string key in keys)
        {
            if (TryGetColor(resourceDictionary, key, out Color color))
            {
                return color;
            }
        }
        throw new InvalidOperationException($"Could not locate required resource with key(s) '{string.Join(", ", keys)}'");
    }

    private static bool TryGetColor(ResourceDictionary resourceDictionary, string key, out Color color)
    {
        if (resourceDictionary[key] is SolidColorBrush brush)
        {
            color = brush.Color;
            return true;
        }
        color = default;
        return false;
    }

    public static IThemeManager? GetThemeManager(this ResourceDictionary resourceDictionary)
    {
        if (resourceDictionary is null) throw new ArgumentNullException(nameof(resourceDictionary));
        return resourceDictionary[ThemeManagerKey] as IThemeManager;
    }

    internal static void SetSolidColorBrush(this ResourceDictionary sourceDictionary, string name, Color value)
    {
        if (sourceDictionary is null) throw new ArgumentNullException(nameof(sourceDictionary));
        if (name is null) throw new ArgumentNullException(nameof(name));

        if (sourceDictionary[name] is SolidColorBrush brush)
        {
            if (brush.Color == value) return;

            if (!brush.IsFrozen)
            {
                var animation = new ColorAnimation
                {
                    From = brush.Color,
                    To = value,
                    Duration = new Duration(TimeSpan.FromMilliseconds(300))
                };
                brush.BeginAnimation(SolidColorBrush.ColorProperty, animation);
                return;
            }
        }

        var newBrush = new SolidColorBrush(value);
        newBrush.Freeze();
        sourceDictionary[name] = newBrush;
    }

    private static void AdjustColors(Color background, ColorAdjustment colorAdjustment, ref Color light, ref Color mid, ref Color dark)
    {
        double offset;
        switch (colorAdjustment.Contrast)
        {
            case Contrast.Low:
                if (background.IsLightColor())
                {
                    dark = dark.EnsureContrastRatio(background, colorAdjustment.DesiredContrastRatio, out offset);
                    if (Math.Abs(offset) > 0.0)
                    {
                        mid = mid.ShiftLightness(offset);
                        light = light.ShiftLightness(offset);
                    }
                }
                else
                {
                    light = light.EnsureContrastRatio(background, colorAdjustment.DesiredContrastRatio, out offset);
                    if (Math.Abs(offset) > 0.0)
                    {
                        mid = mid.ShiftLightness(offset);
                        dark = dark.ShiftLightness(offset);
                    }
                }
                break;
            case Contrast.Medium:
                mid = mid.EnsureContrastRatio(background, colorAdjustment.DesiredContrastRatio, out offset);
                if (Math.Abs(offset) > 0.0)
                {
                    dark = dark.ShiftLightness(offset);
                    light = light.ShiftLightness(offset);
                }
                break;
            case Contrast.High:
                if (background.IsLightColor())
                {
                    light = light.EnsureContrastRatio(background, colorAdjustment.DesiredContrastRatio, out offset);
                    if (Math.Abs(offset) > 0.0)
                    {
                        mid = mid.ShiftLightness(offset);
                        dark = dark.ShiftLightness(offset);
                    }
                }
                else
                {
                    dark = dark.EnsureContrastRatio(background, colorAdjustment.DesiredContrastRatio, out offset);
                    if (Math.Abs(offset) > 0.0)
                    {
                        light = light.ShiftLightness(offset);
                        mid = mid.ShiftLightness(offset);
                    }
                }
                break;
        }
    }

    private class ThemeManager(ResourceDictionary resourceDictionary) : IThemeManager
    {
        private readonly ResourceDictionary _resourceDictionary = resourceDictionary ?? throw new ArgumentNullException(nameof(resourceDictionary));

        public event EventHandler<ThemeChangedEventArgs>? ThemeChanged;

        public void OnThemeChange(Theme oldTheme, Theme newTheme)
            => ThemeChanged?.Invoke(this, new ThemeChangedEventArgs(_resourceDictionary, oldTheme, newTheme));
    }
}
