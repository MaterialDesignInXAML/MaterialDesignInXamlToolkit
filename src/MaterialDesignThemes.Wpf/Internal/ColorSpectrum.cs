using MaterialDesignColors.ColorManipulation;

namespace MaterialDesignThemes.Wpf.Internal;

// The MD3 template uses the same coordinates as ColorPicker's existing drag handlers.
internal sealed class ColorSpectrum : Canvas
{
    protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnPreviewMouseLeftButtonDown(e);
        Focus();
        if (e.OriginalSource == this && TemplatedParent is ColorPicker picker && ActualWidth > 0 && ActualHeight > 0)
        {
            Point point = e.GetPosition(this);
            SetPosition(picker, point.X / ActualWidth, 1 - point.Y / ActualHeight);
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled || TemplatedParent is not ColorPicker picker ||
            (Keyboard.Modifiers & ~ModifierKeys.Shift) != ModifierKeys.None) return;

        double step = Keyboard.Modifiers == ModifierKeys.Shift ? 0.1 : 0.01;
        double saturation = picker.Hsb.Saturation;
        double brightness = picker.Hsb.Brightness;
        switch (e.Key)
        {
            case Key.Left: saturation -= step; break;
            case Key.Right: saturation += step; break;
            case Key.Up: brightness += step; break;
            case Key.Down: brightness -= step; break;
            default: return;
        }
        SetPosition(picker, saturation, brightness);
        e.Handled = true;
    }

    private static void SetPosition(ColorPicker picker, double saturation, double brightness)
    {
        static double Clamp(double value) => Math.Max(0, Math.Min(1, value));
        picker.SetCurrentValue(ColorPicker.HsbProperty, new Hsb(picker.Hsb.Hue, Clamp(saturation), Clamp(brightness)));
    }
}
