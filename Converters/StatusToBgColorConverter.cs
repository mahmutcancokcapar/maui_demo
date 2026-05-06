using System.Globalization;
using maui_demo.Models;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace maui_demo.Converters;

public sealed class StatusToBgColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is ApplicationStatus status)
        {
            return status switch
            {
                ApplicationStatus.Submitted => Color.FromArgb("#EBF5FB"),
                ApplicationStatus.UnderReview => Color.FromArgb("#FEF9E7"),
                ApplicationStatus.AuthorityApproval => Color.FromArgb("#F5EEF8"),
                ApplicationStatus.Issued => Color.FromArgb("#EAFAF1"),
                ApplicationStatus.Rejected => Color.FromArgb("#FDEDEC"),
                _ => Color.FromArgb("#F1F5F9")
            };
        }
        return Color.FromArgb("#F1F5F9");
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
