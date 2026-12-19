namespace MaterialDesign3Demo;

public partial class DesktopLayout : UserControl
{
    public DesktopLayout() => InitializeComponent();

    private void ResetLayout(object sender, RoutedEventArgs e)
    {
        EditorColumn.Width = new GridLength(3, GridUnitType.Star);
        PreviewColumn.Width = new GridLength(2, GridUnitType.Star);
        TitleRow.Height = new GridLength(1, GridUnitType.Star);
        BodyRow.Height = new GridLength(2, GridUnitType.Star);
    }
}
