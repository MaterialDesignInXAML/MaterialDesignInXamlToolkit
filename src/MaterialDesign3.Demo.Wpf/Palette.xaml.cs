namespace MaterialDesign3Demo;

public partial class Palette
{
    public Palette() => InitializeComponent();

    private void Swatches_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        // Allow room for a container label and its horizontal padding.
        if (e.WidthChanged)
            Swatches.Columns = e.NewSize.Width switch { < 304 => 1, < 608 => 2, _ => 4 };
    }
}
