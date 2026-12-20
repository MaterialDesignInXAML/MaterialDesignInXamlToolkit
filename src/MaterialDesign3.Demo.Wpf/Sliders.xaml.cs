using MaterialDesign3Demo.Domain;

namespace MaterialDesign3Demo;

public partial class Sliders
{
    public Sliders()
    {
        DataContext = new SlidersViewModel();
        InitializeComponent();
    }

    private void OnExamplesSizeChanged(object sender, System.Windows.SizeChangedEventArgs e)
    {
        var examples = (System.Windows.Controls.Primitives.UniformGrid)sender;
        examples.Columns = e.NewSize.Width < 760 ? 1 : 2;
    }
}
