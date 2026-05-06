using System.Globalization;
using maui_demo.Models;
using Microsoft.Maui.Controls;

namespace maui_demo.Converters;

public sealed class StatusToStringConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is ApplicationStatus status)
        {
            return status switch
            {
                ApplicationStatus.Submitted => "Submitted",
                ApplicationStatus.UnderReview => "Under Review",
                ApplicationStatus.AuthorityApproval => "Auth. Approval",
                ApplicationStatus.Issued => "Issued",
                ApplicationStatus.Rejected => "Rejected",
                _ => "Unknown"
            };
        }
        return "Unknown";
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
