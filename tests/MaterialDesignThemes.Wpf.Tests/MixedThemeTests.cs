using System.Windows.Media;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class MixedThemeTests
{
    [Test]
    public async Task FirstMaterial3LookupUsesLatestThemeAndExposesEveryGeneratedRole()
    {
        var resources = new ResourceDictionary();
        resources.SetTheme(Theme.Create(BaseTheme.Light, Colors.Crimson, Colors.Lime));
        var theme = Theme.Create(BaseTheme.Dark, Colors.Indigo, Colors.Lime);
        resources.SetTheme(theme);

        // A direct entry would mean we eagerly generated a scheme on the MD2 path.
        await Assert.That(resources.Keys.Cast<object>().Contains("MaterialDesign3.Brush.Primary")).IsFalse();
        var expected = new ResourceDictionary();
        theme = Theme.Create(BaseTheme.Dark, Colors.Indigo, Colors.Lime);
        theme.MaterialDesign3 = new MaterialDesign3Options();
        expected.SetTheme(theme);
        foreach (object key in expected.Keys)
        {
            if (key is not string name || !(name.StartsWith("MaterialDesign3.", StringComparison.Ordinal) ||
                name.Contains(".Container"))) continue;
            await Assert.That(resources[key]?.GetType()).IsEqualTo(expected[key].GetType());
            if (expected[key] is SolidColorBrush brush)
                await Assert.That(((SolidColorBrush)resources[key]).Color).IsEqualTo(brush.Color);
        }

        resources.SetTheme(Theme.Create(BaseTheme.Light, Colors.Crimson, Colors.Lime));
        await Assert.That((Color)resources["MaterialDesign3.Color.Seed"]).IsEqualTo(Colors.Crimson);
    }

    [Test]
    public async Task BatchedMaterial2SwitchPublishesCompletePaletteBeforeNotifyingListeners()
    {
        var palette = new CustomColorTheme
        {
            BaseTheme = BaseTheme.Light, PrimaryColor = Colors.Indigo, SecondaryColor = Colors.Lime
        };
        var panel = new StackPanel();
        panel.Resources.MergedDictionaries.Add(palette);
        panel.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml"));
        var button = new Button { Style = (Style)panel.FindResource(typeof(Button)) };
        var custom = new Button { Background = Brushes.Orange };
        panel.Children.Add(button);
        panel.Children.Add(custom);
        panel.SetResourceReference(Panel.BackgroundProperty, "MaterialDesign.Brush.Background");
        panel.Measure(new Size(300, 200));
        panel.Arrange(new Rect(panel.DesiredSize));

        var observed = new List<(Brush Primary, Brush Background, Theme Current)>();
        palette.GetThemeManager()!.ThemeChanged += (_, _) =>
            observed.Add((button.Background, panel.Background, palette.GetTheme()));

        foreach (var mode in new[] { BaseTheme.Dark, BaseTheme.Light })
        {
            var theme = Theme.Create(mode, mode == BaseTheme.Dark ? Colors.Teal : Colors.Crimson, Colors.Lime);
            palette.SetTheme(theme, batch: true);
            var snapshot = observed.Last();
            await Assert.That(snapshot.Current).IsSameReferenceAs(theme);
            await Assert.That(((SolidColorBrush)snapshot.Primary).Color).IsEqualTo(theme.PrimaryMid.Color);
            await Assert.That(snapshot.Background).IsSameReferenceAs(palette["MaterialDesign.Brush.Background"]);
            await Assert.That(custom.Background).IsSameReferenceAs(Brushes.Orange);
        }
        await Assert.That(observed.Count).IsEqualTo(2);
    }

    [Test]
    public async Task StandaloneMaterial2ControlsStillInheritCustomForeground()
    {
        var panel = new StackPanel();
        panel.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml"));
        panel.Resources.SetTheme(Theme.Create(BaseTheme.Light, Colors.Indigo, Colors.Lime));
        var window = new Window
        {
            Content = panel, Foreground = Brushes.Teal, ShowActivated = false, ShowInTaskbar = false, Opacity = 0
        };
        try
        {
            Control[] controls = [new TextBox(), new ComboBox(), new CheckBox()];
            foreach (var control in controls) panel.Children.Add(control);
            window.Show();
            foreach (var control in controls)
                await Assert.That(control.Foreground).IsSameReferenceAs(Brushes.Teal);
        }
        finally
        {
            window.Close();
        }
    }

    [Test]
    public async Task LocalMaterial2ControlsFollowTheirOwnForegroundInsideMaterial3Window()
    {
        var window = new Window();
        try
        {
            window.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml"));
            window.Resources.SetTheme(Theme.Create(BaseTheme.Light, Colors.Indigo, Colors.Lime));
            window.Style = (Style)window.Resources[typeof(Window)];
            var panel = new StackPanel();
            panel.Resources.MergedDictionaries.Add(MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml"));
            panel.Resources.SetTheme(Theme.Create(BaseTheme.Dark, Colors.Teal, Colors.Lime));
            window.Content = panel;
            Control[] controls = [new TextBox(), new ComboBox(), new CheckBox(), new RadioButton(), new PasswordBox(), new RichTextBox()];
            foreach (var control in controls) panel.Children.Add(control);
            var custom = new TextBox { Foreground = Brushes.Orange };
            panel.Children.Add(custom);

            foreach (var mode in new[] { BaseTheme.Dark, BaseTheme.Light })
            {
                window.Resources.SetTheme(Theme.Create(BaseTheme.Light, Colors.SeaGreen, Colors.Lime));
                panel.Resources.SetTheme(Theme.Create(mode, Colors.Teal, Colors.Lime));
                foreach (var control in controls)
                    await Assert.That(control.Foreground).IsSameReferenceAs(panel.Resources["MaterialDesign.Brush.Foreground"]);
                await Assert.That(custom.Foreground).IsSameReferenceAs(Brushes.Orange);
            }
        }
        finally
        {
            window.Close();
        }
    }
}
