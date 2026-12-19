namespace MaterialDesign3Demo;

public partial class Transitions
{
    public Transitions() => InitializeComponent();

    private void SwitchPage(object sender, System.Windows.RoutedEventArgs e) => Pages.SelectedIndex = 1 - Pages.SelectedIndex;
}
