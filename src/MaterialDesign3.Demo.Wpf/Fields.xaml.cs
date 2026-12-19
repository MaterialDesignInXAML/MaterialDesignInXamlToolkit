using System.Windows.Navigation;
using MaterialDesign3Demo.Domain;

namespace MaterialDesign3Demo;

public partial class Fields
{
    public Fields()
    {
        InitializeComponent();
        DataContext = new FieldsViewModel();
    }

    private void OpenValidationErrors(object sender, RoutedEventArgs e)
        => (Window.GetWindow(this)?.DataContext as MainWindowViewModel)?.NavigateTo("Validation errors");

    private void FieldExamples_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        // Allow room for the helper text and character counter on the same line.
        if (sender is System.Windows.Controls.Primitives.UniformGrid examples)
            examples.Columns = e.NewSize.Width < 560 ? 1 : 2;
    }

    private void Hyperlink_OnRequestNavigate(object sender, RequestNavigateEventArgs e)
        => Link.OpenInBrowser(e.Uri.AbsoluteUri);
}
