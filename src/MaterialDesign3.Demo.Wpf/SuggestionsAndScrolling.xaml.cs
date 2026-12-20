using MaterialDesignThemes.Wpf;

namespace MaterialDesign3Demo;

public partial class SuggestionsAndScrolling : UserControl
{
    private static readonly string[] Cities =
    [
        "Amsterdam", "Barcelona", "Berlin", "Brussels", "Copenhagen", "Lisbon",
        "London", "Madrid", "Paris", "Prague", "Rome", "Vienna"
    ];

    public SuggestionsAndScrolling()
    {
        InitializeComponent();
        Origin.Suggestions = Destination.Suggestions = Cities;
        RouteList.ItemsSource = Cities.Select((city, i) => new
        {
            Departure = $"{i + 7:00}:30",
            From = city,
            To = Cities[(i + 3) % Cities.Length],
            Platform = $"Platform {i + 1}"
        }).ToArray();
    }

    private void FilterCities(object sender, TextChangedEventArgs e)
    {
        var field = (AutoSuggestBox)sender;
        field.Suggestions = Cities.Where(city => city.IndexOf(field.Text, StringComparison.OrdinalIgnoreCase) >= 0).ToArray();
    }
}
