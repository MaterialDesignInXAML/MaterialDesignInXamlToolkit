namespace MaterialDesignThemes.Wpf;

public static class ChipAssist
{
    /// <summary>Indicates selection for input chips and selectable chip containers.</summary>
    public static readonly DependencyProperty IsSelectedProperty = DependencyProperty.RegisterAttached(
        "IsSelected", typeof(bool), typeof(ChipAssist), new PropertyMetadata(false));

    public static bool GetIsSelected(DependencyObject element) => (bool)element.GetValue(IsSelectedProperty);
    public static void SetIsSelected(DependencyObject element, bool value) => element.SetValue(IsSelectedProperty, value);

    /// <summary>Displays the leading icon as a 24-dip avatar.</summary>
    public static readonly DependencyProperty IsAvatarProperty = DependencyProperty.RegisterAttached(
        "IsAvatar", typeof(bool), typeof(ChipAssist), new PropertyMetadata(false));

    public static bool GetIsAvatar(Chip element) => (bool)element.GetValue(IsAvatarProperty);
    public static void SetIsAvatar(Chip element, bool value) => element.SetValue(IsAvatarProperty, value);
}
