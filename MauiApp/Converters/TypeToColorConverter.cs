using System.Globalization;

namespace MauiApp.Converters;

public class TypeToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value?.ToString() switch
        {
            "Income"   => Color.FromArgb("#10B981"),
            "Expense"  => Color.FromArgb("#EF4444"),
            "Transfer" => Color.FromArgb("#F59E0B"),
            _          => Color.FromArgb("#6B7280")
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
