using System.Globalization;
using maui_demo.Models;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace maui_demo.Converters;

public sealed class StatusToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is ApplicationStatus status)
        {
            return status switch
            {
                ApplicationStatus.Submitted => Color.FromArgb("#3498DB"),
                ApplicationStatus.UnderReview => Color.FromArgb("#F39C12"),
                ApplicationStatus.AuthorityApproval => Color.FromArgb("#9B59B6"),
                ApplicationStatus.Issued => Color.FromArgb("#2ECC71"),
                ApplicationStatus.Rejected => Color.FromArgb("#E74C3C"),
                _ => Color.FromArgb("#64748B")
            };
        }
        return Color.FromArgb("#64748B");
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
