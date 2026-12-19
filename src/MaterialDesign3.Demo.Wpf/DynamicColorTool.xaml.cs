using MaterialDesign3Demo.Domain;

namespace MaterialDesign3Demo;

public partial class DynamicColorTool
{
    public DynamicColorTool()
    {
        DataContext = new DynamicColorToolViewModel();
        InitializeComponent();
    }

    private void ApplyScheme(object sender, RoutedEventArgs e)
    {
        var editor = (DynamicColorToolViewModel)DataContext;
        editor.ApplyToDemo();
        AppliedStatus.Text = $"Applied {editor.SelectedVariant} to the demo";
    }

    private void ResetScheme(object sender, RoutedEventArgs e)
    {
        ((DynamicColorToolViewModel)DataContext).ResetDemo();
        AppliedStatus.Text = "Using the app primary color and standard contrast";
    }
}