using System.Globalization;
using System.Windows.Data;

namespace MaterialDesignThemes.Wpf.Converters.Internal;

public sealed class GridSplitterDirectionConverter : IMultiValueConverter
{
    public static readonly GridSplitterDirectionConverter Instance = new();

    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        // Match GridSplitter's Auto direction, including stretch-aligned splitters.
        if (values[0] is GridResizeDirection direction && direction != GridResizeDirection.Auto)
            return direction;
        if (values[1] is not HorizontalAlignment.Stretch)
            return GridResizeDirection.Columns;
        if (values[2] is not VerticalAlignment.Stretch)
            return GridResizeDirection.Rows;
        return values[3] is double width && values[4] is double height && width > height
            ? GridResizeDirection.Rows : GridResizeDirection.Columns;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
