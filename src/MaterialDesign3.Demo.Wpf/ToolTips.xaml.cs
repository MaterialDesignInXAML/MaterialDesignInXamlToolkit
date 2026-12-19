namespace MaterialDesign3Demo;

/// <summary>
/// Interaction logic for ToolTips.xaml
/// </summary>
public partial class ToolTips : UserControl
{
    public ToolTips()
    {
        DataContext = new MaterialDesignDemo.Shared.Domain.ToolTipsViewModel(MaterialDesignThemes.Wpf.Elevation.Dp3, 12, -4);
        InitializeComponent();
    }
}
