using System.Windows.Media;
using System.Windows.Media.Animation;

namespace MaterialDesignThemes.Wpf.Internal;

internal enum ButtonProgressPlacement { Bottom, Leading, Center }

internal sealed class ProgressIndicator : FrameworkElement
{
    public static readonly DependencyProperty ButtonPlacementProperty = DependencyProperty.RegisterAttached(
        "ButtonPlacement", typeof(ButtonProgressPlacement), typeof(ProgressIndicator), new PropertyMetadata(ButtonProgressPlacement.Bottom));

    public static ButtonProgressPlacement GetButtonPlacement(DependencyObject element) => (ButtonProgressPlacement)element.GetValue(ButtonPlacementProperty);
    public static void SetButtonPlacement(DependencyObject element, ButtonProgressPlacement value) => element.SetValue(ButtonPlacementProperty, value);

    public static readonly DependencyProperty ActiveProperty = Register<Brush>(nameof(Active), Brushes.Transparent);
    public static readonly DependencyProperty TrackProperty = Register<Brush>(nameof(Track), Brushes.Transparent);
    public static readonly DependencyProperty MinimumProperty = Register(nameof(Minimum), 0d);
    public static readonly DependencyProperty MaximumProperty = Register(nameof(Maximum), 100d);
    public static readonly DependencyProperty ValueProperty = Register(nameof(Value), 0d);
    public static readonly DependencyProperty IsCircularProperty = Register(nameof(IsCircular), false, OnMotionChanged);
    public static readonly DependencyProperty IsIndeterminateProperty = Register(nameof(IsIndeterminate), false, OnMotionChanged);
    private static readonly DependencyProperty PhaseProperty = Register("Phase", .4d);

    private static DependencyProperty Register<T>(string name, T value, PropertyChangedCallback? changed = null) =>
        DependencyProperty.Register(name, typeof(T), typeof(ProgressIndicator),
            new FrameworkPropertyMetadata(value, FrameworkPropertyMetadataOptions.AffectsRender, changed));

