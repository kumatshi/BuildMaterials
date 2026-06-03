using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using BuildMaterials.Models;

namespace BuildMaterials.Converters;

public class RowColorConverter : IValueConverter
{
    public static readonly Brush DiscountBackgroundBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F4A460")!);
    public static readonly Brush DefaultBackgroundBrush = Brushes.White;

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is ProductItem p && p.IsDiscountActive)
            return DiscountBackgroundBrush;
        return DefaultBackgroundBrush;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}