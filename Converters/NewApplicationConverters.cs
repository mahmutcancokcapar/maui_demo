using System.Globalization;
using maui_demo.Models;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace maui_demo.Converters;

public sealed class TypeBorderConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is PermitType selected && Enum.TryParse<PermitType>(parameter?.ToString(), out var target))
            return selected == target ? Color.FromArgb("#E8A020") : Color.FromArgb("#E2E8F0");

        return Color.FromArgb("#E2E8F0");
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public sealed class TypeRadioFillConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is PermitType selected && Enum.TryParse<PermitType>(parameter?.ToString(), out var target))
            return selected == target ? Color.FromArgb("#E8A020") : Colors.Transparent;

        return Colors.Transparent;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public sealed class BoolToStepColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b && b ? Color.FromArgb("#E8A020") : Color.FromArgb("#CBD5E1");

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}

public sealed class BoolToStepTextColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b && b ? Color.FromArgb("#E8A020") : Color.FromArgb("#94A3B8");

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
