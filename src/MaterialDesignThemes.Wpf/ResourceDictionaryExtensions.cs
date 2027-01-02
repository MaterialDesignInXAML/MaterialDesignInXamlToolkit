using System.Windows.Media;
using System.Windows.Media.Animation;
using MaterialDesignColors;
using MaterialDesignColors.ColorManipulation;

namespace MaterialDesignThemes.Wpf;

public static partial class ResourceDictionaryExtensions
{
    private const string CurrentThemeKey = nameof(MaterialDesignThemes) + "." + nameof(CurrentThemeKey);
    private const string ThemeManagerKey = nameof(MaterialDesignThemes) + "." + nameof(ThemeManagerKey);

    public static void SetTheme(this ResourceDictionary resourceDictionary, Theme theme)
        => resourceDictionary.SetTheme(theme, batch: false);

    // Only batch fully initialized toolkit dictionaries selected by PaletteHelper.
    // Direct SetTheme calls can occur during XAML initialization.
    internal static void SetApplicationTheme(this ResourceDictionary resources, Theme theme)
        => resources.SetTheme(theme, resources.GetType() == typeof(BundledTheme) || resources.GetType() == typeof(CustomColorTheme));

    private static void SetTheme(this ResourceDictionary resourceDictionary, Theme theme, bool batch)
    {
        if (resourceDictionary is null) throw new ArgumentNullException(nameof(resourceDictionary));
        if (theme is null) throw new ArgumentNullException(nameof(theme));

        // Invalidate dynamic resources once after replacing all the brushes.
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

        SetSolidColorBrush(resourceDictionary, "MaterialDesign.Brush.Primary.Light", primaryLight, theme.TransitionDuration);
        SetSolidColorBrush(resourceDictionary, "MaterialDesign.Brush.Primary.Light.Foreground", theme.PrimaryLight.ForegroundColor ?? primaryLight.ContrastingForegroundColor(), theme.TransitionDuration);
        SetSolidColorBrush(resourceDictionary, "MaterialDesign.Brush.Primary", primaryMid, theme.TransitionDuration);
        SetSolidColorBrush(resourceDictionary, "MaterialDesign.Brush.Primary.Foreground", theme.PrimaryMid.ForegroundColor ?? primaryMid.ContrastingForegroundColor(), theme.TransitionDuration);
        SetSolidColorBrush(resourceDictionary, "MaterialDesign.Brush.Primary.Dark", primaryDark, theme.TransitionDuration);
        SetSolidColorBrush(resourceDictionary, "MaterialDesign.Brush.Primary.Dark.Foreground", theme.PrimaryDark.ForegroundColor ?? primaryDark.ContrastingForegroundColor(), theme.TransitionDuration);

        SetSolidColorBrush(resourceDictionary, "MaterialDesign.Brush.Secondary.Light", secondaryLight, theme.TransitionDuration);
        SetSolidColorBrush(resourceDictionary, "MaterialDesign.Brush.Secondary.Light.Foreground", theme.SecondaryLight.ForegroundColor ?? secondaryLight.ContrastingForegroundColor(), theme.TransitionDuration);
        SetSolidColorBrush(resourceDictionary, "MaterialDesign.Brush.Secondary", secondaryMid, theme.TransitionDuration);
        SetSolidColorBrush(resourceDictionary, "MaterialDesign.Brush.Secondary.Foreground", theme.SecondaryMid.ForegroundColor ?? secondaryMid.ContrastingForegroundColor(), theme.TransitionDuration);
        SetSolidColorBrush(resourceDictionary, "MaterialDesign.Brush.Secondary.Dark", secondaryDark, theme.TransitionDuration);
        SetSolidColorBrush(resourceDictionary, "MaterialDesign.Brush.Secondary.Dark.Foreground", theme.SecondaryDark.ForegroundColor ?? secondaryDark.ContrastingForegroundColor(), theme.TransitionDuration);

        ApplyThemeColors(resourceDictionary, theme);
    }

    private static partial void ApplyThemeColors(ResourceDictionary resourceDictionary, Theme theme);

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

    internal static void SetSolidColorBrush(this ResourceDictionary sourceDictionary, string name, Color value, TimeSpan transitionDuration)
    {
        if (sourceDictionary is null) throw new ArgumentNullException(nameof(sourceDictionary));
        if (name is null) throw new ArgumentNullException(nameof(name));

        if (sourceDictionary[name] is SolidColorBrush brush)
        {
            var currentTransition = (BrushTransition?)brush.GetValue(BrushTransitionProperty);
            if ((currentTransition?.Target ?? brush.Color) == value) return;

            // Brushes the application supplied unfrozen are always animated in place, and stay unfrozen
            bool freezeWhenCompleted = brush.IsFrozen || currentTransition?.FreezeWhenCompleted == true;
            if (!freezeWhenCompleted)
            {
                BeginTransition(brush, value, transitionDuration > TimeSpan.Zero ? transitionDuration : TimeSpan.FromMilliseconds(300), false);
                return;
            }

            if (transitionDuration > TimeSpan.Zero)
            {
                if (brush.IsFrozen)
                {
                    var transitionBrush = new SolidColorBrush(brush.Color);
                    // Must be animating before it is added, WPF freezes any brush it can in Application.Resources
                    BeginTransition(transitionBrush, value, transitionDuration, true);
                    sourceDictionary[name] = transitionBrush;
                }
                else
                {
                    BeginTransition(brush, value, transitionDuration, true);
                }
                return;
            }
        }

        var newBrush = new SolidColorBrush(value);
        newBrush.Freeze();
        sourceDictionary[name] = newBrush;
    }

    private static void BeginTransition(SolidColorBrush brush, Color target, TimeSpan duration, bool freezeWhenCompleted)
    {
        var transition = new BrushTransition(target, freezeWhenCompleted);
        brush.SetValue(BrushTransitionProperty, transition);

        var animation = new ColorAnimation(target, duration);
        animation.Completed += (_, _) =>
        {
            // A newer transition has taken over this brush
            if (brush.GetValue(BrushTransitionProperty) != transition) return;

            brush.ClearValue(BrushTransitionProperty);
            if (freezeWhenCompleted)
            {
                brush.Color = target;
                brush.BeginAnimation(SolidColorBrush.ColorProperty, null);
                brush.Freeze();
            }
        };
        brush.BeginAnimation(SolidColorBrush.ColorProperty, animation);
    }

    private static readonly DependencyProperty BrushTransitionProperty =
        DependencyProperty.RegisterAttached("BrushTransition", typeof(BrushTransition), typeof(ResourceDictionaryExtensions));

    private sealed class BrushTransition(Color target, bool freezeWhenCompleted)
    {
        public Color Target { get; } = target;
        public bool FreezeWhenCompleted { get; } = freezeWhenCompleted;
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
