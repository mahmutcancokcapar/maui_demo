namespace maui_demo.Models;

public sealed class DashboardStats
{
    public int ActivePermits { get; init; }
    public int PendingReview { get; init; }
    public int Approved { get; init; }
    public int Rejected { get; init; }
    public int TotalApplications { get; init; }
}
