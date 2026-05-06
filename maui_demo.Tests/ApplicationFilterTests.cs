using maui_demo.Models;
using maui_demo.Services;

namespace maui_demo.Tests;

public sealed class ApplicationFilterTests
{
    private static readonly IReadOnlyList<PermitApplication> SeedData = new List<PermitApplication>
    {
        new() { Id = "1", ReferenceNumber = "NPM-2025-0041", CompanyName = "Aramlco Gulf Operations Ltd.", BlockNumber = "UAE-BLK-07", Status = ApplicationStatus.Issued },
        new() { Id = "2", ReferenceNumber = "NPM-2025-0058", CompanyName = "Ruwais Energy Corporation",    BlockNumber = "UAE-BLK-12", Status = ApplicationStatus.AuthorityApproval },
        new() { Id = "3", ReferenceNumber = "NPM-2025-0063", CompanyName = "Emirates Petroleum Resources", BlockNumber = "UAE-BLK-03", Status = ApplicationStatus.UnderReview },
        new() { Id = "4", ReferenceNumber = "NPM-2025-0071", CompanyName = "Gulf Petroleum Holdings LLC",  BlockNumber = "UAE-BLK-09", Status = ApplicationStatus.Submitted },
        new() { Id = "5", ReferenceNumber = "NPM-2025-0039", CompanyName = "Al Noor Natural Resources Co.", BlockNumber = "UAE-BLK-15", Status = ApplicationStatus.Rejected },
    };

    [Fact]
    public void Filter_NoSearchNoFilter_ReturnsAllRecords()
    {
        var result = PermitApplicationFilter.Filter(SeedData, string.Empty, "All").ToList();

        Assert.Equal(5, result.Count);
    }

    [Fact]
    public void Filter_StatusFilter_Submitted_ReturnsOnlySubmitted()
    {
        var result = PermitApplicationFilter.Filter(SeedData, string.Empty, "Submitted").ToList();

        Assert.Single(result);
        Assert.Equal(ApplicationStatus.Submitted, result[0].Status);
    }

    [Fact]
    public void Filter_SearchByCompanyName_IsCaseInsensitive()
    {
        var result = PermitApplicationFilter.Filter(SeedData, "ruwais", "All").ToList();

        Assert.Single(result);
        Assert.Equal("NPM-2025-0058", result[0].ReferenceNumber);
    }

    [Fact]
    public void Filter_SearchAndStatusFilter_Combined_NarrowsResultsCorrectly()
    {
        var result = PermitApplicationFilter.Filter(SeedData, "BLK-03", "Under Review").ToList();

        Assert.Single(result);
        Assert.Equal("NPM-2025-0063", result[0].ReferenceNumber);
    }

    [Fact]
    public void Filter_SearchByBlockNumber_ReturnsMatch()
    {
        var result = PermitApplicationFilter.Filter(SeedData, "UAE-BLK-09", "All").ToList();

        Assert.Single(result);
        Assert.Equal("NPM-2025-0071", result[0].ReferenceNumber);
    }
}
