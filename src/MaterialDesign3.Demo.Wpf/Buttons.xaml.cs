using System.Diagnostics;
using MaterialDesignDemo.Shared.Domain;

namespace MaterialDesign3Demo;

public partial class Buttons
{
    public Buttons()
    {
        DataContext = new ButtonsViewModel();
        InitializeComponent();
    }

    private void ButtonBase_OnClick(object sender, RoutedEventArgs e)
        => Debug.WriteLine("Just checking we haven't suppressed the button.");

    private void SplitAction_OnClick(object sender, RoutedEventArgs e)
        => SplitActionResult.Text = $"Selected action: {((System.Windows.Controls.Button)sender).Content}";

    private void ToolbarAction_OnClick(object sender, RoutedEventArgs e)
    {
        var button = (System.Windows.Controls.Button)sender;
        ToolbarActionResult.Text = $"Selected action: {button.ToolTip ?? button.Content}";
    }

    private void PopupBox_OnOpened(object sender, RoutedEventArgs e)
        => Debug.WriteLine("Just making sure the popup has opened.");

    private void PopupBox_OnClosed(object sender, RoutedEventArgs e)
        => Debug.WriteLine("Just making sure the popup has closed.");

    private void CountingButton_OnClick(object sender, RoutedEventArgs e)
    {
        if (CountingBadge.Badge == null || Equals(CountingBadge.Badge, string.Empty))
            CountingBadge.Badge = 0;

        var next = int.Parse(CountingBadge.Badge.ToString() ?? "0") + 1;

        CountingBadge.Badge = next < 21 ? (object)next : null;
    }
}
