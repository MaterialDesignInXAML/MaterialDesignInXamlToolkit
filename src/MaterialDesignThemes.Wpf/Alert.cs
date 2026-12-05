using System.ComponentModel;

namespace MaterialDesignThemes.Wpf;

public enum Severity
{
    None,
    Info,
    Success,
    Warning,
    Error
}

/// <summary>
/// Displays a short message, tinted with the semantic color matching its <see cref="Severity"/>.
/// </summary>
public class Alert : ContentControl
{
    /// <summary>
    /// Raises <see cref="CloseClick"/> on the enclosing <see cref="Alert"/>. Usable from any button inside the alert.
    /// </summary>
    public static readonly RoutedCommand CloseCommand = new();

    static Alert()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(Alert), new FrameworkPropertyMetadata(typeof(Alert)));
    }

    public Alert()
    {
        CommandBindings.Add(new CommandBinding(CloseCommand, CloseCommandHandler));
    }

    public Severity Severity
    {
        get => (Severity)GetValue(SeverityProperty);
        set => SetValue(SeverityProperty, value);
    }

    public static readonly DependencyProperty SeverityProperty =
        DependencyProperty.Register(nameof(Severity), typeof(Severity), typeof(Alert), new PropertyMetadata(Severity.None));

    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    public static readonly DependencyProperty CornerRadiusProperty =
        DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius), typeof(Alert), new PropertyMetadata(new CornerRadius(0)));

    /// <summary>
    /// Optional heading shown above the content. Null hides it.
    /// </summary>
    public object? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(object), typeof(Alert), new PropertyMetadata(null));

    /// <summary>
    /// The icon shown before the content. Defaults to an icon matching <see cref="Severity"/>; null hides the icon.
    /// </summary>
    public PackIconKind? IconKind
    {
        get => (PackIconKind?)GetValue(IconKindProperty);
        set => SetValue(IconKindProperty, value);
    }

    public static readonly DependencyProperty IconKindProperty =
        DependencyProperty.Register(nameof(IconKind), typeof(PackIconKind?), typeof(Alert), new PropertyMetadata(null));

    /// <summary>
    /// Shows a close button; clicking it executes <see cref="CloseCommand"/>, which raises <see cref="CloseClick"/>. Hiding the alert is up to the handler.
    /// </summary>
    public bool ShowCloseButton
    {
        get => (bool)GetValue(ShowCloseButtonProperty);
        set => SetValue(ShowCloseButtonProperty, value);
    }

    public static readonly DependencyProperty ShowCloseButtonProperty =
        DependencyProperty.Register(nameof(ShowCloseButton), typeof(bool), typeof(Alert), new PropertyMetadata(false));

    [Category("Behavior")]
    public event RoutedEventHandler CloseClick
    {
        add => AddHandler(CloseClickEvent, value);
        remove => RemoveHandler(CloseClickEvent, value);
    }

    public static readonly RoutedEvent CloseClickEvent =
        EventManager.RegisterRoutedEvent(nameof(CloseClick), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Alert));

    private void CloseCommandHandler(object sender, ExecutedRoutedEventArgs e)
    {
        RaiseEvent(new RoutedEventArgs(CloseClickEvent, this));
        e.Handled = true;
    }
}
