using System.Windows.Media;

namespace MaterialDesignThemes.Wpf.Internal;

internal enum FieldPopupPosition { Default, Above, Hidden }

// PopupEx follows window moves and size changes. A field can also move inside
// a stationary window when its card reflows or a ScrollViewer scrolls.
internal sealed class FieldPopup(PopupEx popup)
{
    public static readonly DependencyProperty TrackFieldProperty = DependencyProperty.RegisterAttached(
        "TrackField", typeof(bool), typeof(FieldPopup), new PropertyMetadata(false, OnTrackFieldChanged));

    public static bool GetTrackField(DependencyObject element) => (bool)element.GetValue(TrackFieldProperty);
    public static void SetTrackField(DependencyObject element, bool value) => element.SetValue(TrackFieldProperty, value);

    public static readonly DependencyProperty PositionProperty = DependencyProperty.RegisterAttached(
        "Position", typeof(FieldPopupPosition), typeof(FieldPopup), new PropertyMetadata(FieldPopupPosition.Default));

    public static FieldPopupPosition GetPosition(DependencyObject element) => (FieldPopupPosition)element.GetValue(PositionProperty);
    public static void SetPosition(DependencyObject element, FieldPopupPosition value) => element.SetValue(PositionProperty, value);

    private static void OnTrackFieldChanged(DependencyObject d, DependencyPropertyChangedEventArgs args)
    {
        var popup = (PopupEx)d;
        if ((bool)args.NewValue)
        {
            popup.Opened += OnOpened;
            if (popup.IsOpen && popup.Child is { IsVisible: true }) OnOpened(popup, EventArgs.Empty);
        }
        else
        {
            popup.Opened -= OnOpened;
            popup.ClearValue(PositionProperty);
        }
    }

    private static void OnOpened(object? sender, EventArgs args)
    {
        var popup = (PopupEx)sender!;
        var tracker = new FieldPopup(popup);
        popup.LayoutUpdated += tracker.OnLayout;
        popup.Closed += tracker.OnClosed;
        popup.Unloaded += tracker.OnUnloaded;
        tracker.OnLayout(null, EventArgs.Empty);
    }

    private Rect _lastBounds = Rect.Empty;

    private void OnClosed(object? sender, EventArgs args)
    {
        // Keep watching a clipped field so the template can reopen it on scroll.
        if (GetPosition(popup) != FieldPopupPosition.Hidden) Detach();
    }

    private void OnUnloaded(object sender, RoutedEventArgs args)
    {
        Detach();
        popup.ClearValue(PositionProperty);
    }

    private void Detach()
    {
        popup.LayoutUpdated -= OnLayout;
        popup.Closed -= OnClosed;
        popup.Unloaded -= OnUnloaded;
    }

    private void OnLayout(object? sender, EventArgs args)
    {
        if (!GetTrackField(popup))
        {
            Detach();
            return;
        }
        if (popup.PlacementTarget is not FrameworkElement field || !field.IsArrangeValid ||
            PresentationSource.FromVisual(field)?.RootVisual is not FrameworkElement root) return;

        Rect bounds = field.TransformToAncestor(root).TransformBounds(new Rect(field.RenderSize));
        var viewport = new Rect(root.RenderSize);
        for (DependencyObject? parent = VisualTreeHelper.GetParent(field); parent != root && parent != null;
             parent = VisualTreeHelper.GetParent(parent))
        {
            if (parent is ScrollContentPresenter presenter)
                viewport.Intersect(presenter.TransformToAncestor(root).TransformBounds(new Rect(presenter.RenderSize)));
        }

        var position = FieldPopupPosition.Default;
        if (!field.IsVisible || !viewport.IntersectsWith(bounds))
            position = FieldPopupPosition.Hidden;
        else if (popup.Child is FrameworkElement message &&
                 viewport.Bottom - bounds.Bottom < message.ActualHeight + Math.Abs(popup.VerticalOffset) &&
                 bounds.Top - viewport.Top > viewport.Bottom - bounds.Bottom)
            position = FieldPopupPosition.Above;

        var previous = GetPosition(popup);
        if (previous != position)
        {
            if (previous == FieldPopupPosition.Hidden) Detach();
            SetPosition(popup, position);
        }
        if (popup.IsOpen && bounds != _lastBounds)
        {
            _lastBounds = bounds;
            popup.RefreshPosition();
        }
    }
}
