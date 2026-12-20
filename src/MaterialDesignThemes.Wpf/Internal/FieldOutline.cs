using System.Windows.Media;

namespace MaterialDesignThemes.Wpf.Internal;

// Clip the border drawing only. A UIElement.Clip would also cut off the label and editor.
internal sealed class FieldOutline : Border
{
    public static readonly DependencyProperty TargetProperty = DependencyProperty.RegisterAttached(
        "Target", typeof(FrameworkElement), typeof(FieldOutline), new PropertyMetadata(null, OnTargetChanged));

    public static FrameworkElement? GetTarget(DependencyObject element) => (FrameworkElement?)element.GetValue(TargetProperty);
    public static void SetTarget(DependencyObject element, FrameworkElement? value) => element.SetValue(TargetProperty, value);

    private FrameworkElement? _label;

    private static void OnTargetChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
    {
        var label = (FrameworkElement)sender;
        if (args.OldValue is FieldOutline previous && previous._label == label)
            previous.SetLabel(null);
        if (args.NewValue is FieldOutline outline)
            outline.SetLabel(label);
    }

    private void SetLabel(FrameworkElement? label)
    {
        if (_label != null) _label.SizeChanged -= OnLabelSizeChanged;
        _label = label;
        if (_label != null) _label.SizeChanged += OnLabelSizeChanged;
        InvalidateVisual();
    }

    private void OnLabelSizeChanged(object sender, SizeChangedEventArgs e) => InvalidateVisual();

    protected override void OnRender(DrawingContext dc)
    {
        if (_label is not { ActualWidth: > 0, ActualHeight: > 0 } label || !IsAncestorOf(label))
        {
            base.OnRender(dc);
            return;
        }

        // The transformed label includes the animated scale, alignment and floating margins.
        Rect bounds = label.TransformToAncestor(this).TransformBounds(new Rect(label.RenderSize));
        // The vertical transform may still be animating when the label reaches its final width.
        var gap = new Rect(bounds.Left, 0, bounds.Width, BorderThickness.Top);

        var clip = new CombinedGeometry(GeometryCombineMode.Exclude,
            new RectangleGeometry(new Rect(RenderSize)), new RectangleGeometry(gap));
        clip.Freeze();
        dc.PushClip(clip);
        base.OnRender(dc);
        dc.Pop();
    }
}
