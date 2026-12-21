using System.Globalization;

namespace MOVIE.Converters;

public class BoolToBgConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var isSelected = value is bool b && b;
        var selected = Application.Current?.Resources["SurfaceAlt"] as Color ?? Color.FromArgb("#232327");
        var unselected = Colors.Transparent;
        return isSelected ? selected : unselected;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}