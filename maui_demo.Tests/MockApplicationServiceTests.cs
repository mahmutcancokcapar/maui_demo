using maui_demo.Models;
using maui_demo.Services;

namespace maui_demo.Tests;

public sealed class MockApplicationServiceTests
{
    private readonly IApplicationService _sut = new MockApplicationService();

    [Fact]
    public async Task GetStatsAsync_ActivePermits_EqualsIssuedCount()
    {
        var apps = await _sut.GetApplicationsAsync();
        var expected = apps.Count(a => a.Status == ApplicationStatus.Issued);

        var stats = await _sut.GetStatsAsync();

        Assert.Equal(expected, stats.ActivePermits);
    }

    [Fact]
    public async Task GetStatsAsync_PendingReview_EqualsSubmittedPlusUnderReview()
    {
        var apps = await _sut.GetApplicationsAsync();
        var expected = apps.Count(a =>
            a.Status == ApplicationStatus.Submitted ||
            a.Status == ApplicationStatus.UnderReview);

        var stats = await _sut.GetStatsAsync();

        Assert.Equal(expected, stats.PendingReview);
    }

    [Fact]
    public async Task SubmitApplicationAsync_ReturnsNewRecord_WithSubmittedStatus()
    {
        var result = await _sut.SubmitApplicationAsync(
            PermitType.ExplorationLicense,
            blockNumber: "UAE-BLK-99",
            location: "Test Location",
            areaKm2: 500.0);

        Assert.Equal(ApplicationStatus.Submitted, result.Status);
        Assert.Equal("UAE-BLK-99", result.BlockNumber);
        Assert.Equal("Test Location", result.Location);
        Assert.False(string.IsNullOrWhiteSpace(result.ReferenceNumber));
    }
}
