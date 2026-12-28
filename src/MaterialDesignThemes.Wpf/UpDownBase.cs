using System.ComponentModel;
using System.Globalization;

namespace MaterialDesignThemes.Wpf;

using System.Diagnostics.CodeAnalysis;


#if NET8_0_OR_GREATER
using System.Numerics;
public class UpDownBase<T> : UpDownBase
    where T : INumber<T>, IMinMaxValue<T>
{
    private static readonly Type SelfType = typeof(UpDownBase<T>);

    private static UpDownBase<T> ToUpDownBase(DependencyObject dependencyObject) => (UpDownBase<T>)dependencyObject;

    private static T MinValue => T.MinValue;
    private static T MaxValue => T.MaxValue;
    private static T One => T.One;
    private static T Max(T value1, T value2) => T.Max(value1, value2);
    private static T Clamp(T value, T min, T max) => T.Clamp(value, min, max);
    private static T Add(T value1, T value2) => value1 + value2;
    private static T Subtract(T value1, T value2) => value1 - value2;
    private static bool TryParse(string text, NumberStyles? numberStyles, IFormatProvider? formatProvider, [MaybeNullWhen(false)] out T value)
        => numberStyles is { } styles
            ? T.TryParse(text, styles, formatProvider, out value)
            : T.TryParse(text, formatProvider, out value);
    private static int Compare(T value1, T value2) => value1.CompareTo(value2);
#else
public class UpDownBase<T, TArithmetic> : UpDownBase
    where TArithmetic : IArithmetic<T>, new()
{
    private static readonly Type SelfType = typeof(UpDownBase<T, TArithmetic>);
    private static readonly TArithmetic _arithmetic = new();

    private static UpDownBase<T, TArithmetic> ToUpDownBase(DependencyObject dependencyObject) => (UpDownBase<T, TArithmetic>)dependencyObject;

    private static T MinValue => _arithmetic.MinValue();
    private static T MaxValue => _arithmetic.MaxValue();
    private static T One => _arithmetic.One();
    private static T Max(T value1, T value2) => _arithmetic.Max(value1, value2);
    private static T Clamp(T value, T min, T max) => _arithmetic.Max(_arithmetic.Min(value, max), min);
    private static T Add(T value1, T value2) => _arithmetic.Add(value1, value2);
    private static T Subtract(T value1, T value2) => _arithmetic.Subtract(value1, value2);
    private static bool TryParse(string text, NumberStyles? numberStyles, IFormatProvider? formatProvider, [NotNullWhen(true)] out T value)
    {
        if (numberStyles is not { } styles)
        {
            return _arithmetic.TryParse(text, formatProvider, out value);
        }

        object? result = Type.GetTypeCode(typeof(T)) switch
        {
            TypeCode.Byte => byte.TryParse(text, styles, formatProvider, out var v) ? v : null,
            TypeCode.Int32 => int.TryParse(text, styles, formatProvider, out var v) ? v : null,
            TypeCode.Int64 => long.TryParse(text, styles, formatProvider, out var v) ? v : null,
            _ => null
        };
        if (result is T parsed)
        {
            value = parsed;
            return true;
        }
        value = default!;
        return false;
    }

    private static int Compare(T value1, T value2) => _arithmetic.Compare(value1, value2);
#endif

    private bool _isTextChanging;
    private bool _isSettingTextFromValue;

    #region DependencyProperties

    #region DependencyProperty : MinimumProperty

    public virtual T Minimum
    {
        get => (T)GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }
    public static readonly DependencyProperty MinimumProperty =
        DependencyProperty.Register(nameof(Minimum), typeof(T), SelfType, new PropertyMetadata(MinValue, OnMinimumChanged));

    private static void OnMinimumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var ctrl = ToUpDownBase(d);
        ctrl.CoerceValue(MaximumProperty);
        ctrl.CoerceValue(ValueProperty);
    }

    #endregion DependencyProperty : MinimumProperty

    #region DependencyProperty : MaximumProperty

    public T Maximum
    {
        get => (T)GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    public static readonly DependencyProperty MaximumProperty =
        DependencyProperty.Register(nameof(Maximum), typeof(T), SelfType, new PropertyMetadata(MaxValue, OnMaximumChanged, CoerceMaximum));

    private static void OnMaximumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var upDownBase = ToUpDownBase(d);
        upDownBase.CoerceValue(ValueProperty);
    }

    private static object? CoerceMaximum(DependencyObject d, object? value)
    {
        if (value is T numericValue)
        {
            var upDownBase = ToUpDownBase(d);
            return Max(upDownBase.Minimum, numericValue);
        }
        return value;
    }

    #endregion DependencyProperty : MaximumProperty

    #region DependencyProperty : ValueProperty
    public T Value
    {
        get => (T)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(nameof(Value), typeof(T), SelfType, new FrameworkPropertyMetadata(default(T), FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnNumericValueChanged, CoerceNumericValue));

    private static void OnNumericValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var upDownBase = ToUpDownBase(d);
        var args = new RoutedPropertyChangedEventArgs<T>((T)e.OldValue, (T)e.NewValue)
        {
            RoutedEvent = ValueChangedEvent
        };
        upDownBase.RaiseEvent(args);

        if (!upDownBase._isTextChanging && upDownBase._textBoxField is { } textBox)
        {
            upDownBase.SetTextFromValue(textBox, (T)e.NewValue);
        }

        upDownBase.UpdateDecreaseButtonEnabled();
        upDownBase.UpdateIncreaseButtonEnabled();
    }

    private void UpdateIncreaseButtonEnabled()
    {
        if (_increaseButton is { } increaseButton)
        {
            increaseButton.IsEnabled = Compare(Value, Maximum) < 0;
        }
    }

    private void UpdateDecreaseButtonEnabled()
    {
        if (_decreaseButton is { } decreaseButton)
        {
            decreaseButton.IsEnabled = Compare(Value, Minimum) > 0;
        }
    }

    private static object? CoerceNumericValue(DependencyObject d, object? value)
    {
        if (value is T numericValue)
        {
            var upDownBase = ToUpDownBase(d);
            numericValue = upDownBase.ClampValue(numericValue);
            return numericValue;
        }
        return value;
    }
    #endregion ValueProperty

    #region DependencyProperty : ValueStep
    /// <summary>
    /// The step of value for each increase or decrease
    /// </summary>
    public T ValueStep
    {
        get => (T)GetValue(ValueStepProperty);
        set => SetValue(ValueStepProperty, value);
    }

    public static readonly DependencyProperty ValueStepProperty =
        DependencyProperty.Register(nameof(ValueStep), typeof(T), SelfType, new PropertyMetadata(One));
    #endregion

    #region DependencyProperty : AllowChangeOnScroll

    public bool AllowChangeOnScroll
    {
        get => (bool)GetValue(AllowChangeOnScrollProperty);
        set => SetValue(AllowChangeOnScrollProperty, value);
    }

    public static readonly DependencyProperty AllowChangeOnScrollProperty =
        DependencyProperty.Register(nameof(AllowChangeOnScroll), typeof(bool), SelfType, new PropertyMetadata(false));

    #endregion

    #region DependencyProperty : IsHexadecimal

    /// <summary>
    /// Gets or sets whether the value is shown and typed as hexadecimal (for example <c>FF</c> for 255).
    /// Negative values are shown in two's complement. Only applies to <see cref="byte"/>, <see cref="int"/>
    /// (<see cref="NumericUpDown"/>) and <see cref="long"/> (<see cref="LongUpDown"/>) values; ignored for other types.
    /// </summary>
    public bool IsHexadecimal
    {
        get => (bool)GetValue(IsHexadecimalProperty);
        set => SetValue(IsHexadecimalProperty, value);
    }

    public static readonly DependencyProperty IsHexadecimalProperty =
        DependencyProperty.Register(nameof(IsHexadecimal), typeof(bool), SelfType, new PropertyMetadata(false, OnIsHexadecimalChanged));

    /// <summary>
    /// Gets or sets the minimum number of hexadecimal digits shown when <see cref="IsHexadecimal"/> is in effect,
    /// padding with leading zeros (for example <c>00FF</c> for 255 with 4 digits). Values that need more digits are
    /// never truncated. When <see langword="null"/> (the default), the fewest digits needed are shown.
    /// Typed text is padded when it is next reformatted, such as when the text area loses focus.
    /// </summary>
    public int? HexDigits
    {
        get => (int?)GetValue(HexDigitsProperty);
        set => SetValue(HexDigitsProperty, value);
    }

    // Capped at 99, the largest precision .NET Framework supports for the "X" format.
    public static readonly DependencyProperty HexDigitsProperty =
        DependencyProperty.Register(nameof(HexDigits), typeof(int?), SelfType,
            new PropertyMetadata(null, OnIsHexadecimalChanged),
            value => value is null or int and >= 0 and <= 99);

    private static void OnIsHexadecimalChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var upDownBase = ToUpDownBase(d);
        if (SupportsHexadecimal
            && (e.Property != HexDigitsProperty || upDownBase.UseHexadecimal)
            && upDownBase._textBoxField is { } textBox)
        {
            upDownBase.SetTextFromValue(textBox, upDownBase.Value);
        }
    }

    private static readonly bool SupportsHexadecimal = typeof(T) == typeof(byte) || typeof(T) == typeof(int) || typeof(T) == typeof(long);

    private bool UseHexadecimal => IsHexadecimal && SupportsHexadecimal;

    #endregion

    #region DependencyProperty : DecimalPlaces

    /// <summary>
    /// Gets or sets the number of decimal places shown in the text area, padding with trailing zeros as needed.
    /// Valid values are 0 through 29, inclusive.
    /// This only affects how the value is displayed; <see cref="Value"/> is never rounded.
    /// When <see langword="null"/> (the default), the value is shown without fixed formatting.
    /// Ignored for integer types such as <see cref="NumericUpDown"/> and <see cref="LongUpDown"/>.
    /// </summary>
    public int? DecimalPlaces
    {
        get => (int?)GetValue(DecimalPlacesProperty);
        set => SetValue(DecimalPlacesProperty, value);
    }

    public static readonly DependencyProperty DecimalPlacesProperty =
        DependencyProperty.Register(nameof(DecimalPlaces), typeof(int?), SelfType,
            new PropertyMetadata(null, OnDecimalPlacesChanged),
            value => value is null or int and >= 0 and <= 29);

    private static void OnDecimalPlacesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var upDownBase = ToUpDownBase(d);
        if (upDownBase._textBoxField is { } textBox)
        {
            upDownBase.SetTextFromValue(textBox, upDownBase.Value);
        }
    }

    // Integer types can't parse a fractional part back from the text ("12.00"), so DecimalPlaces only applies to
    // types that can hold one.
    private static readonly bool SupportsDecimalPlaces =
        typeof(T) == typeof(decimal) || typeof(T) == typeof(double) || typeof(T) == typeof(float);

    #endregion

    private string? FormatValue(T value)
    {
        if (value is IFormattable formattable)
        {
            if (UseHexadecimal)
            {
                return formattable.ToString($"X{HexDigits}", CultureInfo.InvariantCulture);
            }
            if (SupportsDecimalPlaces && DecimalPlaces is int decimalPlaces)
            {
                return formattable.ToString($"F{decimalPlaces}", CultureInfo.CurrentCulture);
            }
        }
        return Convert.ToString(value, CultureInfo.CurrentCulture);
    }

    private void SetTextFromValue(TextBox textBox, T value)
    {
        // The formatted text can be less precise than Value (see DecimalPlaces), so it must not be parsed back into Value.
        _isSettingTextFromValue = true;
        try
        {
            textBox.Text = FormatValue(value);
        }
        finally
        {
            _isSettingTextFromValue = false;
        }
    }

    #endregion DependencyProperties

    #region Event : ValueChangedEvent
    [Category("Behavior")]
    public static readonly RoutedEvent ValueChangedEvent = EventManager.RegisterRoutedEvent(nameof(ValueChanged), RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<T>), SelfType);

    public event RoutedPropertyChangedEventHandler<T> ValueChanged
    {
        add => AddHandler(ValueChangedEvent, value);
        remove => RemoveHandler(ValueChangedEvent, value);
    }
    #endregion Event : ValueChangedEvent

    public override void OnApplyTemplate()
    {
        if (_increaseButton != null)
        {
            _increaseButton.Click -= IncreaseButtonOnClick;
        }
        if (_decreaseButton != null)
        {
            _decreaseButton.Click -= DecreaseButtonOnClick;
        }
        if (_textBoxField != null)
        {
            _textBoxField.TextChanged -= OnTextBoxTextChanged;
            _textBoxField.LostFocus -= OnTextBoxLostFocus;
        }

        base.OnApplyTemplate();

        if (_increaseButton != null)
        {
            _increaseButton.Click += IncreaseButtonOnClick;
            UpdateIncreaseButtonEnabled();
        }

        if (_decreaseButton != null)
        {
            _decreaseButton.Click += DecreaseButtonOnClick;
            UpdateDecreaseButtonEnabled();
        }

        if (_textBoxField != null)
        {
            _textBoxField.TextChanged += OnTextBoxTextChanged;
            _textBoxField.LostFocus += OnTextBoxLostFocus;
            SetTextFromValue(_textBoxField, Value);
        }

    }

    private void OnTextBoxLostFocus(object sender, EventArgs e) => CommitValue();

    private void CommitValue()
    {
        if (_textBoxField is { } textBoxField)
        {
            SetTextFromValue(textBoxField, Value);
        }
    }

    private void OnTextBoxTextChanged(object sender, EventArgs e)
    {
        if (!_isSettingTextFromValue && _textBoxField is { } textBoxField)
        {
            NumberStyles? numberStyles = UseHexadecimal ? NumberStyles.HexNumber : null;
            CultureInfo culture = numberStyles.HasValue ? CultureInfo.InvariantCulture : CultureInfo.CurrentCulture;

            // Skip when the text just mirrors Value: writing it back would push a coerced value to a TwoWay binding source
            // and overwrite a pending source update (e.g. one raised from a background thread).
            if (TryParse(textBoxField.Text, numberStyles, culture, out T? value)
                && Compare(ClampValue(value), Value) != 0)
            {
                _isTextChanging = true;
                SetCurrentValue(ValueProperty, ClampValue(value));
                _isTextChanging = false;
            }
        }
    }

    private void IncreaseButtonOnClick(object sender, RoutedEventArgs e) => OnIncrease();

    private void DecreaseButtonOnClick(object sender, RoutedEventArgs e) => OnDecrease();

    private void OnIncrease() => SetCurrentValue(ValueProperty, Clamp(Add(Value, ValueStep), Minimum, Maximum));

    private void OnDecrease() => SetCurrentValue(ValueProperty, Clamp(Subtract(Value, ValueStep), Minimum, Maximum));

    private T ClampValue(T value)
        => Clamp(value, Minimum, Maximum);

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Up)
        {
            OnIncrease();
            e.Handled = true;
        }
        else if (e.Key == Key.Down)
        {
            OnDecrease();
            e.Handled = true;
        }
        else if (e.Key == Key.Enter && _textBoxField is { } textBox)
        {
            // Value already tracks the text as it is typed; Enter confirms it by replacing the text with the
            // (possibly coerced) value and selecting it so the next value can be typed straight away.
            // Not marked handled so a default button still receives the Enter key.
            CommitValue();
            textBox.SelectAll();
        }
        base.OnPreviewKeyDown(e);
    }

    protected override void OnPreviewMouseWheel(MouseWheelEventArgs e)
    {
        if (IsKeyboardFocusWithin && AllowChangeOnScroll)
        {
            if (e.Delta > 0)
            {
                OnIncrease();
            }
            else if (e.Delta < 0)
            {
                OnDecrease();
            }
            e.Handled = true;
        }
        base.OnPreviewMouseWheel(e);
    }
}

