using maui_demo.Models;

namespace maui_demo.Services;

public static class PermitApplicationFilter
{
    public static IEnumerable<PermitApplication> Filter(
        IEnumerable<PermitApplication> apps,
        string searchText,
        string activeFilter)
    {
        var filtered = apps;

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            filtered = filtered.Where(a =>
                a.ReferenceNumber.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                a.CompanyName.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                a.BlockNumber.Contains(searchText, StringComparison.OrdinalIgnoreCase));
        }

        filtered = activeFilter switch
        {
            "Submitted"          => filtered.Where(a => a.Status == ApplicationStatus.Submitted),
            "Under Review"       => filtered.Where(a => a.Status == ApplicationStatus.UnderReview),
            "Authority Approval" => filtered.Where(a => a.Status == ApplicationStatus.AuthorityApproval),
            "Issued"             => filtered.Where(a => a.Status == ApplicationStatus.Issued),
            "Rejected"           => filtered.Where(a => a.Status == ApplicationStatus.Rejected),
            _                    => filtered
        };

        return filtered;
    }
}
