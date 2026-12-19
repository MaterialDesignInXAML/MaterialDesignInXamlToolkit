using System.Windows.Media;
using System.Windows.Media.Animation;

namespace MaterialDesignThemes.Wpf.Transitions;

// KeySpline evaluates the Material cubic Bezier in time, including its x control points.
internal sealed class MaterialDesign3Easing : IEasingFunction
{
    public static IEasingFunction Standard { get; } = new MaterialDesign3Easing(0.2, 0, 0, 1);
    public static IEasingFunction Decelerate { get; } = new MaterialDesign3Easing(0, 0, 0, 1);
    public static IEasingFunction Accelerate { get; } = new MaterialDesign3Easing(0.3, 0, 1, 1);

    private readonly KeySpline _curve;

    private MaterialDesign3Easing(double x1, double y1, double x2, double y2)
    {
        _curve = new KeySpline(x1, y1, x2, y2);
        _curve.Freeze();
    }

    public double Ease(double normalizedTime) => _curve.GetSplineProgress(normalizedTime);
}

internal sealed class MaterialDesign3StateManager : VisualStateManager
{
    // Let the template suppress its static layer only while a real ripple supplies feedback.
    public static readonly DependencyProperty IsRipplingProperty = DependencyProperty.RegisterAttached(
        "IsRippling", typeof(bool), typeof(MaterialDesign3StateManager), new PropertyMetadata(false));

    public static bool GetIsRippling(Ripple ripple) => (bool)ripple.GetValue(IsRipplingProperty);

    protected override bool GoToStateCore(FrameworkElement control, FrameworkElement stateGroupsRoot,
        string stateName, VisualStateGroup group, VisualState state, bool useTransitions)
    {
        // A custom manager also receives requests for states absent from the template.
        if (state is null || group is null) return false;
        bool changed = base.GoToStateCore(control, stateGroupsRoot, stateName, group, state,
            useTransitions && SystemParameters.ClientAreaAnimation && !TransitionAssist.GetDisableTransitions(stateGroupsRoot));
        if (changed && control is Ripple ripple)
            ripple.SetValue(IsRipplingProperty, stateName == Ripple.TemplateStateMousePressed);
        return changed;
    }
}

internal sealed class FadeThroughWipe : ITransitionWipe
{
    public void Wipe(TransitionerSlide fromSlide, TransitionerSlide toSlide, Point origin, IZIndexController zIndexController)
    {
        zIndexController.Stack(toSlide, fromSlide);
        double start = fromSlide.Opacity;
        fromSlide.BeginAnimation(UIElement.OpacityProperty, null);
        toSlide.BeginAnimation(UIElement.OpacityProperty, null);
        if (TransitionAssist.GetDisableTransitions(toSlide) || !SystemParameters.ClientAreaAnimation) return;

        // Transitioner sets the underlying opacity after Wipe. Return to it when the frames finish.
        fromSlide.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimationUsingKeyFrames
        {
            FillBehavior = FillBehavior.Stop,
            KeyFrames =
            {
                new LinearDoubleKeyFrame(start, TimeSpan.Zero),
                new SplineDoubleKeyFrame(0, TimeSpan.FromMilliseconds(100), new KeySpline(0.3, 0, 1, 1))
            }
        });
        toSlide.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimationUsingKeyFrames
        {
            FillBehavior = FillBehavior.Stop,
            KeyFrames =
            {
                new DiscreteDoubleKeyFrame(0, TimeSpan.Zero),
                new DiscreteDoubleKeyFrame(0, TimeSpan.FromMilliseconds(100)),
                new SplineDoubleKeyFrame(1, TimeSpan.FromMilliseconds(300), new KeySpline(0, 0, 0, 1))
            }
        });
    }
}

internal sealed class MaterialDesign3Entrance : TransitionEffectBase
{
    public override Timeline? Build<TSubject>(TSubject effectSubject)
    {
        if (TransitionAssist.GetDisableTransitions(effectSubject) || !SystemParameters.ClientAreaAnimation ||
            effectSubject is TransitioningContentBase { OpeningEffects.Count: > 0 }) return null;

        var timeline = new ParallelTimeline { FillBehavior = FillBehavior.Stop };
        var fade = Enter(0, 150, UIElement.OpacityProperty);
        Storyboard.SetTarget(fade, effectSubject);
        timeline.Children.Add(fade);
        foreach (var axis in new[] { ScaleTransform.ScaleXProperty, ScaleTransform.ScaleYProperty })
        {
            var scale = Enter(0.92, 300, axis);
            Storyboard.SetTargetName(scale, effectSubject.ScaleTransformName);
            timeline.Children.Add(scale);
        }
        return timeline;

        DoubleAnimationUsingKeyFrames Enter(double start, int milliseconds, DependencyProperty property)
        {
            var animation = new DoubleAnimationUsingKeyFrames
            {
                KeyFrames =
                {
                    new DiscreteDoubleKeyFrame(start, TimeSpan.Zero),
                    new DiscreteDoubleKeyFrame(start, effectSubject.Offset),
                    new SplineDoubleKeyFrame(1, effectSubject.Offset + TimeSpan.FromMilliseconds(milliseconds),
                        new KeySpline(0.05, 0.7, 0.1, 1))
                }
            };
            Storyboard.SetTargetProperty(animation, new PropertyPath(property));
            return animation;
        }
    }
}
