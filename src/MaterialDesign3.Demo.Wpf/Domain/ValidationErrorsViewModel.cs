using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace MaterialDesign3Demo.Domain;

public partial class ValidationErrorsViewModel : ObservableObject, IDataErrorInfo
{
    public string[] Sessions { get; } = ["Workshop", "Talk", "Roundtable"];
    private static readonly string[] Cities = ["Berlin", "London", "Paris", "Tokyo"];
    public string[] CitySuggestions => Cities.Where(city => city.IndexOf(City, StringComparison.OrdinalIgnoreCase) >= 0).ToArray();

    public string FullName { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Session { get; set; }
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CitySuggestions))]
    private string _city = string.Empty;
    public DateTime? Arrival { get; set; }
    public DateTime? Time { get; set; }
    public int Guests { get; set; }
    public decimal Budget { get; set; }
    public string Notes { get; set; } = string.Empty;

    public string Error => string.Empty;

    public string this[string columnName] => columnName switch
    {
        nameof(FullName) when string.IsNullOrWhiteSpace(FullName) => "Enter your full name.",
        nameof(Code) when Code?.Length != 6 => "Enter a six-character code.",
        nameof(Session) when Session is null => "Choose a session.",
        nameof(City) when !Cities.Contains(City, StringComparer.OrdinalIgnoreCase) => "Choose a city from the list.",
        nameof(Arrival) when Arrival is null || Arrival < DateTime.Today => "Select today or a later date.",
        nameof(Time) when Time is null => "Choose an arrival time.",
        nameof(Guests) when Guests is < 1 or > 8 => "Enter 1 to 8 guests.",
        nameof(Budget) when Budget <= 0 => "Enter an amount above zero.",
        nameof(Notes) when (Notes?.Trim().Length ?? 0) < 10 => "Enter at least 10 characters.",
        _ => string.Empty
    };
}