    public Brush Active { get => (Brush)GetValue(ActiveProperty); set => SetValue(ActiveProperty, value); }
    public Brush Track { get => (Brush)GetValue(TrackProperty); set => SetValue(TrackProperty, value); }
    public double Minimum { get => (double)GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
    public double Maximum { get => (double)GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    public double Value { get => (double)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public bool IsCircular { get => (bool)GetValue(IsCircularProperty); set => SetValue(IsCircularProperty, value); }
    public bool IsIndeterminate { get => (bool)GetValue(IsIndeterminateProperty); set => SetValue(IsIndeterminateProperty, value); }

    static ProgressIndicator()
    {
        TransitionAssist.DisableTransitionsProperty.OverrideMetadata(typeof(ProgressIndicator),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits, OnMotionChanged));
    }

    private static readonly DependencyProperty AnimationsEnabledProperty =
        Register("AnimationsEnabled", true, OnMotionChanged);

    public ProgressIndicator()
    {
        SetResourceReference(AnimationsEnabledProperty, SystemParameters.ClientAreaAnimationKey);
        IsVisibleChanged += (_, _) => UpdateAnimation();
    }

    private static void OnMotionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((ProgressIndicator)d).UpdateAnimation();

    private void UpdateAnimation()
    {
        // Removing the clock also restores a visible, stationary segment for reduced motion.
        bool animate = IsVisible && IsIndeterminate && (bool)GetValue(AnimationsEnabledProperty) &&
                       !TransitionAssist.GetDisableTransitions(this);
        BeginAnimation(PhaseProperty, animate
            ? new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(IsCircular ? 6000 : 1750)) { RepeatBehavior = RepeatBehavior.Forever }
            : null);
    }

    internal double Fraction => Maximum > Minimum ? Math.Max(0, Math.Min(1, (Value - Minimum) / (Maximum - Minimum))) : 0;

    protected override void OnRender(DrawingContext dc)
    {
        if (ActualWidth <= 0 || ActualHeight <= 0) return;
        double phase = (double)GetValue(PhaseProperty);
        if (IsCircular) DrawCircular(dc, phase);
        else DrawLinear(dc, phase);
    }

    private const double Gap = 4;
    private static readonly KeySpline Accelerate = Spline(.3, 0, .8, .15);
    private const double Turn = 2 * Math.PI;
    private static readonly KeySpline Standard = Spline(.2, 0, 0, 1);

    private static KeySpline Spline(double x1, double y1, double x2, double y2)
    {
        var spline = new KeySpline(x1, y1, x2, y2);
        spline.Freeze();
        return spline;
    }

    private void DrawLinear(DrawingContext dc, double phase)
    {
        double width = ActualWidth;
        double radius = ActualHeight / 2;
        void Segment(Brush brush, double start, double end)
        {
            if (end > start)
                dc.DrawRoundedRectangle(brush, null, new Rect(start, 0, end - start, ActualHeight), radius, radius);
        }

        if (!IsIndeterminate)
        {
            double end = width * Fraction;
            Segment(Active, 0, end);
            Segment(Track, end + Math.Min(end, Gap), width);
            double stop = Math.Min(2, Math.Min(radius, width / 2));
            dc.DrawEllipse(Active, null, new Point(width - Math.Min(radius, width / 2), radius), stop, stop);
            return;
        }

        // Two staggered sweeps, each with an independently timed leading and trailing edge.
        double Edge(int delay, int duration) =>
            width * Accelerate.GetSplineProgress(Math.Max(0, Math.Min(1, (phase * 1750 - delay) / duration)));
        double head = Edge(0, 1000);
        double tail = Edge(250, 1000);
        double nextHead = Edge(650, 850);
        double nextTail = Edge(900, 850);
        Segment(Track, 0, nextTail - Gap);
        Segment(Active, nextTail, nextHead);
        Segment(Track, nextHead + Math.Min(Gap, nextHead), tail - Math.Min(Gap, width - tail));
        Segment(Active, tail, head);
        Segment(Track, head + Math.Min(Gap, head), width);
    }

    internal static (double Start, double Sweep) CircularMotion(double phase)
    {
        // Three steady turns and four 90-degree advances in six seconds. Ease both
        // ends of each 300 ms advance so the speed joins the steady rotation smoothly.
        double interval = phase * 4;
        double completed = Math.Floor(interval);
        double t = Math.Min(1, (interval - completed) * 5);
        double advance = t * t * (3 - 2 * t);
        double start = Turn * (phase * 3 + (completed + advance) / 4);
        double grow = phase < .5 ? phase * 2 : 1 - Standard.GetSplineProgress(phase * 2 - 1);
        return (start, Turn * (.1 + .77 * grow));
    }

    internal static (double Thickness, double GapAngle) CircularMetrics(double diameter, double sweep)
    {
        // Scale the 40-unit indicator down for buttons. Material measures the gap
        // including the round caps against the outer circumference, not the stroke center.
        double scale = Math.Min(1, diameter / 40);
        double thickness = 4 * scale;
        double gapAngle = 2 * (Gap * scale + thickness) / diameter;
        return (thickness, Math.Min(sweep, gapAngle));
    }

    private Pen? _activePen;
    private Pen? _trackPen;

    private void DrawCircular(DrawingContext dc, double phase)
    {
        double diameter = Math.Min(ActualWidth, ActualHeight);
        var (start, sweep) = IsIndeterminate ? CircularMotion(phase) : (-Math.PI / 2, Fraction * Turn);
        var (thickness, gap) = CircularMetrics(diameter, sweep);
        double radius = (diameter - thickness) / 2;
        var center = new Point(ActualWidth / 2, ActualHeight / 2);

        Point At(double angle) => new(center.X + radius * Math.Cos(angle), center.Y + radius * Math.Sin(angle));
        void Arc(ref Pen? pen, Brush brush, double angle, double extent)
        {
            if (extent <= 0 || brush is null) return;
            if (pen is null || pen.Brush != brush || pen.Thickness != thickness)
            {
                pen = new Pen(brush, thickness) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
                // Freezing a pen also freezes its brush. Leave caller-owned mutable brushes alone.
                if (brush.IsFrozen) pen.Freeze();
            }
            if (extent >= Turn)
            {
                dc.DrawEllipse(null, pen, center, radius, radius);
                return;
            }

            var geometry = new StreamGeometry();
            using (var path = geometry.Open())
            {
                path.BeginFigure(At(angle), false, false);
                path.ArcTo(At(angle + extent), new Size(radius, radius), 0, extent > Math.PI, SweepDirection.Clockwise, true, false);
            }
            geometry.Freeze();
            dc.DrawGeometry(null, pen, geometry);
        }

        Arc(ref _trackPen, Track, start + sweep + gap, Turn - sweep - 2 * gap);
        Arc(ref _activePen, Active, start, sweep);
    }
}
