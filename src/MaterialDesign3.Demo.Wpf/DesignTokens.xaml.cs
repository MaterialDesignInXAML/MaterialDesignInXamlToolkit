using System.Windows;
using System.Windows.Controls;

namespace MaterialDesign3Demo;

public partial class DesignTokens
{
    private readonly ResourceDictionary _tokens = new()
    {
        Source = new Uri("pack://application:,,,/MaterialDesignThemes.Wpf;component/Themes/MaterialDesign3.Tokens.xaml")
    };

    public DesignTokens()
    {
        InitializeComponent();
        Category.ItemsSource = _tokens.Keys.Cast<string>().Select(key => key.Split('.')[1]).Distinct().OrderBy(name => name);
        Category.SelectedIndex = 0;
    }

    private void ChangeCategory(object sender, SelectionChangedEventArgs e)
    {
        string prefix = $"MaterialDesign3.{Category.SelectedItem}.";
        Entries.ItemsSource = _tokens.Keys.Cast<string>()
            .Where(key => key.StartsWith(prefix, StringComparison.Ordinal))
            .OrderBy(key => key)
            .Select(key => new { Key = key, Value = _tokens[key].ToString() });
    }
}
