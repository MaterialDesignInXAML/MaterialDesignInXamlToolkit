using System.Windows.Documents;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf;

/// <summary>
/// Helper properties for working with text fields.
/// </summary>
public static class TextFieldAssist
{
    /// <summary>
    /// The text box view margin property
    /// </summary>
    public static readonly DependencyProperty TextBoxViewMarginProperty = DependencyProperty.RegisterAttached(
        "TextBoxViewMargin",
        typeof(Thickness),
        typeof(TextFieldAssist),
        new FrameworkPropertyMetadata(new Thickness(double.NegativeInfinity), FrameworkPropertyMetadataOptions.Inherits, TextBoxViewMarginPropertyChangedCallback));

    /// <summary>
    /// Sets the text box view margin.
    /// </summary>
    /// <param name="element">The element.</param>
    /// <param name="value">The value.</param>
    public static void SetTextBoxViewMargin(DependencyObject element, Thickness value) => element.SetValue(TextBoxViewMarginProperty, value);

    /// <summary>
    /// Gets the text box view margin.
    /// </summary>
    /// <param name="element">The element.</param>
    /// <returns>
    /// The <see cref="Thickness" />.
    /// </returns>
    public static Thickness GetTextBoxViewMargin(DependencyObject element) => (Thickness)element.GetValue(TextBoxViewMarginProperty);

    public static readonly DependencyProperty TextBoxViewVerticalAlignmentProperty = DependencyProperty.RegisterAttached(
        "TextBoxViewVerticalAlignment",
        typeof(VerticalAlignment),
        typeof(TextFieldAssist),
        new PropertyMetadata(VerticalAlignment.Stretch, TextBoxViewVerticalAlignmentChangedCallback));

    public static void SetTextBoxViewVerticalAlignment(DependencyObject element, VerticalAlignment value) => element.SetValue(TextBoxViewVerticalAlignmentProperty, value);

    public static VerticalAlignment GetTextBoxViewVerticalAlignment(DependencyObject element) => (VerticalAlignment)element.GetValue(TextBoxViewVerticalAlignmentProperty);

    /// <summary>
    /// Controls the visibility of the underline decoration.
    /// </summary>
    public static readonly DependencyProperty DecorationVisibilityProperty = DependencyProperty.RegisterAttached(
        "DecorationVisibility", typeof(Visibility), typeof(TextFieldAssist), new PropertyMetadata(default(Visibility)));

    /// <summary>
    /// Controls the visibility of the underline decoration.
    /// </summary>
    public static void SetDecorationVisibility(DependencyObject element, Visibility value) => element.SetValue(DecorationVisibilityProperty, value);

    /// <summary>
    /// Controls the visibility of the underline decoration.
    /// </summary>
    /// <param name="element"></param>
    /// <returns></returns>
    public static Visibility GetDecorationVisibility(DependencyObject element) => (Visibility)element.GetValue(DecorationVisibilityProperty);

    /// <summary>
    /// The attached WPF property for getting or setting the <see cref="Brush"/> value for an underline decoration.
    /// </summary>
    public static readonly DependencyProperty UnderlineBrushProperty = DependencyProperty.RegisterAttached(
        "UnderlineBrush", typeof(Brush), typeof(TextFieldAssist), new PropertyMetadata(Brushes.Transparent));

    /// <summary>
    /// Sets the <see cref="Brush"/> used for underline decoration.
    /// </summary>
    /// <param name="element"></param>
    /// <param name="value"></param>
    public static void SetUnderlineBrush(DependencyObject element, Brush value) => element.SetValue(UnderlineBrushProperty, value);

    /// <summary>
    /// Gets the <see cref="Brush"/> used for underline decoration.
    /// </summary>
    /// <param name="element"></param>
    public static Brush GetUnderlineBrush(DependencyObject element) => (Brush)element.GetValue(UnderlineBrushProperty);

    /// <summary>
    /// Controls the visibility of the text field box.
    /// </summary>
    public static readonly DependencyProperty HasFilledTextFieldProperty = DependencyProperty.RegisterAttached(
        "HasFilledTextField", typeof(bool), typeof(TextFieldAssist), new PropertyMetadata(false));

