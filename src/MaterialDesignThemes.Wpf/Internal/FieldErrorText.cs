using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Threading;

namespace MaterialDesignThemes.Wpf.Internal;

// The message is part of the field layout, so it can wrap without covering the next control.
internal sealed class FieldErrorText : TextBlock
{
    // The shared templates only acquire the MD3 bindings while an inline error is present.
    public static readonly DependencyProperty MessageStyleProperty = DependencyProperty.RegisterAttached(
        "MessageStyle", typeof(Style), typeof(FieldErrorText), new PropertyMetadata(null));

    public static Style? GetMessageStyle(DependencyObject element) => (Style?)element.GetValue(MessageStyleProperty);
    public static void SetMessageStyle(DependencyObject element, Style? value) => element.SetValue(MessageStyleProperty, value);

    static FieldErrorText()
    {
        VisibilityProperty.OverrideMetadata(typeof(FieldErrorText), new FrameworkPropertyMetadata(Visibility.Collapsed));
#if NET8_0_OR_GREATER
        AutomationProperties.LiveSettingProperty.OverrideMetadata(typeof(FieldErrorText),
            new FrameworkPropertyMetadata(AutomationLiveSetting.Polite));
        TextProperty.OverrideMetadata(typeof(FieldErrorText), new FrameworkPropertyMetadata(OnTextChanged));
#endif
    }

#if NET8_0_OR_GREATER
    private static void OnTextChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
    {
        var message = (FieldErrorText)sender;
        if (string.IsNullOrEmpty(message.Text) || !AutomationPeer.ListenerExists(AutomationEvents.LiveRegionChanged))
            return;

        message.Dispatcher.InvokeAsync(() =>
        {
            if (message.IsVisible && message.Text == (string)args.NewValue)
                UIElementAutomationPeer.CreatePeerForElement(message)?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
        }, DispatcherPriority.Loaded);
    }
#endif
}
