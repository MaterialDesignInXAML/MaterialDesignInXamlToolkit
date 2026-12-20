using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using MaterialColorUtilities;
using MaterialDesignThemes.Wpf.Internal;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class TextFieldTests
{
    [Test]
    public async Task ReplacingLoadedRevealPasswordTemplatePreservesPassword()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var field = new PasswordBox { Style = (Style)styles["MaterialDesignOutlinedRevealPasswordBox"] };
        var window = new Window { Content = field, ShowActivated = false, ShowInTaskbar = false, Opacity = 0 };
        window.Resources.MergedDictionaries.Add(styles);
        window.Resources.SetTheme(Theme.Create(BaseTheme.Light, Colors.Indigo, Colors.Lime));
        try
        {
            window.Show();
            field.Password = "sample";
            PasswordBoxAssist.SetIsPasswordRevealed(field, true);
            window.UpdateLayout();
            var editor = (TextBox)field.Template.FindName("RevealPasswordTextBox", field);
            await Assert.That(editor.IsVisible).IsTrue();

            field.Style = (Style)styles["MaterialDesignOutlinedPasswordBox"];
            window.UpdateLayout();
            await Assert.That(editor.IsVisible).IsFalse();
            await Assert.That(field.Password).IsEqualTo("sample");
        }
        finally
        {
            window.Close();
        }
    }

    [Test]
    public async Task OutlinedHintLeavesLabelAndPaddingTransparent()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var field = new TextBox { Text = "0", Style = (Style)styles["MaterialDesignOutlinedTextBox"] };
        HintAssist.SetHint(field, "Budget");
        TransitionAssist.SetDisableTransitions(field, true);
        var surface = new Border { Background = Brushes.Teal, Child = field, Padding = new Thickness(20) };
        var window = new Window { Content = surface, Width = 300, Height = 140, ShowActivated = false, ShowInTaskbar = false, Opacity = 0 };
        window.Resources.MergedDictionaries.Add(styles);
        try
        {
            foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
            {
                window.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
                window.Show();
                window.Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
                window.UpdateLayout();
                var hint = (SmartHint)field.Template.FindName("Hint", field);
                var padding = (Grid)hint.Template.FindName("HintBackgroundGrid", hint);
                var label = (Border)field.Template.FindName("HintBackgroundBorder", field);
                await Assert.That(hint.IsHintInFloatingPosition).IsTrue();
                await Assert.That(padding.Background).IsNull();
                await Assert.That(((SolidColorBrush)label.Background).Color.A).IsEqualTo((byte)0);

                HintAssist.SetHintPaddingBrush(field, Brushes.Orange);
                HintAssist.SetBackground(field, Brushes.Purple);
                window.UpdateLayout();
                await Assert.That(padding.Background).IsSameReferenceAs(Brushes.Orange);
                await Assert.That(label.Background).IsSameReferenceAs(Brushes.Purple);
                field.ClearValue(HintAssist.HintPaddingBrushProperty);
                field.ClearValue(HintAssist.BackgroundProperty);
            }
        }
        finally
        {
            window.Close();
        }
    }

    [Test]
    [Arguments(BaseTheme.Light)]
    [Arguments(BaseTheme.Dark)]
    public async Task OpenListsKeepValidationVisibleOnTheOppositeSide(BaseTheme mode)
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var window = new Window
        {
            Width = 340, Height = 280, Left = 120, Top = 160,
            ShowActivated = false, ShowInTaskbar = false, Opacity = 0
        };
        window.Resources.MergedDictionaries.Add(styles);
        window.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));

        void Layout()
        {
            window.UpdateLayout();
            window.Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
        }

        try
        {
            window.Show();
            foreach (string variant in new[] { "Filled", "Outlined" })
            foreach (Control field in new Control[]
            {
                new ComboBox { Items = { "Workshop", "Talk" } },
                new AutoSuggestBox { Suggestions = new[] { "London", "Paris" } }
            })
            {
                field.Style = (Style)styles[$"MaterialDesign{variant}{field.GetType().Name}"];
                field.VerticalAlignment = VerticalAlignment.Top;
                ValidationAssist.SetUsePopup(field, true);
                window.Content = field;
                Layout();
                var binding = field.SetBinding(Control.TagProperty, new Binding(nameof(Window.Title)) { Source = window });
                Validation.MarkInvalid(binding, new ValidationError(new ExceptionValidationRule(), binding, "Required", null));
                Layout();
                var error = window.FindVisualChild<PopupEx>("ValidationPopup");
                await Assert.That(error.IsOpen).IsTrue();

                var list = (System.Windows.Controls.Primitives.Popup)field.Template.FindName(
                    field is ComboBox ? "PART_Popup" : "PART_AutoSuggestBoxPopup", field);
                void ShowList(bool open)
                {
                    if (field is ComboBox combo) combo.IsDropDownOpen = open;
                    else ((AutoSuggestBox)field).IsSuggestionOpen = open;
                    Layout();
                }

                if (field is ComboBox)
                {
                    // Opening the toggle can precede keyboard focus on the first item.
                    ValidationAssist.SetOnlyShowOnFocus(field, true);
                    Layout();
                    await Assert.That(error.IsOpen).IsFalse();
                }
                ShowList(true);
                await Assert.That(list.IsOpen).IsTrue();
                await Assert.That(error.IsOpen).IsTrue();
                var listRoot = (UIElement)PresentationSource.FromVisual(list.Child).RootVisual;
                var listTop = listRoot.PointToScreen(new Point()).Y;
                var errorBottom = error.Child.PointToScreen(new Point(0, error.Child.RenderSize.Height)).Y;
                await Assert.That(errorBottom).IsLessThan(listTop);
                await Assert.That(AutomationProperties.GetHelpText(field)).IsEqualTo("Required");
                ValidationAssist.SetOnlyShowOnFocus(field, false);
                ShowList(false);
                await Assert.That(error.IsOpen).IsTrue();
                await Assert.That(error.Placement).IsEqualTo(System.Windows.Controls.Primitives.PlacementMode.Bottom);

                list.Placement = System.Windows.Controls.Primitives.PlacementMode.Top;
                ShowList(true);
                await Assert.That(error.IsOpen).IsTrue();
                listRoot = (UIElement)PresentationSource.FromVisual(list.Child).RootVisual;
                var listBottom = listRoot.PointToScreen(new Point(0, listRoot.RenderSize.Height)).Y;
                await Assert.That(listBottom).IsLessThan(error.Child.PointToScreen(new Point()).Y);
                Validation.ClearInvalid(binding);
                ShowList(false);
                await Assert.That(Validation.GetHasError(field)).IsFalse();
                await Assert.That(error.Child.IsVisible).IsFalse();
                window.Content = null;
                Layout();
            }
        }
        finally
        {
            window.Close();
        }
    }

    [Test]
    [Arguments(BaseTheme.Light)]
    [Arguments(BaseTheme.Dark)]
    public async Task MultilineCounterAndErrorShareTheSupportingRow(BaseTheme mode)
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var field = new TextBox
        {
            Style = (Style)styles["MaterialDesignFilledTextBox"], MaxLength = 120,
            AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, Text = "Sample notes"
        };
        HintAssist.SetHint(field, "Notes");
        var card = new Card
        {
            Style = (Style)styles["MaterialDesignOutlinedCard"], Width = 300, Content = field, Padding = new Thickness(16)
        };
        card.Resources.MergedDictionaries.Add(styles);
        card.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
        var binding = field.SetBinding(Control.TagProperty, new Binding(nameof(Card.Name)) { Source = card });
        void Layout()
        {
            card.Measure(new Size(300, double.PositiveInfinity));
            card.Arrange(new Rect(card.DesiredSize));
            card.UpdateLayout();
        }

        Validation.MarkInvalid(binding, new ValidationError(new ExceptionValidationRule(), binding, "Enter at least 10 characters.", null));
        Layout();
        double errorHeight = card.ActualHeight;
        Validation.ClearInvalid(binding);
        Layout();
        var counter = (TextBlock)field.Template.FindName("CharacterCounterTextBlock", field);
        await Assert.That(counter.Text).IsEqualTo("12 / 120");
        await Assert.That(card.ActualHeight).IsEqualTo(errorHeight);
        double bottom = counter.TranslatePoint(new Point(0, counter.ActualHeight), card).Y;
        await Assert.That(card.ActualHeight - bottom).IsGreaterThanOrEqualTo(card.Padding.Bottom);
        field.MaxLength = 0;
        Layout();
        await Assert.That(card.ActualHeight).IsLessThan(errorHeight);
    }

    [Test]
    public async Task ValidationPopupTracksCardWhileScrolling()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var field = new TextBox { Style = (Style)styles["MaterialDesignOutlinedTextBox"] };
        ValidationAssist.SetUsePopup(field, true);
        var card = new Card { Padding = new Thickness(16), Content = field, Margin = new Thickness(12, 180, 12, 400) };
        var scroll = new ScrollViewer { Content = card, CanContentScroll = false, Height = 280 };
        var window = new Window
        {
            Content = scroll, Width = 420, Height = 360, Left = 60, Top = 60,
            ShowActivated = false, ShowInTaskbar = false, Opacity = 0, IsHitTestVisible = false
        };
        window.Resources.MergedDictionaries.Add(styles);
        window.Resources.SetTheme(Theme.Create(BaseTheme.Dark, Colors.Indigo, Colors.Lime));

        void Layout()
        {
            window.UpdateLayout();
            window.Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
        }

        try
        {
            window.Show();
            var binding = field.SetBinding(TextBox.TextProperty, new Binding(nameof(Card.Name)) { Source = card });
            Validation.MarkInvalid(binding, new ValidationError(new ExceptionValidationRule(), binding, "Required", null));
            Layout();
            var popup = window.FindVisualChild<PopupEx>("ValidationPopup");
            await Assert.That(popup.IsOpen).IsTrue();
            double PopupY() => popup.Child.PointToScreen(new Point()).Y;
            double FieldY() => field.PointToScreen(new Point()).Y;
            scroll.ScrollToVerticalOffset(80);
            Layout();
            double delta = PopupY() - FieldY();
            scroll.ScrollToVerticalOffset(125);
            Layout();
            await Assert.That(Math.Abs(PopupY() - FieldY() - delta)).IsLessThan(2d);
            scroll.ScrollToVerticalOffset(320);
            Layout();
            await Assert.That(popup.IsOpen).IsFalse();
            scroll.ScrollToTop();
            Layout();
            await Assert.That(popup.IsOpen).IsTrue();
            await Assert.That(PopupY()).IsLessThan(FieldY());

            ValidationAssist.SetPopupPlacement(field, System.Windows.Controls.Primitives.PlacementMode.Right);
            Layout();
            await Assert.That(popup.Placement).IsEqualTo(System.Windows.Controls.Primitives.PlacementMode.Right);
            Validation.ClearInvalid(binding);
            Layout();
            await Assert.That(popup.IsOpen).IsFalse();
        }
        finally
        {
            window.Close();
        }
    }

    [Test]
    public async Task FloatingLabelCutsOnlyTheTopStrokeAndRestoresItWhenCleared()
    {
        var label = new Grid
        {
            Width = 40, Height = 12,
            HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top,
            RenderTransform = new TranslateTransform(10, -6)
        };
        var outline = new FieldOutline
        {
            BorderThickness = new Thickness(2), BorderBrush = Brushes.Black, Child = label
        };

        byte[] Render()
        {
            outline.Measure(new Size(100, 40));
            outline.Arrange(new Rect(0, 0, 100, 40));
            outline.UpdateLayout();
            var bitmap = new RenderTargetBitmap(100, 40, 96, 96, PixelFormats.Pbgra32);
            bitmap.Render(outline);
            var pixels = new byte[100 * 40 * 4];
            bitmap.CopyPixels(pixels, 400, 0);
            return pixels;
        }

        FieldOutline.SetTarget(label, outline);
        var pixels = Render();
        static byte Alpha(byte[] data, int x, int y) => data[(100 * y + x) * 4 + 3];
        await Assert.That(Alpha(pixels, 5, 0)).IsEqualTo((byte)255);
        await Assert.That(Alpha(pixels, 30, 0)).IsEqualTo((byte)0);
        await Assert.That(Alpha(pixels, 60, 0)).IsEqualTo((byte)255);
        await Assert.That(Alpha(pixels, 30, 39)).IsEqualTo((byte)255);

        label.Width = 60;
        await Assert.That(Alpha(Render(), 60, 0)).IsEqualTo((byte)0);
        FieldOutline.SetTarget(label, null);
        await Assert.That(Alpha(Render(), 30, 0)).IsEqualTo((byte)255);
    }

    [Test]
    public async Task FieldsFollowThemeAndValidationChanges()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var panel = new StackPanel();
        panel.Resources.MergedDictionaries.Add(styles);
        var filled = new TextBox { Style = (Style)styles["MaterialDesignFilledTextBox"] };
        var outlined = new TextBox { Style = (Style)styles["MaterialDesignOutlinedTextBox"] };
        panel.Children.Add(filled);
        panel.Children.Add(outlined);
        var binding = outlined.SetBinding(TextBox.TextProperty, new Binding(nameof(TextBox.Text)) { Source = filled });
        var colors = new MaterialDynamicColors();
        var seed = Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo));

        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            panel.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
            var scheme = new SchemeTonalSpot(seed, mode == BaseTheme.Dark, 0);
            panel.Measure(new Size(500, 500));
            panel.Arrange(new Rect(panel.DesiredSize));
            await Assert.That(filled.ActualHeight).IsEqualTo(56d);
            await Assert.That(((SolidColorBrush)filled.Background).Color).IsEqualTo(colors.SurfaceContainerHighest.GetColor(scheme));
            await Assert.That(((SolidColorBrush)filled.Foreground).Color).IsEqualTo(colors.OnSurface.GetColor(scheme));
            await Assert.That(((SolidColorBrush)filled.BorderBrush).Color).IsEqualTo(colors.OnSurfaceVariant.GetColor(scheme));
            await Assert.That(((SolidColorBrush)outlined.CaretBrush).Color).IsEqualTo(colors.Primary.GetColor(scheme));
            var border = (Border)outlined.Template.FindName("OuterBorder", outlined);
            var helper = (TextBlock)outlined.Template.FindName("HelperTextTextBlock", outlined);
            var hint = (SmartHint)outlined.Template.FindName("Hint", outlined);
            Validation.MarkInvalid(binding, new ValidationError(new ExceptionValidationRule(), binding, "Required", null));
            await Assert.That(((SolidColorBrush)border.BorderBrush).Color).IsEqualTo(colors.Error.GetColor(scheme));
            await Assert.That(((SolidColorBrush)hint.Foreground).Color).IsEqualTo(colors.Error.GetColor(scheme));
            await Assert.That(TextFieldAssist.GetHasTrailingIcon(outlined)).IsTrue();
            await Assert.That(helper.Visibility).IsEqualTo(Visibility.Collapsed);
            Validation.ClearInvalid(binding);
            await Assert.That(helper.Visibility).IsEqualTo(Visibility.Visible);
            await Assert.That(TextFieldAssist.GetHasTrailingIcon(outlined)).IsFalse();
            await Assert.That(((SolidColorBrush)border.BorderBrush).Color).IsEqualTo(colors.Outline.GetColor(scheme));
            outlined.IsEnabled = false;
            var disabled = colors.OnSurface.GetColor(scheme);
            disabled.A = 31;
            await Assert.That(((SolidColorBrush)border.BorderBrush).Color).IsEqualTo(disabled);
            outlined.IsEnabled = true;
        }
    }

    [Test]
    public async Task ComboBoxHintTracksTheVisibleSelectionOrEditor()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var combo = new ComboBox { Style = (Style)styles["MaterialDesignFilledComboBox"] };
        combo.Resources.MergedDictionaries.Add(styles);
        combo.Resources.SetTheme(Theme.Create(BaseTheme.Light, Colors.Indigo, Colors.Lime));
        HintAssist.SetHint(combo, "Category");
        combo.Items.Add(new TextBlock { Text = "Selected", Height = 32 });
        combo.SelectedIndex = 0;

        foreach (bool editable in new[] { false, true, false })
        {
            combo.IsEditable = editable;
            combo.Measure(new Size(240, 100));
            combo.Arrange(new Rect(combo.DesiredSize));
            var hint = (SmartHint)combo.Template.FindName("Hint", combo);
            var target = hint.FloatingTarget!;
            await Assert.That(target.Visibility).IsEqualTo(Visibility.Visible);
            await Assert.That(target.Name).IsEqualTo(editable ? "PART_EditableTextBox" : "contentPresenter");
            await Assert.That(combo.ActualHeight).IsGreaterThanOrEqualTo(56d);
        }
    }

    [Test]
    public async Task NestedEditorsCenterValuesAndReserveSpaceForHints()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var numeric = new NumericUpDown { Style = (Style)styles["MaterialDesignFilledNumericUpDown"] };
        var date = new DatePicker { Style = (Style)styles["MaterialDesignFilledDatePicker"] };
        var time = new TimePicker { Style = (Style)styles["MaterialDesignFilledTimePicker"] };
        await Assert.That(numeric.Padding.Top).IsEqualTo(numeric.Padding.Bottom);
        foreach (Control field in new Control[] { numeric, date, time })
        {
            HintAssist.SetHint(field, "Value");
            await Assert.That(TextFieldAssist.GetTextBoxViewVerticalAlignment(field)).IsEqualTo(VerticalAlignment.Center);
            await Assert.That(field.Padding.Top).IsGreaterThan(field.Padding.Bottom);
        }
    }

    [Test]
    public async Task ValidationReplacesSupportingTextAndRestoresItWhenCleared()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var panel = new StackPanel();
        panel.Resources.MergedDictionaries.Add(styles);
        panel.Resources.SetTheme(Theme.Create(BaseTheme.Dark, Colors.Indigo, Colors.Lime));
        foreach (var field in new Control[]
        {
            new ComboBox { Style = (Style)styles["MaterialDesignFilledComboBox"] },
            new AutoSuggestBox { Style = (Style)styles["MaterialDesignOutlinedAutoSuggestBox"], MaxLength = 30 }
        })
        {
            panel.Children.Add(field);
            HintAssist.SetHelperText(field, "Choose a destination");
            var binding = field.SetBinding(Control.TagProperty, new Binding(nameof(Panel.Width)) { Source = panel });
            panel.Measure(new Size(300, 300));
            panel.Arrange(new Rect(panel.DesiredSize));
            var helper = (TextBlock)field.Template.FindName("HelperTextTextBlock", field);
            var hint = (SmartHint)field.Template.FindName("Hint", field);
            await Assert.That(helper.FontSize).IsEqualTo(12d);
            await Assert.That(helper.LineHeight).IsEqualTo(16d);
            await Assert.That(helper.LineStackingStrategy).IsEqualTo(LineStackingStrategy.BlockLineHeight);
            await Assert.That(ValidationAssist.GetFontSize(field)).IsEqualTo(12d);
            Validation.MarkInvalid(binding, new ValidationError(new ExceptionValidationRule(), binding, "Required", null));
            await Assert.That(helper.Visibility).IsEqualTo(Visibility.Collapsed);
            await Assert.That(((SolidColorBrush)hint.Foreground).Color).IsEqualTo(((SolidColorBrush)panel.FindResource("MaterialDesign3.Brush.Error")).Color);
            Validation.ClearInvalid(binding);
            await Assert.That(helper.Visibility).IsEqualTo(Visibility.Visible);
        }
    }

    [Test]
    public async Task MaterialDesign2KeepsItsFieldStyles()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml");
        var filled = new TextBox { Style = (Style)styles["MaterialDesignFilledTextBox"] };
        var outlined = new PasswordBox { Style = (Style)styles["MaterialDesignOutlinedPasswordBox"] };
        await Assert.That(filled.Padding).IsEqualTo(Constants.FilledTextBoxDefaultPadding);
        await Assert.That(outlined.Padding).IsEqualTo(Constants.OutlinedTextBoxDefaultPadding);
        await Assert.That(ValidationAssist.GetFontSize(filled)).IsEqualTo(10d);
        HintAssist.SetHelperText(filled, "Helper");
        filled.Measure(new Size(300, 100));
        var helper = (TextBlock)filled.Template.FindName("HelperTextTextBlock", filled);
        await Assert.That(helper.LineStackingStrategy).IsEqualTo(LineStackingStrategy.MaxHeight);
        var binding = filled.SetBinding(Control.TagProperty, new Binding(nameof(Control.Width)) { Source = outlined });
        Validation.MarkInvalid(binding, new ValidationError(new ExceptionValidationRule(), binding, "Required", null));
        await Assert.That(Validation.GetErrorTemplate(filled)).IsNotNull();
        await Assert.That(((TextBlock)filled.Template.FindName("FieldError", filled)).Visibility).IsEqualTo(Visibility.Collapsed);
        await Assert.That(helper.Visibility).IsEqualTo(Visibility.Visible);
        Validation.ClearInvalid(binding);
        ValidationAssist.SetHasError(filled, true);
        await Assert.That(TextFieldAssist.GetHasTrailingIcon(filled)).IsFalse();
    }

    [Test]
    [Arguments(BaseTheme.Light)]
    [Arguments(BaseTheme.Dark)]
    public async Task InlineErrorsMeasureWrapAndClearWithoutAnAdorner(BaseTheme mode)
    {
        var panel = new StackPanel { Width = 196 };
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        panel.Resources.MergedDictionaries.Add(styles);
        panel.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
        var scheme = new SchemeTonalSpot(Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo)), mode == BaseTheme.Dark, 0);
        var error = new MaterialDynamicColors().Error.GetColor(scheme);

        void Layout()
        {
            panel.Measure(new Size(196, double.PositiveInfinity));
            panel.Arrange(new Rect(panel.DesiredSize));
            panel.Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
            panel.UpdateLayout();
        }

        foreach (Control field in new Control[]
        {
            new TextBox(),
            new TextBox { Style = (Style)styles["MaterialDesignFloatingHintTextBox"] },
            new PasswordBox { Style = (Style)styles["MaterialDesignRevealPasswordBox"] },
            new TextBox { Style = (Style)styles["MaterialDesignFilledTextBox"] },
            new TextBox { Style = (Style)styles["MaterialDesignOutlinedTextBox"] },
            new RichTextBox { Style = (Style)styles["MaterialDesignOutlinedRichTextBox"] },
            new PasswordBox { Style = (Style)styles["MaterialDesignFilledPasswordBox"] },
            new PasswordBox { Style = (Style)styles["MaterialDesignOutlinedRevealPasswordBox"] },
            new ComboBox { Style = (Style)styles["MaterialDesignOutlinedComboBox"] },
            new AutoSuggestBox { Style = (Style)styles["MaterialDesignFilledAutoSuggestBox"] },
            new DatePicker(), new TimePicker(), new NumericUpDown()
        })
        {
            HintAssist.SetHint(field, "Account");
            HintAssist.SetHelperText(field, "Supporting text");
            var binding = field.SetBinding(Control.TagProperty, new Binding(nameof(Panel.Width)) { Source = panel });
            panel.Children.Add(field);
            Layout();
            double height = field.ActualHeight;
            const string message = "Enter your account number. It appears at the top of your statement.";
            Validation.MarkInvalid(binding, new ValidationError(new ExceptionValidationRule(), binding, message, null));
            Layout();

            var text = (TextBlock)field.Template.FindName("FieldError", field);
            await Assert.That(text.Text).IsEqualTo(message).Because(field.GetType().Name);
            await Assert.That(text.ActualHeight).IsGreaterThan(16d);
            await Assert.That(text.TranslatePoint(new Point(), field).Y).IsGreaterThanOrEqualTo(height + 3);
            await Assert.That(field.ActualHeight).IsGreaterThanOrEqualTo(height + text.ActualHeight + 3);
            await Assert.That(((SolidColorBrush)text.Foreground).Color).IsEqualTo(error);
            await Assert.That(AutomationProperties.GetHelpText(field)).IsEqualTo(message);
            await Assert.That(AutomationProperties.GetLiveSetting(text)).IsEqualTo(AutomationLiveSetting.Polite);
            if (field.Template.FindName("HelperTextTextBlock", field) is TextBlock helper)
                await Assert.That(helper.Visibility).IsEqualTo(Visibility.Collapsed);

            ValidationAssist.SetSuppress(field, true);
            Layout();
            await Assert.That(text.Visibility).IsEqualTo(Visibility.Collapsed);
            ValidationAssist.SetSuppress(field, false);
            ValidationAssist.SetOnlyShowOnFocus(field, true);
            Layout();
            await Assert.That(text.Visibility).IsEqualTo(Visibility.Collapsed);
            ValidationAssist.SetOnlyShowOnFocus(field, false);
            ValidationAssist.SetUsePopup(field, true);
            Layout();
            await Assert.That(text.Visibility).IsEqualTo(Visibility.Collapsed);
            await Assert.That(Validation.GetErrorTemplate(field)).IsNotNull();
            ValidationAssist.SetUsePopup(field, false);
            Validation.ClearInvalid(binding);
            Layout();
            await Assert.That(field.ActualHeight).IsEqualTo(height);
            await Assert.That(AutomationProperties.GetHelpText(field)).IsNotEqualTo(message);
            panel.Children.Clear();
        }
    }

}
