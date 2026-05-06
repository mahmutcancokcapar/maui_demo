using System.Globalization;
using maui_demo.Models;
using Microsoft.Maui.Controls;

namespace maui_demo.Converters;

public sealed class StatusToIsRejectedConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is ApplicationStatus status && status == ApplicationStatus.Rejected;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
