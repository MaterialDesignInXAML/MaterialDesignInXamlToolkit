using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using MaterialDesign3Demo.Domain;

namespace MaterialDesign3Demo;

public partial class MenusAndToolBars
{
    public MenusAndToolBars() => InitializeComponent();

    private void OpenContextMenu(object sender, RoutedEventArgs e)
    {
        var menu = ContextButton.ContextMenu!;
        menu.PlacementTarget = ContextButton;
        menu.Placement = PlacementMode.Bottom;
        menu.IsOpen = true;
    }

    private void ChooseAction(object sender, RoutedEventArgs e)
    {
        var action = sender is MenuItem item ? item.Header : ((Button)sender).Content;
        ActionPreview.Text = $"Selected action: {action}";
    }

    private void TwitterButton_OnClick(object sender, RoutedEventArgs e)
        => Link.OpenInBrowser("https://twitter.com/James_Willock");
}