    public static void SetHasFilledTextField(DependencyObject element, bool value) => element.SetValue(HasFilledTextFieldProperty, value);

    public static bool GetHasFilledTextField(DependencyObject element) => (bool)element.GetValue(HasFilledTextFieldProperty);

    /// <summary>
    /// Controls the visibility of the text field area box.
    /// </summary>
    public static readonly DependencyProperty HasOutlinedTextFieldProperty = DependencyProperty.RegisterAttached(
        "HasOutlinedTextField", typeof(bool), typeof(TextFieldAssist), new PropertyMetadata(false));

    public static void SetHasOutlinedTextField(DependencyObject element, bool value) => element.SetValue(HasOutlinedTextFieldProperty, value);

    public static bool GetHasOutlinedTextField(DependencyObject element) => (bool)element.GetValue(HasOutlinedTextFieldProperty);

    /// <summary>
    /// Controls the corner radius of the surrounding box.
    /// </summary>
    public static readonly DependencyProperty TextFieldCornerRadiusProperty = DependencyProperty.RegisterAttached(
        "TextFieldCornerRadius", typeof(CornerRadius), typeof(TextFieldAssist), new PropertyMetadata(new CornerRadius(0.0)));

    public static void SetTextFieldCornerRadius(DependencyObject element, CornerRadius value) => element.SetValue(TextFieldCornerRadiusProperty, value);

    public static CornerRadius GetTextFieldCornerRadius(DependencyObject element) => (CornerRadius)element.GetValue(TextFieldCornerRadiusProperty);

    /// <summary>
    /// Controls the corner radius of the bottom line of the surrounding box.
    /// </summary>
    public static readonly DependencyProperty UnderlineCornerRadiusProperty = DependencyProperty.RegisterAttached(
        "UnderlineCornerRadius", typeof(CornerRadius), typeof(TextFieldAssist), new PropertyMetadata(new CornerRadius(0.0)));

    public static void SetUnderlineCornerRadius(DependencyObject element, CornerRadius value) => element.SetValue(UnderlineCornerRadiusProperty, value);

    public static CornerRadius GetUnderlineCornerRadius(DependencyObject element) => (CornerRadius)element.GetValue(UnderlineCornerRadiusProperty);

    /// <summary>
    /// Controls the highlighting style of a text box.
    /// </summary>
    public static readonly DependencyProperty NewSpecHighlightingEnabledProperty = DependencyProperty.RegisterAttached(
        "NewSpecHighlightingEnabled", typeof(bool), typeof(TextFieldAssist), new PropertyMetadata(false));

    public static void SetNewSpecHighlightingEnabled(DependencyObject element, bool value) => element.SetValue(NewSpecHighlightingEnabledProperty, value);

    public static bool GetNewSpecHighlightingEnabled(DependencyObject element) => (bool)element.GetValue(NewSpecHighlightingEnabledProperty);

    /// <summary>
    /// Enables a ripple effect on focusing the text box.
    /// </summary>
    public static readonly DependencyProperty RippleOnFocusEnabledProperty = DependencyProperty.RegisterAttached(
        "RippleOnFocusEnabled", typeof(bool), typeof(TextFieldAssist), new PropertyMetadata(false));

    public static void SetRippleOnFocusEnabled(DependencyObject element, bool value) => element.SetValue(RippleOnFocusEnabledProperty, value);

    public static bool GetRippleOnFocusEnabled(DependencyObject element) => (bool)element.GetValue(RippleOnFocusEnabledProperty);

    /// <summary>
    /// Automatically inserts spelling suggestions into the text box context menu.
    /// </summary>
    public static readonly DependencyProperty IncludeSpellingSuggestionsProperty = DependencyProperty.RegisterAttached(
        "IncludeSpellingSuggestions", typeof(bool), typeof(TextFieldAssist), new PropertyMetadata(default(bool), IncludeSpellingSuggestionsChanged));

    public static void SetIncludeSpellingSuggestions(TextBoxBase element, bool value) => element.SetValue(IncludeSpellingSuggestionsProperty, value);

    public static bool GetIncludeSpellingSuggestions(TextBoxBase element) => (bool)element.GetValue(IncludeSpellingSuggestionsProperty);

