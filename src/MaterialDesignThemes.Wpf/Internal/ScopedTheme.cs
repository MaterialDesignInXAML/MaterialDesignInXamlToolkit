namespace MaterialDesignThemes.Wpf.Internal;

// Shared templates look up legacy brush names. Resolve them inside the
// MD3 control only, and detach the old palette on theme or style changes.
public static class ScopedTheme
{
    internal static readonly DependencyProperty IsMaterialDesign3WindowProperty = DependencyProperty.RegisterAttached(
        "IsMaterialDesign3Window", typeof(bool), typeof(ScopedTheme),
        new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

    internal static bool GetIsMaterialDesign3Window(DependencyObject element) => (bool)element.GetValue(IsMaterialDesign3WindowProperty);
    internal static void SetIsMaterialDesign3Window(DependencyObject element, bool value) => element.SetValue(IsMaterialDesign3WindowProperty, value);

    public static readonly DependencyProperty BrushesProperty = DependencyProperty.RegisterAttached(
        "Brushes", typeof(ResourceDictionary), typeof(ScopedTheme), new PropertyMetadata(null, OnBrushesChanged));

    public static ResourceDictionary? GetBrushes(FrameworkElement element) => (ResourceDictionary?)element.GetValue(BrushesProperty);
    public static void SetBrushes(FrameworkElement element, ResourceDictionary? value) => element.SetValue(BrushesProperty, value);

    private static void OnBrushesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var dictionaries = ((FrameworkElement)d).Resources.MergedDictionaries;
        if (e.OldValue is ResourceDictionary previous)
            dictionaries.Remove(previous);
        if (e.NewValue is ResourceDictionary current)
            dictionaries.Insert(0, current);
    }
}
