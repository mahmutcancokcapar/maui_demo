using System.Globalization;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace maui_demo.Converters;

public sealed class EqualityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var isActive = value?.ToString() == parameter?.ToString();

        if (targetType == typeof(Style))
        {
            if (Application.Current?.Resources.TryGetValue(isActive ? "FilterChipActiveStyle" : "FilterChipStyle", out var style) == true)
                return style!;
        }

        return isActive;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
