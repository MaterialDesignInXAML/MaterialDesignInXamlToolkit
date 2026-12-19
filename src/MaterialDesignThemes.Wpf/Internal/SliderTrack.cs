using System.Windows.Media;

namespace MaterialDesignThemes.Wpf.Internal;

// Use the same value axis for the track, stops and selection as the native Track uses for its thumb.
internal sealed class SliderTrack : TickBar
{
    public static readonly DependencyProperty ValueProperty = Register(nameof(Value), 0d);
    public static readonly DependencyProperty InactiveFillProperty = Register<Brush>(nameof(InactiveFill), Brushes.Transparent);
    public static readonly DependencyProperty ActiveStopProperty = Register<Brush>(nameof(ActiveStop), Brushes.Transparent);
    public static readonly DependencyProperty InactiveStopProperty = Register<Brush>(nameof(InactiveStop), Brushes.Transparent);
    public static readonly DependencyProperty ShowTicksProperty = Register(nameof(ShowTicks), false);
    public static readonly DependencyProperty HideActiveTrackProperty = Register(nameof(HideActiveTrack), false);

    private static DependencyProperty Register<T>(string name, T value) =>
        DependencyProperty.Register(name, typeof(T), typeof(SliderTrack),
            new FrameworkPropertyMetadata(value, FrameworkPropertyMetadataOptions.AffectsRender));

    public double Value { get => (double)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public Brush InactiveFill { get => (Brush)GetValue(InactiveFillProperty); set => SetValue(InactiveFillProperty, value); }
    public Brush ActiveStop { get => (Brush)GetValue(ActiveStopProperty); set => SetValue(ActiveStopProperty, value); }
    public Brush InactiveStop { get => (Brush)GetValue(InactiveStopProperty); set => SetValue(InactiveStopProperty, value); }
    public bool ShowTicks { get => (bool)GetValue(ShowTicksProperty); set => SetValue(ShowTicksProperty, value); }
    public bool HideActiveTrack { get => (bool)GetValue(HideActiveTrackProperty); set => SetValue(HideActiveTrackProperty, value); }

    protected override void OnRender(DrawingContext dc)
    {
        bool vertical = Placement is TickBarPlacement.Left or TickBarPlacement.Right;
        double length = (vertical ? ActualHeight : ActualWidth) - ReservedSpace;
        double range = Maximum - Minimum;
        if (length <= 0 || range <= 0) return;

        // Draw from minimum to maximum in local coordinates, with y=0 at the track centre.
        double direction = IsDirectionReversed ? -1 : 1;
        double origin = ReservedSpace / 2 + (IsDirectionReversed ? length : 0);
        dc.PushTransform(vertical
            ? new MatrixTransform(0, -direction, 1, 0, ActualWidth / 2, ActualHeight - origin)
            : new MatrixTransform(direction, 0, 0, 1, origin, ActualHeight / 2));

        double Position(double value) => (value - Minimum) / range * length;
        double thumb = Position(Value);
        const double gap = 6; // Half the handle width plus 4 dp of clearance.
        DrawSegment(dc, HideActiveTrack ? InactiveFill : Fill, -8, thumb - gap, true, IsEnabled ? 1 : HideActiveTrack ? .12 : .38);
        DrawSegment(dc, InactiveFill, thumb + gap, length + 8, false, IsEnabled ? 1 : .12);

        void DrawStop(double x)
        {
            if (x < 0 || x > length || Math.Abs(x - thumb) < gap + 2) return;
            bool active = x < thumb && !HideActiveTrack;
            dc.DrawEllipse(active ? ActiveStop : InactiveStop, null, new Point(x, 0), 2, 2);
        }

        DrawStop(length);
        if (ShowTicks)
        {
            DrawStop(0);
            if (Ticks is { Count: > 0 })
            {
                foreach (double tick in Ticks)
                    if (tick > Minimum && tick < Maximum) DrawStop(Position(tick));
            }
            else if (TickFrequency > 0)
            {
                // Avoid overlapping markers or unbounded loops for very small tick frequencies.
                double step = TickFrequency / range * length;
                if (step >= 8)
                    for (double x = step; x < length - .01; x += step) DrawStop(x);
            }
        }

        if (IsSelectionRangeEnabled && SelectionEnd > SelectionStart)
        {
            double start = Position(SelectionStart);
            dc.DrawRoundedRectangle(Fill, null, new Rect(start, 12, Position(SelectionEnd) - start, 3), 1.5, 1.5);
        }
        dc.Pop();
    }

    private static void DrawSegment(DrawingContext dc, Brush brush, double start, double end, bool active, double opacity)
    {
        if (end - start <= 2) return;
        double outer = Math.Min(8, end - start - 2);
        double left = active ? outer : 2;
        double right = active ? 2 : outer;
        var shape = new StreamGeometry();
        using (var path = shape.Open())
        {
            path.BeginFigure(new Point(start + left, -8), true, true);
            path.LineTo(new Point(end - right, -8), true, false);
            path.ArcTo(new Point(end, -8 + right), new Size(right, right), 0, false, SweepDirection.Clockwise, true, false);
            path.LineTo(new Point(end, 8 - right), true, false);
            path.ArcTo(new Point(end - right, 8), new Size(right, right), 0, false, SweepDirection.Clockwise, true, false);
            path.LineTo(new Point(start + left, 8), true, false);
            path.ArcTo(new Point(start, 8 - left), new Size(left, left), 0, false, SweepDirection.Clockwise, true, false);
            path.LineTo(new Point(start, -8 + left), true, false);
            path.ArcTo(new Point(start + left, -8), new Size(left, left), 0, false, SweepDirection.Clockwise, true, false);
        }
        shape.Freeze();
        dc.PushOpacity(opacity);
        dc.DrawGeometry(brush, null, shape);
        dc.Pop();
    }
}
