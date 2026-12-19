namespace MaterialDesignThemes.Wpf;

/// <summary>
/// A Material Design 3 top app bar. Place navigation controls in Header and trailing actions in Content.
/// </summary>
public class TopAppBar : HeaderedContentControl
{
    private const double CompactHeight = 64;
    private FrameworkElement? _expandedTitle;
    private FrameworkElement? _compactTitle;
    private FrameworkElement? _expansion;

    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(TopAppBar), new PropertyMetadata(string.Empty));

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public static readonly DependencyProperty ExpandedHeightProperty =
        DependencyProperty.Register(nameof(ExpandedHeight), typeof(double), typeof(TopAppBar),
            new PropertyMetadata(CompactHeight, OnScrollGeometryChanged),
            value => (double)value >= CompactHeight && !double.IsInfinity((double)value));

    /// <summary>Height at the top of the scroll range. The first 64 units remain pinned.</summary>
    public double ExpandedHeight
    {
        get => (double)GetValue(ExpandedHeightProperty);
        set => SetValue(ExpandedHeightProperty, value);
    }

    public static readonly DependencyProperty ScrollOffsetProperty =
        DependencyProperty.Register(nameof(ScrollOffset), typeof(double), typeof(TopAppBar),
            new PropertyMetadata(0d, OnScrollGeometryChanged), value => !double.IsNaN((double)value));

    /// <summary>Bind to a pixel-scrolling ScrollViewer's VerticalOffset to collapse the bar and change its surface.</summary>
    public double ScrollOffset
    {
        get => (double)GetValue(ScrollOffsetProperty);
        set => SetValue(ScrollOffsetProperty, value);
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _expansion = GetTemplateChild("Expansion") as FrameworkElement;
        _expandedTitle = GetTemplateChild("ExpandedTitle") as FrameworkElement;
        _compactTitle = GetTemplateChild("TitleText") as FrameworkElement;
        UpdateCollapse();
    }

    private static void OnScrollGeometryChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((TopAppBar)d).UpdateCollapse();

    private void UpdateCollapse()
    {
        if (_expansion is null || _expandedTitle is null || _compactTitle is null) return;

        double range = ExpandedHeight - CompactHeight;
        double remaining = Math.Max(0, range - Math.Max(0, ScrollOffset));
        double fraction = range > 0 ? remaining / range : 0;
        _expansion.Height = remaining;
        // Fade the lower title out before it reaches the navigation and action icons.
        _expandedTitle.Opacity = Math.Max(0, 2 * fraction - 1);
        _compactTitle.Opacity = Math.Min(1, 1.5 * (1 - fraction));
    }
}
