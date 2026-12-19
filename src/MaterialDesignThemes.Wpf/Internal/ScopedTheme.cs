namespace MaterialDesignThemes.Wpf.Internal;

// Shared templates look up legacy brush names. Resolve them inside the
// MD3 control only, and detach the old palette on theme or style changes.
public static class ScopedTheme
{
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
