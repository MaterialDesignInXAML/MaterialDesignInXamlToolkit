namespace MaterialDesignThemes.Wpf.Internal;

public static class InternalTextFieldAssist
{
    // Shared templates also host legacy fields inside pickers and other controls.
    public static readonly DependencyProperty IsMaterialDesign3Property = DependencyProperty.RegisterAttached(
        "IsMaterialDesign3", typeof(bool), typeof(InternalTextFieldAssist), new PropertyMetadata(false));
    public static void SetIsMaterialDesign3(DependencyObject element, bool value) => element.SetValue(IsMaterialDesign3Property, value);
    public static bool GetIsMaterialDesign3(DependencyObject element) => (bool)element.GetValue(IsMaterialDesign3Property);

    public static readonly DependencyProperty ShowFieldErrorProperty = DependencyProperty.RegisterAttached(
        "ShowFieldError", typeof(bool), typeof(InternalTextFieldAssist), new PropertyMetadata(false));
    public static void SetShowFieldError(DependencyObject element, bool value) => element.SetValue(ShowFieldErrorProperty, value);
    public static bool GetShowFieldError(DependencyObject element) => (bool)element.GetValue(ShowFieldErrorProperty);

    /// <summary>
    /// Used by text field "wrappers" (i.e. controls hosting a text field and decorating on top of it) to signal to the text field that the mouse is over it,
    /// when in fact it is over a sibling (i.e. something in the wrapper) which is visually placed on top of the text field.
    /// </summary>
    public static readonly DependencyProperty IsMouseOverProperty = DependencyProperty.RegisterAttached(
        "IsMouseOver", typeof(bool), typeof(InternalTextFieldAssist), new PropertyMetadata(default(bool)));
    public static void SetIsMouseOver(DependencyObject element, bool value) => element.SetValue(IsMouseOverProperty, value);
    public static bool GetIsMouseOver(DependencyObject element) => (bool)element.GetValue(IsMouseOverProperty);
}
