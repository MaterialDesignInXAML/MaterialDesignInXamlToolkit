using System.Globalization;
using System.Windows.Data;

namespace MaterialDesignThemes.Wpf.Converters;

public class SnackbarActionButtonPlacementModeConverter : IMultiValueConverter
{
    public static readonly SnackbarActionButtonPlacementModeConverter Instance = new();
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values is not [SnackbarActionButtonPlacementMode mode, double inlineMaxHeight, double actualHeight, ..])
        {
            return DependencyProperty.UnsetValue;
        }

        return mode switch
        {
            SnackbarActionButtonPlacementMode.Auto when actualHeight <= inlineMaxHeight => Dock.Right,
            SnackbarActionButtonPlacementMode.Auto => Dock.Bottom,
            SnackbarActionButtonPlacementMode.Inline => Dock.Right,
            SnackbarActionButtonPlacementMode.SeparateLine => Dock.Bottom,
            _ => Dock.Right
        };
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) => throw new InvalidOperationException();
}
