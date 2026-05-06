using maui_demo.Models;
using maui_demo.Services;

namespace maui_demo.Tests;

// Locks the seed data set — catches any accidental change to reference numbers,
// record count or status distribution before it surfaces in a demo.
public sealed class GoldenApplicationDataTests
{
    private readonly IApplicationService _sut = new MockApplicationService();

    private static readonly string[] ExpectedReferenceNumbers =
    [
        "NPM-2025-0041",
        "NPM-2025-0058",
        "NPM-2025-0063",
        "NPM-2025-0071",
        "NPM-2025-0039",
        "NPM-2025-0079",
        "NPM-2025-0034",
        "NPM-2025-0085",
        "NPM-2025-0091",
        "NPM-2025-0044",
    ];

    [Fact]
    public async Task GetApplicationsAsync_GoldenSnapshot_ReferenceNumbersMatchExpected()
    {
        var apps = await _sut.GetApplicationsAsync();
        var actual = apps.Select(a => a.ReferenceNumber).ToArray();

        Assert.Equal(ExpectedReferenceNumbers, actual);
    }

    [Fact]
    public async Task GetApplicationsAsync_GoldenSnapshot_HasExactlyTenRecords()
    {
        var apps = await _sut.GetApplicationsAsync();

        Assert.Equal(10, apps.Count);
    }

    [Fact]
    public async Task GetApplicationsAsync_GoldenSnapshot_StatusDistributionIsCorrect()
    {
        var apps = await _sut.GetApplicationsAsync();

        Assert.Equal(2, apps.Count(a => a.Status == ApplicationStatus.Issued));
        Assert.Equal(2, apps.Count(a => a.Status == ApplicationStatus.AuthorityApproval));
        Assert.Equal(2, apps.Count(a => a.Status == ApplicationStatus.UnderReview));
        Assert.Equal(3, apps.Count(a => a.Status == ApplicationStatus.Submitted));
        Assert.Equal(1, apps.Count(a => a.Status == ApplicationStatus.Rejected));
    }
}