    /// <summary>
    /// Allow triple click to select all text in a TextBox.
    /// </summary>
    public static readonly DependencyProperty SelectAllOnTripleClickProperty =
        DependencyProperty.RegisterAttached(
            "SelectAllOnTripleClick",
            typeof(bool),
            typeof(TextFieldAssist),
            new PropertyMetadata(false, OnSelectAllOnTripleClickChanged));

    public static bool GetSelectAllOnTripleClick(TextBoxBase obj) =>
        (bool)obj.GetValue(SelectAllOnTripleClickProperty);

    public static void SetSelectAllOnTripleClick(TextBoxBase obj, bool value) =>
        obj.SetValue(SelectAllOnTripleClickProperty, value);

    private static void OnSelectAllOnTripleClickChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is TextBoxBase textBox)
        {
            if ((bool)e.NewValue)
                textBox.PreviewMouseLeftButtonDown += TextBox_PreviewMouseLeftButtonDown;
            else
                textBox.PreviewMouseLeftButtonDown -= TextBox_PreviewMouseLeftButtonDown;
        }

        static void TextBox_PreviewMouseLeftButtonDown(
            object sender,
            MouseButtonEventArgs e)
        {
            if (e.ClickCount == 3 && sender is TextBoxBase textBox)
            {
                textBox.SelectAll();
                e.Handled = true;
            }
        }
    }

    /// <summary>
    /// Selects all text in a TextBox when it receives keyboard focus, so typing replaces the current text.
    /// Can also be set on controls whose template forwards it to an inner TextBox, such as <see cref="UpDownBase"/>.
    /// </summary>
    public static readonly DependencyProperty SelectAllOnFocusProperty =
        DependencyProperty.RegisterAttached(
            "SelectAllOnFocus",
            typeof(bool),
            typeof(TextFieldAssist),
            new PropertyMetadata(false, OnSelectAllOnFocusChanged));

    public static bool GetSelectAllOnFocus(DependencyObject obj) =>
        (bool)obj.GetValue(SelectAllOnFocusProperty);

    public static void SetSelectAllOnFocus(DependencyObject obj, bool value) =>
        obj.SetValue(SelectAllOnFocusProperty, value);

    private static void OnSelectAllOnFocusChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is TextBoxBase textBox)
        {
            textBox.GotKeyboardFocus -= TextBox_GotKeyboardFocus;
            textBox.PreviewMouseLeftButtonDown -= TextBox_PreviewMouseLeftButtonDown;
            if ((bool)e.NewValue)
            {
                textBox.GotKeyboardFocus += TextBox_GotKeyboardFocus;
                textBox.PreviewMouseLeftButtonDown += TextBox_PreviewMouseLeftButtonDown;
            }
        }

        static void TextBox_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (sender is TextBoxBase textBox)
            {
                textBox.SelectAll();
            }
        }

        static void TextBox_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Without this, the mouse-up that follows the click moves the caret and clears the selection made on focus.
            // Only clicks in the text area are intercepted, so buttons in the template (clear button, NumericUpDown
            // step buttons in TrailingContent, etc.) still receive their first click.
            if (sender is TextBoxBase { IsKeyboardFocusWithin: false } textBox
                && IsInTextArea(textBox, e.OriginalSource as DependencyObject))
            {
                textBox.Focus();
                e.Handled = true;
            }
        }

        static bool IsInTextArea(TextBoxBase textBox, DependencyObject? source)
        {
            if (textBox.Template?.FindName("PART_ContentHost", textBox) is not DependencyObject contentHost)
            {
                return false;
            }
            for (DependencyObject? current = source; current is not null && current != textBox; current = GetParent(current))
            {
                if (current == contentHost)
                {
                    return true;
                }
            }
            return false;
        }

        static DependencyObject? GetParent(DependencyObject element)
            => element is Visual or System.Windows.Media.Media3D.Visual3D
                ? VisualTreeHelper.GetParent(element)
                : LogicalTreeHelper.GetParent(element);
    }

    /// <summary>
    /// SuffixText dependency property
    /// </summary>
    public static readonly DependencyProperty SuffixTextProperty = DependencyProperty.RegisterAttached(
        "SuffixText", typeof(string), typeof(TextFieldAssist), new PropertyMetadata(default(string?)));

    public static void SetSuffixText(DependencyObject element, string? value)
        => element.SetValue(SuffixTextProperty, value);

    public static string? GetSuffixText(DependencyObject element)
        => (string?)element.GetValue(SuffixTextProperty);

    /// <summary>
    /// SuffixTextVisibility dependency property. Controls when a suffix should be visible.
    /// </summary>
    public static readonly DependencyProperty SuffixTextVisibilityProperty = DependencyProperty.RegisterAttached(
        "SuffixTextVisibility", typeof(PrefixSuffixVisibility), typeof(TextFieldAssist), new PropertyMetadata(PrefixSuffixVisibility.WhenFocusedOrNonEmpty));

    public static void SetSuffixTextVisibility(DependencyObject element, PrefixSuffixVisibility value)
        => element.SetValue(SuffixTextVisibilityProperty, value);

    public static PrefixSuffixVisibility GetSuffixTextVisibility(DependencyObject element)
        => (PrefixSuffixVisibility)element.GetValue(SuffixTextVisibilityProperty);

    /// <summary>
    /// SuffixTextHintBehavior dependency property. Controls how a floating hint aligns with respect to the text and suffix.
    /// </summary>
    public static readonly DependencyProperty SuffixTextHintBehaviorProperty = DependencyProperty.RegisterAttached(
        "SuffixTextHintBehavior", typeof(PrefixSuffixHintBehavior), typeof(TextFieldAssist), new PropertyMetadata(PrefixSuffixHintBehavior.AlignWithPrefixSuffix));

    public static void SetSuffixTextHintBehavior(DependencyObject element, PrefixSuffixHintBehavior value)
        => element.SetValue(SuffixTextHintBehaviorProperty, value);

    public static PrefixSuffixHintBehavior GetSuffixTextHintBehavior(DependencyObject element)
        => (PrefixSuffixHintBehavior)element.GetValue(SuffixTextHintBehaviorProperty);

    /// <summary>
    /// PrefixText dependency property
    /// </summary>
    public static readonly DependencyProperty PrefixTextProperty = DependencyProperty.RegisterAttached(
        "PrefixText", typeof(string), typeof(TextFieldAssist), new PropertyMetadata(default(string?)));

    public static void SetPrefixText(DependencyObject element, string? value)
        => element.SetValue(PrefixTextProperty, value);

    public static string? GetPrefixText(DependencyObject element)
        => (string?)element.GetValue(PrefixTextProperty);

    /// <summary>
    /// PrefixTextVisibility dependency property. Controls when a prefix should be visible.
    /// </summary>
    public static readonly DependencyProperty PrefixTextVisibilityProperty = DependencyProperty.RegisterAttached(
        "PrefixTextVisibility", typeof(PrefixSuffixVisibility), typeof(TextFieldAssist), new PropertyMetadata(PrefixSuffixVisibility.WhenFocusedOrNonEmpty));

    public static void SetPrefixTextVisibility(DependencyObject element, PrefixSuffixVisibility value)
        => element.SetValue(PrefixTextVisibilityProperty, value);

    public static PrefixSuffixVisibility GetPrefixTextVisibility(DependencyObject element)
        => (PrefixSuffixVisibility)element.GetValue(PrefixTextVisibilityProperty);

    /// <summary>
    /// PrefixTextHintBehavior dependency property. Controls how a floating hint aligns with respect to the text and prefix.
    /// </summary>
    public static readonly DependencyProperty PrefixTextHintBehaviorProperty = DependencyProperty.RegisterAttached(
        "PrefixTextHintBehavior", typeof(PrefixSuffixHintBehavior), typeof(TextFieldAssist), new PropertyMetadata(PrefixSuffixHintBehavior.AlignWithPrefixSuffix));

    public static void SetPrefixTextHintBehavior(DependencyObject element, PrefixSuffixHintBehavior value)
        => element.SetValue(PrefixTextHintBehaviorProperty, value);

    public static PrefixSuffixHintBehavior GetPrefixTextHintBehavior(DependencyObject element)
        => (PrefixSuffixHintBehavior)element.GetValue(PrefixTextHintBehaviorProperty);

    /// <summary>
    /// Controls the visibility of the clear button.
    /// </summary>
    public static readonly DependencyProperty HasClearButtonProperty = DependencyProperty.RegisterAttached(
        "HasClearButton", typeof(bool), typeof(TextFieldAssist), new PropertyMetadata(false));

    public static void SetHasClearButton(DependencyObject element, bool value)
        => element.SetValue(HasClearButtonProperty, value);

    public static bool GetHasClearButton(DependencyObject element)
        => (bool)element.GetValue(HasClearButtonProperty);

    /// <summary>
    /// Controls the size of the clear button.
    /// </summary>
    public static readonly DependencyProperty ClearButtonSizeProperty = DependencyProperty.RegisterAttached(
        "ClearButtonSize", typeof(double), typeof(TextFieldAssist), new PropertyMetadata(16.0d));

    public static void SetClearButtonSize(DependencyObject element, double value)
        => element.SetValue(ClearButtonSizeProperty, value);

    public static double GetClearButtonSize(DependencyObject element)
        => (double)element.GetValue(ClearButtonSizeProperty);

    /// <summary>
    /// Controls visibility of the leading icon
    /// </summary>
    public static readonly DependencyProperty HasLeadingIconProperty = DependencyProperty.RegisterAttached(
        "HasLeadingIcon", typeof(bool), typeof(TextFieldAssist), new PropertyMetadata(default(bool)));

    public static void SetHasLeadingIcon(DependencyObject element, bool value)
        => element.SetValue(HasLeadingIconProperty, value);

    public static bool GetHasLeadingIcon(DependencyObject element)
        => (bool)element.GetValue(HasLeadingIconProperty);

    /// <summary>
    /// Controls the leading icon
    /// </summary>
    public static readonly DependencyProperty LeadingIconProperty = DependencyProperty.RegisterAttached(
        "LeadingIcon", typeof(PackIconKind), typeof(TextFieldAssist), new PropertyMetadata());

    public static void SetLeadingIcon(DependencyObject element, PackIconKind value)
        => element.SetValue(LeadingIconProperty, value);

    public static PackIconKind GetLeadingIcon(DependencyObject element)
        => (PackIconKind)element.GetValue(LeadingIconProperty);

    /// <summary>
    /// Controls the size of the leading icon
    /// </summary>
    public static readonly DependencyProperty LeadingIconSizeProperty = DependencyProperty.RegisterAttached(
        "LeadingIconSize", typeof(double), typeof(TextFieldAssist), new PropertyMetadata(20.0));

    public static void SetLeadingIconSize(DependencyObject element, double value)
        => element.SetValue(LeadingIconSizeProperty, value);

    public static double GetLeadingIconSize(DependencyObject element)
        => (double)element.GetValue(LeadingIconSizeProperty);

    /// <summary>
    /// Controls visibility of the trailing icon
    /// </summary>
    public static readonly DependencyProperty HasTrailingIconProperty = DependencyProperty.RegisterAttached(
        "HasTrailingIcon", typeof(bool), typeof(TextFieldAssist), new PropertyMetadata(default(bool)));

    public static void SetHasTrailingIcon(DependencyObject element, bool value)
        => element.SetValue(HasTrailingIconProperty, value);

    public static bool GetHasTrailingIcon(DependencyObject element)
        => (bool)element.GetValue(HasTrailingIconProperty);

    /// <summary>
    /// Controls the trailing icon
    /// </summary>
    public static readonly DependencyProperty TrailingIconProperty = DependencyProperty.RegisterAttached(
        "TrailingIcon", typeof(PackIconKind), typeof(TextFieldAssist), new PropertyMetadata());

    public static void SetTrailingIcon(DependencyObject element, PackIconKind value)
        => element.SetValue(TrailingIconProperty, value);

    public static PackIconKind GetTrailingIcon(DependencyObject element)
        => (PackIconKind)element.GetValue(TrailingIconProperty);

    /// <summary>
    /// Controls the size of the trailing icon
    /// </summary>
    public static readonly DependencyProperty TrailingIconSizeProperty = DependencyProperty.RegisterAttached(
        "TrailingIconSize", typeof(double), typeof(TextFieldAssist), new PropertyMetadata(20.0));

    public static void SetTrailingIconSize(DependencyObject element, double value)
        => element.SetValue(TrailingIconSizeProperty, value);

    public static double GetTrailingIconSize(DependencyObject element)
        => (double)element.GetValue(TrailingIconSizeProperty);

    /// <summary>
    /// Controls the vertical alignment of the leading-, trailing-, and clear button icons
    /// </summary>
    public static readonly DependencyProperty IconVerticalAlignmentProperty = DependencyProperty.RegisterAttached(
        "IconVerticalAlignment", typeof(VerticalAlignment), typeof(TextFieldAssist), new PropertyMetadata(VerticalAlignment.Center));

    public static void SetIconVerticalAlignment(DependencyObject element, VerticalAlignment value)
        => element.SetValue(IconVerticalAlignmentProperty, value);

    public static VerticalAlignment GetIconVerticalAlignment(DependencyObject element)
        => (VerticalAlignment)element.GetValue(IconVerticalAlignmentProperty);

    public static Style GetCharacterCounterStyle(DependencyObject obj) => (Style)obj.GetValue(CharacterCounterStyleProperty);

    public static void SetCharacterCounterStyle(DependencyObject obj, Style value) => obj.SetValue(CharacterCounterStyleProperty, value);

    public static readonly DependencyProperty CharacterCounterStyleProperty =
        DependencyProperty.RegisterAttached("CharacterCounterStyle", typeof(Style), typeof(TextFieldAssist), new PropertyMetadata(null));

    public static Visibility GetCharacterCounterVisibility(DependencyObject obj)
        => (Visibility)obj.GetValue(CharacterCounterVisibilityProperty);

    public static void SetCharacterCounterVisibility(DependencyObject obj, Visibility value)
        => obj.SetValue(CharacterCounterVisibilityProperty, value);

    public static readonly DependencyProperty CharacterCounterVisibilityProperty =
        DependencyProperty.RegisterAttached("CharacterCounterVisibility", typeof(Visibility), typeof(TextFieldAssist),
            new PropertyMetadata(Visibility.Collapsed, CharacterCounterVisibilityChanged));

    private static void CharacterCounterVisibilityChanged(DependencyObject element, DependencyPropertyChangedEventArgs e)
    {
        if (element is PasswordBox passwordBox)
        {
            passwordBox.PasswordChanged -= PasswordBoxOnPasswordChanged;
            if (Equals(Visibility.Visible, e.NewValue))
            {
                SetPasswordBoxCharacterCount(passwordBox, passwordBox.SecurePassword.Length);
                passwordBox.PasswordChanged += PasswordBoxOnPasswordChanged;
            }
        }
    }

    private static void PasswordBoxOnPasswordChanged(object sender, RoutedEventArgs e)
    {
        PasswordBox passwordBox = (PasswordBox)sender;
        SetPasswordBoxCharacterCount(passwordBox, passwordBox.SecurePassword.Length);
    }

    internal static readonly DependencyProperty PasswordBoxCharacterCountProperty = DependencyProperty.RegisterAttached(
        "PasswordBoxCharacterCount", typeof(int), typeof(TextFieldAssist), new PropertyMetadata(default(int)));
    internal static void SetPasswordBoxCharacterCount(DependencyObject element, int value)
        => element.SetValue(PasswordBoxCharacterCountProperty, value);
    internal static int GetPasswordBoxCharacterCount(DependencyObject element)
        => (int)element.GetValue(PasswordBoxCharacterCountProperty);

    public static readonly DependencyProperty OutlinedBorderActiveThicknessProperty = DependencyProperty.RegisterAttached(
        "OutlinedBorderActiveThickness", typeof(Thickness), typeof(TextFieldAssist), new FrameworkPropertyMetadata(Constants.DefaultOutlinedBorderActiveThickness, FrameworkPropertyMetadataOptions.Inherits));
    public static void SetOutlinedBorderActiveThickness(DependencyObject element, Thickness value)
        => element.SetValue(OutlinedBorderActiveThicknessProperty, value);
    public static Thickness GetOutlinedBorderActiveThickness(DependencyObject element)
        => (Thickness)element.GetValue(OutlinedBorderActiveThicknessProperty);

    public static readonly DependencyProperty TextBoxLineCountProperty = DependencyProperty.RegisterAttached(
        "TextBoxLineCount", typeof(int), typeof(TextFieldAssist), new PropertyMetadata(0));
    public static void SetTextBoxLineCount(DependencyObject element, int value)
        => element.SetValue(TextBoxLineCountProperty, value);
    public static int GetTextBoxLineCount(DependencyObject element)
        => (int)element.GetValue(TextBoxLineCountProperty);

    public static readonly DependencyProperty TextBoxIsMultiLineProperty = DependencyProperty.RegisterAttached(
        "TextBoxIsMultiLine", typeof(bool), typeof(TextFieldAssist), new PropertyMetadata(false));
    public static void SetTextBoxIsMultiLine(DependencyObject element, bool value)
        => element.SetValue(TextBoxIsMultiLineProperty, value);
    public static bool GetTextBoxIsMultiLine(DependencyObject element)
        => (bool)element.GetValue(TextBoxIsMultiLineProperty);

    internal static DependencyObject? GetTrailingContent(DependencyObject obj)
        => (DependencyObject?)obj.GetValue(TrailingContentProperty);

    internal static void SetTrailingContent(DependencyObject obj, DependencyObject? value) => obj.SetValue(TrailingContentProperty, value);

    internal static readonly DependencyProperty TrailingContentProperty =
        DependencyProperty.RegisterAttached("TrailingContent", typeof(DependencyObject), typeof(TextFieldAssist), new PropertyMetadata(null));

    #region Methods

    private static void IncludeSpellingSuggestionsChanged(DependencyObject element, DependencyPropertyChangedEventArgs e)
    {
        if (element is TextBoxBase textBox)
        {
            if ((bool)e.NewValue)
            {
                textBox.ContextMenuOpening += TextBoxOnContextMenuOpening;
                textBox.ContextMenuClosing += TextBoxOnContextMenuClosing;
            }
            else
            {
                textBox.ContextMenuOpening -= TextBoxOnContextMenuOpening;
                textBox.ContextMenuClosing -= TextBoxOnContextMenuClosing;
            }
        }
    }

    private static void TextBoxOnContextMenuOpening(object sender, ContextMenuEventArgs e)
    {
        var textBoxBase = sender as TextBoxBase;

        ContextMenu? contextMenu = textBoxBase?.ContextMenu;
        if (contextMenu is null) return;

        RemoveSpellingSuggestions(contextMenu);

        if (!SpellCheck.GetIsEnabled(textBoxBase)) return;

        SpellingError? spellingError = GetSpellingError(textBoxBase);
        if (spellingError != null)
        {
            Style? spellingSuggestionStyle =
                contextMenu.TryFindResource(Spelling.SuggestionMenuItemStyleKey) as Style;

            int insertionIndex = 0;
            bool hasSuggestion = false;
            foreach (string suggestion in spellingError.Suggestions)
            {
                hasSuggestion = true;
                var menuItem = new MenuItem
                {
                    CommandTarget = textBoxBase,
                    Command = EditingCommands.CorrectSpellingError,
                    CommandParameter = suggestion,
                    Style = spellingSuggestionStyle,
                    Tag = typeof(Spelling)
                };
                contextMenu.Items.Insert(insertionIndex++, menuItem);
            }
            if (!hasSuggestion)
            {
                contextMenu.Items.Insert(insertionIndex++, new MenuItem
                {
                    Style = contextMenu.TryFindResource(Spelling.NoSuggestionsMenuItemStyleKey) as Style,
                    Tag = typeof(Spelling)
                });
            }

            contextMenu.Items.Insert(insertionIndex++, new Separator
            {
                Style = contextMenu.TryFindResource(Spelling.SeparatorStyleKey) as Style,
                Tag = typeof(Spelling)
            });

            contextMenu.Items.Insert(insertionIndex++, new MenuItem
            {
                Command = EditingCommands.IgnoreSpellingError,
                CommandTarget = textBoxBase,
                Style = contextMenu.TryFindResource(Spelling.IgnoreAllMenuItemStyleKey) as Style,
                Tag = typeof(Spelling)
            });

            contextMenu.Items.Insert(insertionIndex, new Separator
            {
                Style = contextMenu.TryFindResource(Spelling.SeparatorStyleKey) as Style,
                Tag = typeof(Spelling)
            });
        }
    }

    private static SpellingError? GetSpellingError(TextBoxBase? textBoxBase)
    {
        if (textBoxBase is TextBox textBox)
        {
            return textBox.GetSpellingError(textBox.CaretIndex);
        }

        if (textBoxBase is RichTextBox richTextBox)
        {
            return richTextBox.GetSpellingError(richTextBox.CaretPosition);
        }
        return null;
    }

    private static void TextBoxOnContextMenuClosing(object sender, ContextMenuEventArgs e)
    {
        var contextMenu = (sender as TextBoxBase)?.ContextMenu;
        if (contextMenu != null)
        {
            RemoveSpellingSuggestions(contextMenu);
        }
    }

    private static void RemoveSpellingSuggestions(ContextMenu menu)
    {
        foreach (FrameworkElement item in
            (from item in menu.Items.OfType<FrameworkElement>()
             where ReferenceEquals(item.Tag, typeof(Spelling))
             select item).ToList())
        {
            menu.Items.Remove(item);
        }
    }

    /// <summary>
    /// Applies the text box view margin.
    /// </summary>
    /// <param name="textBox">The text box.</param>
    /// <param name="margin">The margin.</param>
    private static void ApplyTextBoxViewMargin(Control textBox, Thickness margin)
    {
        if (margin.Equals(new Thickness(double.NegativeInfinity))
            || textBox.Template is null)
        {
            return;
        }

        if (textBox is ComboBox
            && textBox.Template.FindName("PART_EditableTextBox", textBox) is TextBox editableTextBox)
        {
            textBox = editableTextBox;
            if (textBox.Template is null) return;
            textBox.ApplyTemplate();
        }

        if (textBox.Template.FindName("PART_ContentHost", textBox) is ScrollViewer scrollViewer
            && scrollViewer.Content is FrameworkElement frameworkElement)
        {
            frameworkElement.Margin = margin;
        }
    }

    /// <summary>
    /// The text box view margin property changed callback.
    /// </summary>
    /// <param name="dependencyObject">The dependency object.</param>
    /// <param name="dependencyPropertyChangedEventArgs">The dependency property changed event args.</param>
    private static void TextBoxViewMarginPropertyChangedCallback(
        DependencyObject dependencyObject,
        DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
    {
        if (dependencyObject is not Control box)
        {
            return;
        }

        if (box.IsLoaded)
        {
            ApplyTextBoxViewMargin(box, (Thickness)dependencyPropertyChangedEventArgs.NewValue);
        }

        box.Loaded += (sender, args) =>
        {
            var textBox = (Control)sender;
            ApplyTextBoxViewMargin(textBox, GetTextBoxViewMargin(textBox));
        };
    }

    private static void ApplyTextBoxViewVerticalAlignment(Control textBox, VerticalAlignment alignment)
    {
        if (textBox.Template is null)
        {
            return;
        }

        if (textBox is ComboBox
            && textBox.Template.FindName("PART_EditableTextBox", textBox) is TextBox editableTextBox)
        {
            textBox = editableTextBox;
            if (textBox.Template is null) return;
            textBox.ApplyTemplate();
        }

        if (textBox.Template.FindName("PART_ContentHost", textBox) is ScrollViewer scrollViewer
            && scrollViewer.Content is FrameworkElement frameworkElement)
        {
            frameworkElement.VerticalAlignment = alignment;
        }
    }

    private static void TextBoxViewVerticalAlignmentChangedCallback(DependencyObject dependencyObject,
        DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
    {
        if (dependencyObject is not Control box)
        {
            return;
        }

        if (box.IsLoaded)
        {
            ApplyTextBoxViewVerticalAlignment(box, (VerticalAlignment)dependencyPropertyChangedEventArgs.NewValue);
        }

        box.Loaded += (sender, args) =>
        {
            var textBox = (Control)sender;
            ApplyTextBoxViewVerticalAlignment(textBox, GetTextBoxViewVerticalAlignment(textBox));
        };
    }

    #endregion
}
