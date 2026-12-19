using System.Windows.Media;
using MaterialDesignColors.ColorManipulation;
using MaterialColorUtilities;
using System.Windows.Threading;

namespace MaterialDesignThemes.Wpf.Tests;

//TODO: Many of these tests could be moved over to MaterialDesignThemes.UITests
[TestExecutor<STAThreadExecutor>]
public class ColorPickerTests
{
    public static ColorPicker CreateElement()
    {
        ColorPicker colorPicker = new();
        colorPicker.ApplyDefaultStyle();
        colorPicker.Arrange(new Rect(0, 0, 400, 100));
        return colorPicker;
    }

    public static Slider GetHueSlider(ColorPicker colorPicker)
        => colorPicker.FindVisualChild<Slider>(ColorPicker.HueSliderPartName);

    public static Canvas GetSaturationBrightnessPicker(ColorPicker colorPicker)
        => colorPicker.FindVisualChild<Canvas>(ColorPicker.SaturationBrightnessPickerPartName);

    public static Thumb GetSaturationBrightnessPickerThumb(ColorPicker colorPicker)
        => colorPicker.FindVisualChild<Thumb>(ColorPicker.SaturationBrightnessPickerThumbPartName);

    [Test]
    public async Task MaterialDesign3PickerPreservesColorAcrossThemesAndHuePositions()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var picker = new ColorPicker { Style = (Style)styles[typeof(ColorPicker)], Color = Colors.SteelBlue };
        var colors = new MaterialDynamicColors();
        int changes = 0;
        picker.ColorChanged += (_, _) => changes++;

        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            picker.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
            var scheme = new SchemeTonalSpot(Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo)), mode == BaseTheme.Dark, 0);
            foreach (var dock in new[] { Dock.Bottom, Dock.Right, Dock.Top, Dock.Left })
            {
                picker.HueSliderPosition = dock;
                picker.Measure(new Size(320, 220));
                picker.Arrange(new Rect(0, 0, 320, 220));
                picker.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
                picker.UpdateLayout();

                var slider = GetHueSlider(picker);
                var canvas = GetSaturationBrightnessPicker(picker);
                var thumb = GetSaturationBrightnessPickerThumb(picker);
                var orientation = dock is Dock.Left or Dock.Right ? Orientation.Vertical : Orientation.Horizontal;
                await Assert.That(slider.Orientation).IsEqualTo(orientation);
                await Assert.That(slider.Value).IsEqualTo(Colors.SteelBlue.ToHsb().Hue);
                await Assert.That(((SolidColorBrush)slider.Foreground).Color).IsEqualTo(colors.Primary.GetColor(scheme));
                await Assert.That(((SolidColorBrush)picker.Background).Color).IsEqualTo(colors.SurfaceContainer.GetColor(scheme));
                await Assert.That(((SolidColorBrush)picker.BorderBrush).Color).IsEqualTo(colors.OutlineVariant.GetColor(scheme));
                await Assert.That(Math.Abs(Canvas.GetLeft(thumb) - canvas.ActualWidth * picker.Hsb.Saturation)).IsLessThan(0.001);
                await Assert.That(Math.Abs(Canvas.GetTop(thumb) - canvas.ActualHeight * (1 - picker.Hsb.Brightness))).IsLessThan(0.001);
                await Assert.That(picker.Color).IsEqualTo(Colors.SteelBlue);
            }
        }
        await Assert.That(changes).IsEqualTo(0);
        await Assert.That(MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml").Contains("MaterialDesignColorPicker")).IsFalse();
    }

    [Test]
    public async Task ColorPickerDefaultsToDefaultColor()
    {
        ColorPicker colorPicker = CreateElement();
        Slider slider = GetHueSlider(colorPicker);
        await Assert.That(colorPicker.Color).IsEqualTo(default(Color));
        await Assert.That(slider.Value).IsEqualTo(0);

        //Thumb should be in the bottom left corner
        Thumb saturationBrightnessPickerThumb = GetSaturationBrightnessPickerThumb(colorPicker);
        Canvas saturationBrightnessPicker = GetSaturationBrightnessPicker(colorPicker);
        await Assert.That(Canvas.GetLeft(saturationBrightnessPickerThumb)).IsEqualTo(0);
        await Assert.That(Canvas.GetTop(saturationBrightnessPickerThumb)).IsEqualTo(saturationBrightnessPicker.ActualHeight);
    }

    [Test]
    [Arguments(nameof(Colors.Green))]
    [Arguments(nameof(Colors.Red))]
    [Arguments(nameof(Colors.Blue))]
    [Arguments(nameof(Colors.Aqua))]
    [Arguments(nameof(Colors.Purple))]
    [Arguments(nameof(Colors.Pink))]
    [Arguments(nameof(Colors.Yellow))]
    [Arguments(nameof(Colors.Orange))]
    public async Task SettingTheColorUpdatesTheControls(string colorName)
    {
        ColorPicker colorPicker = CreateElement();
        Slider hueSlider = GetHueSlider(colorPicker);
        Canvas saturationBrightnessPicker = GetSaturationBrightnessPicker(colorPicker);
        Thumb saturationBrightnessPickerThumb = GetSaturationBrightnessPickerThumb(colorPicker);

        var converter = new ColorConverter();
        // ReSharper disable once PossibleNullReferenceException
        Color color = (Color)converter.ConvertFrom(colorName)!;
        var hsb = color.ToHsb();

        SetColor(colorPicker, color);

        await Assert.That(hueSlider.Value).IsEqualTo(hsb.Hue);
        var left = (saturationBrightnessPicker.ActualWidth) * hsb.Saturation;
        var top = ((1 - hsb.Brightness) * saturationBrightnessPicker.ActualHeight);
        await Assert.That(Canvas.GetLeft(saturationBrightnessPickerThumb)).IsEqualTo(left);
        await Assert.That(Canvas.GetTop(saturationBrightnessPickerThumb)).IsEqualTo(top);
    }

    [Test]
    public async Task SettingTheColorRaisesColorChangedEvent()
    {
        ColorPicker colorPicker = CreateElement();
        // capture variables
        Color oldValue = Colors.Transparent;
        Color newValue = Colors.Transparent;
        bool wasRaised = false;

        colorPicker.ColorChanged += (sender, args) =>
        {
            oldValue = args.OldValue;
            newValue = args.NewValue;
            wasRaised = true;
        };

        SetColor(colorPicker, Colors.Green);

        await Assert.That(oldValue).IsEqualTo(default(Color));
        await Assert.That(newValue).IsEqualTo(Colors.Green);
        await Assert.That(wasRaised).IsTrue();

        // reset capture variables
        oldValue = Colors.Transparent;
        newValue = Colors.Transparent;
        wasRaised = false;

        SetColor(colorPicker, Colors.Red);

        await Assert.That(oldValue).IsEqualTo(Colors.Green);
        await Assert.That(newValue).IsEqualTo(Colors.Red);
        await Assert.That(wasRaised).IsTrue();
    }

    [Test]
    public async Task ColorChangedShouldFireWhenColorIsChangedThroughHsb()
    {
        var colorPicker = new ColorPicker();

        var called = false;
        Color receivedColor = default;

        colorPicker.ColorChanged += (_, args) =>
        {
            called = true;
            receivedColor = args.NewValue;
        };

        colorPicker.SetCurrentValue(
            ColorPicker.HsbProperty,
            new Hsb(120, 1, 1));

        await Assert.That(called).IsTrue();
        await Assert.That(receivedColor).IsEqualTo(Colors.Lime);
    }

    [Test]
    public async Task DraggingTheHueSliderChangesHue()
    {
        ColorPicker colorPicker = CreateElement();
        Slider hueSlider = GetHueSlider(colorPicker);

        //This ensures we have some saturation and brightness
        SetColor(colorPicker, Colors.Red);

        Color lastColor = colorPicker.Color;
        while (hueSlider.Value < hueSlider.Maximum)
        {
            hueSlider.Value += hueSlider.LargeChange;
            await Assert.That(colorPicker.Color).IsNotEqualTo(lastColor);
            lastColor = colorPicker.Color;
        }
    }

    [Test]
    [Skip("This test never entered the while loop before the MTP conversion")]
    public async Task DraggingTheThumbChangesSaturation()
    {
        ColorPicker colorPicker = CreateElement();
        Canvas saturationBrightnessPicker = GetSaturationBrightnessPicker(colorPicker);
        Thumb saturationBrightnessPickerThumb = GetSaturationBrightnessPickerThumb(colorPicker);

        SetColor(colorPicker, Colors.Red);
        DragThumb(saturationBrightnessPickerThumb, horizontalOffset: -Canvas.GetLeft(saturationBrightnessPickerThumb));

        double lastSaturation = colorPicker.Color.ToHsb().Saturation;

        while (Canvas.GetLeft(saturationBrightnessPickerThumb) < saturationBrightnessPicker.ActualWidth)
        {
            DragThumb(saturationBrightnessPickerThumb, horizontalOffset: 10);
            double currentSaturation = colorPicker.Color.ToHsb().Saturation;
            await Assert.That(currentSaturation).IsGreaterThan(lastSaturation).Because($"At left {Canvas.GetLeft(saturationBrightnessPickerThumb)}, saturation {currentSaturation} is not grater than {lastSaturation}");
            lastSaturation = currentSaturation;
        }
    }

    private static void SetColor(ColorPicker colorPicker, Color color)
    {
        //The internal HsbProperty is set as affects arrange so this simulates that.
        colorPicker.Color = color;
        colorPicker.Arrange(new Rect(0, 0, colorPicker.ActualWidth, colorPicker.ActualHeight));
    }

    private static void DragThumb(Thumb thumb, double horizontalOffset = 0, double verticalOffset = 0)
    {
        thumb.RaiseEvent(new DragDeltaEventArgs(horizontalOffset, verticalOffset));
        Canvas.SetTop(thumb, Canvas.GetTop(thumb) + verticalOffset);
        Canvas.SetLeft(thumb, Canvas.GetLeft(thumb) + horizontalOffset);
    }
}
