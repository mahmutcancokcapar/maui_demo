using maui_demo.Models;

namespace maui_demo.Services;

public interface IApplicationService
{
    Task<IReadOnlyList<PermitApplication>> GetApplicationsAsync();
    Task<PermitApplication?> GetByIdAsync(string id);
    Task<DashboardStats> GetStatsAsync();
    Task<AppUser> GetCurrentUserAsync();
    Task<PermitApplication> SubmitApplicationAsync(PermitType type, string blockNumber, string location, double areaKm2);
}
