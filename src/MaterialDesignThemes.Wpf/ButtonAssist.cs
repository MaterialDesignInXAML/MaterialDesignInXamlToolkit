namespace MaterialDesignThemes.Wpf;

public static class ButtonAssist
{
    /// <summary>Reserves a minimum 48 DIP interactive area for MD3 buttons and chips, without enlarging their visible surfaces.</summary>
    public static readonly DependencyProperty UseTouchTargetProperty = DependencyProperty.RegisterAttached(
        "UseTouchTarget", typeof(bool), typeof(ButtonAssist),
        new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

    public static bool GetUseTouchTarget(DependencyObject element) => (bool)element.GetValue(UseTouchTargetProperty);
    public static void SetUseTouchTarget(DependencyObject element, bool value) => element.SetValue(UseTouchTargetProperty, value);

    private static readonly CornerRadius DefaultCornerRadius = new CornerRadius(2.0);

    #region AttachedProperty : CornerRadiusProperty
    /// <summary>
    /// Controls the corner radius of the surrounding box.
    /// </summary>
    public static readonly DependencyProperty CornerRadiusProperty
        = DependencyProperty.RegisterAttached("CornerRadius", typeof(CornerRadius), typeof(ButtonAssist), new PropertyMetadata(DefaultCornerRadius));

    public static CornerRadius GetCornerRadius(DependencyObject element) => (CornerRadius)element.GetValue(CornerRadiusProperty);
    public static void SetCornerRadius(DependencyObject element, CornerRadius value) => element.SetValue(CornerRadiusProperty, value);
    #endregion
}
