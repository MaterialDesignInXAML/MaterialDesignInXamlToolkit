namespace MaterialDesignThemes.UITests.Samples.UpDownControls;

public partial class CollapsedBoundNumericUpDown : UserControl
{
    public CollapsedBoundNumericUpDown()
    {
        DataContext = new BoundNumericUpDownViewModel();
        InitializeComponent();
    }
}
