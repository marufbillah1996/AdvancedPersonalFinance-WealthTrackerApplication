using System.Globalization;

namespace MauiApp.Converters;

public class AccountTypeToIconConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value?.ToString() switch
        {
            "Checking"   => "🏦",
            "Savings"    => "💰",
            "Credit"     => "💳",
            "Investment" => "📈",
            "Cash"       => "💵",
            _            => "💼"
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
