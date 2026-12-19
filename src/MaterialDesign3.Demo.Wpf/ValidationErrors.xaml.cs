using MaterialDesign3Demo.Domain;

namespace MaterialDesign3Demo;

public partial class ValidationErrors
{
    public ValidationErrors()
    {
        InitializeComponent();
        DataContext = new ValidationErrorsViewModel();
    }

    private void Examples_SizeChanged(object sender, SizeChangedEventArgs e)
        => Examples.Columns = e.NewSize.Width switch { < 560 => 1, < 840 => 2, _ => 3 };

    private void FillExamples(object sender, RoutedEventArgs e)
        => DataContext = new ValidationErrorsViewModel
        {
            FullName = "Alex Kim",
            Code = "123456",
            Session = "Workshop",
            City = "London",
            Arrival = DateTime.Today.AddDays(1),
            Time = DateTime.Today.AddHours(10),
            Guests = 2,
            Budget = 150,
            Notes = "Please reserve two seats."
        };

    private void ResetErrors(object sender, RoutedEventArgs e)
        => DataContext = new ValidationErrorsViewModel();
}
