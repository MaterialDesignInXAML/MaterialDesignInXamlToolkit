using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using MaterialDesign3Demo.Domain;
using MaterialDesignThemes.Wpf;

namespace MaterialDesign3Demo;

public partial class Lists
{
    public Lists()
    {
        DataContext = new ListsAndGridsViewModel();
        InitializeComponent();
    }

    private ListSortDirectionIndicator? _sortedIndicator;

    private void SortColumn(object sender, RoutedEventArgs e)
    {
        var header = (GridViewColumnHeader)sender;
        var indicator = ((StackPanel)header.Content).Children.OfType<ListSortDirectionIndicator>().Single();
        var direction = indicator.ListSortDirection == ListSortDirection.Ascending
            ? ListSortDirection.Descending
            : ListSortDirection.Ascending;
        using (SortableList.Items.DeferRefresh())
        {
            SortDescriptionCollection sort = SortableList.Items.SortDescriptions;
            sort.Clear();
            sort.Add(new SortDescription((string)header.Tag, direction));
        }
        if (_sortedIndicator != null) _sortedIndicator.ListSortDirection = null;
        indicator.ListSortDirection = direction;
        _sortedIndicator = indicator;
    }

    private void ResizeList(object sender, DragDeltaEventArgs e)
        => SortableList.Height = Math.Max(110, Math.Min(420, SortableList.Height + e.VerticalChange));
}