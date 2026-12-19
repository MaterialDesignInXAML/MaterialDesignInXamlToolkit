using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.IO;
using MaterialDesignThemes.Wpf.Behaviors.Internal;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class MaterialDesign3VisualTests
{
    private const int Width = 384;
    private const int Height = 128;

    [Test]
    [Arguments(BaseTheme.Light)]
    [Arguments(BaseTheme.Dark)]
    public async Task RenderedControlStatesMatchBaseline(BaseTheme mode)
    {
        var panel = new UniformGrid { Columns = 4, Rows = 2, Width = Width, Height = Height };
        panel.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml"));
        panel.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
        panel.SetResourceReference(Panel.BackgroundProperty, "MaterialDesign3.Brush.Surface");
        TransitionAssist.SetDisableTransitions(panel, true);

        // Avoid font rasterization differences. Compare real control shapes, indicators and state layers.
        var focus = new Button();
        foreach (Control sample in new Control[]
        {
            new Button(), new Button { IsEnabled = false }, focus,
            new Button { Style = (Style)panel.FindResource("MaterialDesignOutlinedButton") },
            new CheckBox { IsChecked = true }, new RadioButton { IsChecked = true },
            new ToggleButton { IsChecked = true }, new ToggleButton { IsChecked = false }
        })
        {
            sample.Margin = new Thickness(8);
            sample.VerticalAlignment = VerticalAlignment.Center;
            panel.Children.Add(sample);
        }
        panel.Measure(new Size(Width, Height));
        panel.Arrange(new Rect(0, 0, Width, Height));
        panel.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
        panel.UpdateLayout();
        // Render the keyboard state without taking focus from another application.
        await Assert.That(KeyboardFocusAssist.GetTrack(focus)).IsTrue();
        var ring = (Border)focus.Template.FindName("FocusRing", focus);
        ring.Visibility = Visibility.Visible;
        panel.UpdateLayout();
        var actual = new RenderTargetBitmap(Width, Height, 96, 96, PixelFormats.Pbgra32);
        actual.Render(panel);

        Compare(actual, $"Controls-{mode}.png");
    }

    [Test]
    [Arguments(BaseTheme.Light)]
    [Arguments(BaseTheme.Dark)]
    public void FieldsProgressMenusAndNavigationMatchBaseline(BaseTheme mode)
    {
        const int width = 432, height = 288;
        var panel = new UniformGrid { Columns = 3, Rows = 4, Width = width, Height = height };
        panel.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml"));
        panel.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
        panel.SetResourceReference(Panel.BackgroundProperty, "MaterialDesign3.Brush.Surface");
        TransitionAssist.SetDisableTransitions(panel, true);

        void Add(Control control, string key)
        {
            control.Style = (Style)panel.FindResource(key);
            control.Margin = new Thickness(8);
            control.VerticalAlignment = VerticalAlignment.Center;
            panel.Children.Add(control);
        }

        // Keep snapshots independent of the installed fonts and animation clocks.
        var invalid = new TextBox();
        ValidationAssist.SetHasError(invalid, true);
        Add(new TextBox(), "MaterialDesignFilledTextBox");
        Add(invalid, "MaterialDesignOutlinedTextBox");
        Add(new ComboBox(), "MaterialDesignFilledComboBox");
        foreach (var variant in new[] { "Filled", "Text", "FloatingAction" })
        {
            var button = new Button();
            ButtonProgressAssist.SetIsIndicatorVisible(button, true);
            ButtonProgressAssist.SetValue(button, 60);
            Add(button, $"MaterialDesign{variant}Button");
        }
        Add(new ProgressBar { Value = 60 }, "MaterialDesignLinearProgressBar");
        Add(new ProgressBar { Value = 75 }, "MaterialDesignCircularProgressBar");
        Add(new ProgressBar { IsIndeterminate = true }, "MaterialDesignCircularProgressBar");
        Add(new MenuItem { IsChecked = true, IsCheckable = true }, "MaterialDesignMenuItem");
        Add(new MenuItem { Icon = new PackIcon { Kind = PackIconKind.Email }, IsEnabled = false }, "MaterialDesignMenuItem");
        var destination = new ListBoxItem { IsSelected = true };
        NavigationRailAssist.SetSelectedIcon(destination, PackIconKind.Email);
        NavigationRailAssist.SetIsTextVisible(destination, false);
        Add(destination, "MaterialDesign3.NavigationRailListBoxItem");

        panel.Measure(new Size(width, height));
        panel.Arrange(new Rect(0, 0, width, height));
        panel.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
        panel.UpdateLayout();
        foreach (int dpi in new[] { 96, 144, 192 })
        {
            var bitmap = new RenderTargetBitmap(width * dpi / 96, height * dpi / 96, dpi, dpi, PixelFormats.Pbgra32);
            bitmap.Render(panel);
            Compare(bitmap, $"Components-{mode}-{dpi}.png");
        }
    }

    private static void Compare(BitmapSource actual, string file)
    {
        if (Environment.GetEnvironmentVariable("MD3_RECORD_BASELINES") is { Length: > 0 } directory)
        {
            Save(actual, Path.Combine(directory, file));
            return;
        }

        using var stream = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "VisualBaselines", file));
        var baseline = BitmapFrame.Create(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
        var expected = new FormatConvertedBitmap(baseline, PixelFormats.Pbgra32, null, 0);
        var pixels = new byte[actual.PixelWidth * actual.PixelHeight * 4];
        var reference = new byte[pixels.Length];
        actual.CopyPixels(pixels, actual.PixelWidth * 4, 0);
        expected.CopyPixels(reference, actual.PixelWidth * 4, 0);
        // Allow small antialiasing differences, but catch a missing ring or a shifted outline.
        int changed = 0;
        for (int i = 0; i < pixels.Length; i += 4)
            if (Math.Abs(pixels[i] - reference[i]) > 8 || Math.Abs(pixels[i + 1] - reference[i + 1]) > 8 ||
                Math.Abs(pixels[i + 2] - reference[i + 2]) > 8 || pixels[i + 3] != reference[i + 3])
                changed++;

        if (changed > 48)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "TestResults", file);
            Save(actual, path);
            throw new InvalidOperationException($"{changed} pixels changed. Inspect {path}");
        }
    }

    private static void Save(BitmapSource image, string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(image));
        using var stream = File.Create(path);
        encoder.Save(stream);
    }
}
