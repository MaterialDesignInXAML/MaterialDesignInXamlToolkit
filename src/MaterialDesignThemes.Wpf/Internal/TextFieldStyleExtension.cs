using System.Windows.Markup;

namespace MaterialDesignThemes.Wpf.Internal;

// Each editor needs its own template and behaviors. Layer the same field appearance
// over those styles without copying the state triggers into every variant.
[MarkupExtensionReturnType(typeof(Style))]
public sealed class TextFieldStyleExtension(string editorKey, string appearanceKey) : MarkupExtension
{
    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        var editor = (Style)new StaticResourceExtension(editorKey).ProvideValue(serviceProvider);
        var appearance = (Style)new StaticResourceExtension(appearanceKey).ProvideValue(serviceProvider);
        var style = new Style(editor.TargetType, editor);
        ApplyAppearance(style, appearance);
        return style;
    }

    private static void ApplyAppearance(Style style, Style appearance)
    {
        if (appearance.BasedOn is { } common)
            ApplyAppearance(style, common);

        foreach (SetterBase setter in appearance.Setters)
            style.Setters.Add(setter);
        foreach (TriggerBase trigger in appearance.Triggers)
            style.Triggers.Add(trigger);
    }
}
