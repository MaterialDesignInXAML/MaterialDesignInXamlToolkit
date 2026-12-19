namespace MaterialDesign3Demo;

public partial class Typography
{
    private bool _stackSamples;

    public Typography() => InitializeComponent();

    private void Samples_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        var grid = (Grid)sender;
        bool compact = e.NewSize.Width < 736;
        if (compact == _stackSamples) return;
        _stackSamples = compact;

        // At narrow widths put each specimen below its weight, size and line height.
        int rows = grid.RowDefinitions.Count;
        if (compact)
            for (int i = 0; i < rows; i++)
                grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        else
            grid.RowDefinitions.RemoveRange(rows / 2, rows / 2);

        foreach (UIElement child in grid.Children)
        {
            bool sample = child is ShowMeTheXAML.XamlDisplay;
            int row = Grid.GetRow(child);
            Grid.SetRow(child, compact ? row * 2 + (sample ? 1 : 0) : row / 2);
            if (!sample) continue;
            Grid.SetColumn(child, compact ? 0 : 6);
            Grid.SetColumnSpan(child, compact ? grid.ColumnDefinitions.Count : 1);
        }
    }
}