[TemplatePart(Name = IncreaseButtonPartName, Type = typeof(RepeatButton))]
[TemplatePart(Name = DecreaseButtonPartName, Type = typeof(RepeatButton))]
[TemplatePart(Name = TextBoxPartName, Type = typeof(TextBox))]
public class UpDownBase : Control
{
    public const string IncreaseButtonPartName = "PART_IncreaseButton";
    public const string DecreaseButtonPartName = "PART_DecreaseButton";
    public const string TextBoxPartName = "PART_TextBox";

    protected TextBox? _textBoxField;
    protected RepeatButton? _decreaseButton;
    protected RepeatButton? _increaseButton;

    static UpDownBase()
    {
        EventManager.RegisterClassHandler(typeof(UpDownBase), GotFocusEvent, new RoutedEventHandler(OnGotFocus));
    }

    // Based on work in MahApps
    // https://github.com/MahApps/MahApps.Metro/blob/f7ba30586e9670f07c2f7b6553d129a9e32fc673/src/MahApps.Metro/Controls/NumericUpDown.cs#L966
    private static void OnGotFocus(object sender, RoutedEventArgs e)
    {
        // When NumericUpDown gets logical focus, select the text inside us.
        // If we're an editable NumericUpDown, forward focus to the TextBox element
        if (!e.Handled)
        {
            var numericUpDown = (UpDownBase)sender;
            if (numericUpDown.Focusable && e.OriginalSource == numericUpDown)
            {
                // MoveFocus takes a TraversalRequest as its argument.
                var focusDirection = Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)
                    ? FocusNavigationDirection.Previous
                    : FocusNavigationDirection.Next;

                var request = new TraversalRequest(focusDirection);
                // Gets the element with keyboard focus.
                // And change the keyboard focus.
                if (Keyboard.FocusedElement is UIElement elementWithFocus)
                {
                    elementWithFocus.MoveFocus(request);
                }
                else
                {
                    numericUpDown.Focus();
                }

                e.Handled = true;
            }
        }
    }

    public override void OnApplyTemplate()
    {
        _increaseButton = GetTemplateChild(IncreaseButtonPartName) as RepeatButton;
        _decreaseButton = GetTemplateChild(DecreaseButtonPartName) as RepeatButton;
        _textBoxField = GetTemplateChild(TextBoxPartName) as TextBox;

        base.OnApplyTemplate();
    }

    public void SelectAll() => _textBoxField?.SelectAll();

    public object? IncreaseContent
    {
        get => GetValue(IncreaseContentProperty);
        set => SetValue(IncreaseContentProperty, value);
    }

    // Using a DependencyProperty as the backing store for IncreaseContent.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty IncreaseContentProperty =
        DependencyProperty.Register(nameof(IncreaseContent), typeof(object), typeof(UpDownBase), new PropertyMetadata(null));

    public object? DecreaseContent
    {
        get => GetValue(DecreaseContentProperty);
        set => SetValue(DecreaseContentProperty, value);
    }

    // Using a DependencyProperty as the backing store for DecreaseContent.  This enables animation, styling, binding, etc...
    public static readonly DependencyProperty DecreaseContentProperty =
        DependencyProperty.Register(nameof(DecreaseContent), typeof(object), typeof(UpDownBase), new PropertyMetadata(null));

}

#if !NET8_0_OR_GREATER
public interface IArithmetic<T>
{
    T Add(T value1, T value2);

    T Subtract(T value1, T value2);

    int Compare(T value1, T value2);

    T MinValue();

    T MaxValue();

    T One();

    T Max(T value1, T value2);

    T Min(T value1, T value2);

    bool TryParse(string text, IFormatProvider? formatProvider, [NotNullWhen(true)] out T value);
}
#endif
