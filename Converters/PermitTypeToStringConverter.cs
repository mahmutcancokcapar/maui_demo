using System.Globalization;
using maui_demo.Models;
using Microsoft.Maui.Controls;

namespace maui_demo.Converters;

public sealed class PermitTypeToStringConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is PermitType type)
        {
            return type switch
            {
                PermitType.ExplorationLicense => "Exploration License",
                PermitType.ProductionLicense => "Production License",
                PermitType.TransferOfRights => "Transfer of Rights",
                _ => "Unknown"
            };
        }
        return "Unknown";
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
