using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MaterialDesignColors.ColorManipulation;
using MaterialDesignThemes.Wpf;

namespace MaterialDesign3Demo;

public partial class AccessibilityChecks
{
    public AccessibilityChecks()
    {
        InitializeComponent();
        Seed.SelectedIndex = 0;
    }

    private void ToggleDetails(object sender, RoutedEventArgs e) => Details.IsExpanded = !Details.IsExpanded;

    private void ChangeSeed(object sender, SelectionChangedEventArgs e)
    {
        if (Seed.SelectedItem is not ComboBoxItem { Tag: Color seed }) return;
        Light.ItemsSource = Preview(BaseTheme.Light, seed);
        Dark.ItemsSource = Preview(BaseTheme.Dark, seed);
    }

    private static IEnumerable<object> Preview(BaseTheme mode, Color seed)
    {
        var resources = new ResourceDictionary();
        resources.SetTheme(Theme.Create(mode, seed, seed));
        foreach (var (label, text, surface) in new[]
        {
            ("Body", "OnSurface", "Surface"),
            ("Supporting text", "OnSurfaceVariant", "SurfaceContainer"),
            ("Filled button", "OnPrimary", "Primary"),
            ("Secondary", "OnSecondary", "Secondary"),
            ("Light text button", "Primary.LightText", "SurfaceContainerHighest"),
            ("Error message", "OnErrorContainer", "ErrorContainer")
        })
        {
            var foreground = (SolidColorBrush)resources["MaterialDesign3.Brush." + text];
            var background = (SolidColorBrush)resources["MaterialDesign3.Brush." + surface];
            float ratio = foreground.Color.ContrastRatio(background.Color);
            yield return new
            {
                Label = label, Foreground = foreground, Background = background,
                Ratio = ratio >= 4.5 ? $"{ratio:F2}∶1" : $"{ratio:F2}∶1 (low)"
            };
        }
    }
}
