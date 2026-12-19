using System.Windows.Input;

namespace MaterialDesignThemes.Wpf.Behaviors.Internal;

public static class KeyboardFocusAssist
{
    public static readonly DependencyProperty TrackProperty = DependencyProperty.RegisterAttached(
        "Track", typeof(bool), typeof(KeyboardFocusAssist), new PropertyMetadata(false, OnTrackChanged));

    public static bool GetTrack(UIElement element) => (bool)element.GetValue(TrackProperty);
    public static void SetTrack(UIElement element, bool value) => element.SetValue(TrackProperty, value);

    private static readonly DependencyPropertyKey IsVisiblePropertyKey = DependencyProperty.RegisterAttachedReadOnly(
        "IsVisible", typeof(bool), typeof(KeyboardFocusAssist), new PropertyMetadata(false));

    public static readonly DependencyProperty IsVisibleProperty = IsVisiblePropertyKey.DependencyProperty;
    public static bool GetIsVisible(UIElement element) => (bool)element.GetValue(IsVisibleProperty);

    private static void OnTrackChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var element = (UIElement)d;
        if ((bool)e.NewValue)
        {
            element.IsKeyboardFocusedChanged += OnFocusChanged;
            // Clicking the focused control does not raise another focus change.
            element.PreviewKeyDown += ShowFocus;
            element.PreviewMouseDown += HideFocus;
            element.PreviewTouchDown += HideFocus;
            UpdateFocus(element);
        }
        else
        {
            element.IsKeyboardFocusedChanged -= OnFocusChanged;
            element.PreviewKeyDown -= ShowFocus;
            element.PreviewMouseDown -= HideFocus;
            element.PreviewTouchDown -= HideFocus;
            element.ClearValue(IsVisiblePropertyKey);
        }
    }

    private static void OnFocusChanged(object sender, DependencyPropertyChangedEventArgs e) =>
        UpdateFocus((UIElement)sender);

    private static void UpdateFocus(UIElement element) =>
        element.SetValue(IsVisiblePropertyKey, element.IsKeyboardFocused && InputManager.Current.MostRecentInputDevice is KeyboardDevice);

    private static void ShowFocus(object sender, KeyEventArgs e)
    {
        if (sender is UIElement { IsKeyboardFocused: true } element &&
            e.Key is Key.Tab or Key.Left or Key.Right or Key.Up or Key.Down or Key.Space or Key.Enter or Key.Home or Key.End)
            element.SetValue(IsVisiblePropertyKey, true);
    }

    private static void HideFocus(object? sender, InputEventArgs e)
    {
        if (sender is UIElement element)
            element.SetValue(IsVisiblePropertyKey, false);
    }
}
