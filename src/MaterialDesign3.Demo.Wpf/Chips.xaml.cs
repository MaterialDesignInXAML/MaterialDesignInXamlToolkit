using MaterialDesignThemes.Wpf;

namespace MaterialDesign3Demo;

public partial class Chips
{
    public Chips() => InitializeComponent();

    private void Assist_OnClick(object sender, RoutedEventArgs e)
        => ActionResult.Text = $"Selected action: {((Chip)sender).Content}";

    private void Input_OnClick(object sender, RoutedEventArgs e)
    {
        var chip = (Chip)sender;
        ChipAssist.SetIsSelected(chip, !ChipAssist.GetIsSelected(chip));
    }

    private void Input_OnDeleteClick(object sender, RoutedEventArgs e)
    {
        ((Chip)sender).Visibility = Visibility.Collapsed;
        RestoreButton.IsEnabled = true;
    }

    private void Restore_OnClick(object sender, RoutedEventArgs e)
    {
        foreach (Chip chip in Recipients.Children)
            chip.Visibility = Visibility.Visible;

        RestoreButton.IsEnabled = false;
    }

    private void Suggestion_OnClick(object sender, RoutedEventArgs e)
        => Reply.Text = ((Chip)sender).Content?.ToString();
}
