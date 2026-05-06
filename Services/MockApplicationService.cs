using maui_demo.Models;

namespace maui_demo.Services;

public sealed class MockApplicationService : IApplicationService
{
    private readonly List<PermitApplication> _applications = new()
    {
        new PermitApplication
        {
            Id = "1",
            ReferenceNumber = "NPM-2025-0041",
            Type = PermitType.ExplorationLicense,
            BlockNumber = "UAE-BLK-07",
            CompanyName = "Aramlco Gulf Operations Ltd.",
            ContactEmail = "permits@aramlco-gulf.ae",
            AreaKm2 = 1240.5,
            Location = "Abu Dhabi Offshore, Zone C",
            SubmittedAt = DateTimeOffset.Now.AddDays(-45),
            Status = ApplicationStatus.Issued,
            StatusNote = "License issued. Exploration activities may commence per agreed schedule.",
            DocumentCount = 7
        },
        new PermitApplication
        {
            Id = "2",
            ReferenceNumber = "NPM-2025-0058",
            Type = PermitType.ProductionLicense,
            BlockNumber = "UAE-BLK-12",
            CompanyName = "Ruwais Energy Corporation",
            ContactEmail = "regulatory@ruwais-energy.ae",
            AreaKm2 = 875.0,
            Location = "Al Dhafra Region, Block 12",
            SubmittedAt = DateTimeOffset.Now.AddDays(-30),
            Status = ApplicationStatus.AuthorityApproval,
            StatusNote = "Application forwarded to Ministry of Energy for final approval.",
            DocumentCount = 9
        },
        new PermitApplication
        {
            Id = "3",
            ReferenceNumber = "NPM-2025-0063",
            Type = PermitType.ExplorationLicense,
            BlockNumber = "UAE-BLK-03",
            CompanyName = "Emirates Petroleum Resources",
            ContactEmail = "compliance@ep-resources.ae",
            AreaKm2 = 540.0,
            Location = "Sharjah Onshore, Northern Sector",
            SubmittedAt = DateTimeOffset.Now.AddDays(-22),
            Status = ApplicationStatus.UnderReview,
            StatusNote = "Technical review in progress. Environmental assessment pending.",
            DocumentCount = 5
        },
        new PermitApplication
        {
            Id = "4",
            ReferenceNumber = "NPM-2025-0071",
            Type = PermitType.TransferOfRights,
            BlockNumber = "UAE-BLK-09",
            CompanyName = "Gulf Petroleum Holdings LLC",
            ContactEmail = "legal@gulf-ph.ae",
            AreaKm2 = 310.0,
            Location = "Dubai Offshore, Sector 4",
            SubmittedAt = DateTimeOffset.Now.AddDays(-18),
            Status = ApplicationStatus.Submitted,
            StatusNote = "Application received and queued for initial review.",
            DocumentCount = 4
        },
        new PermitApplication
        {
            Id = "5",
            ReferenceNumber = "NPM-2025-0039",
            Type = PermitType.ProductionLicense,
            BlockNumber = "UAE-BLK-15",
            CompanyName = "Al Noor Natural Resources Co.",
            ContactEmail = "ops@al-noor-nr.ae",
            AreaKm2 = 2100.0,
            Location = "Abu Dhabi Onshore, Southern Region",
            SubmittedAt = DateTimeOffset.Now.AddDays(-60),
            Status = ApplicationStatus.Rejected,
            StatusNote = "Application rejected due to incomplete geological survey data. Re-application permitted after 90 days.",
            DocumentCount = 6
        },
        new PermitApplication
        {
            Id = "6",
            ReferenceNumber = "NPM-2025-0079",
            Type = PermitType.ExplorationLicense,
            BlockNumber = "UAE-BLK-21",
            CompanyName = "Desert Horizon Energy Ltd.",
            ContactEmail = "permits@desert-horizon.ae",
            AreaKm2 = 690.0,
            Location = "Fujairah Coastal Zone",
            SubmittedAt = DateTimeOffset.Now.AddDays(-10),
            Status = ApplicationStatus.Submitted,
            StatusNote = "Application received. Awaiting assignment to review officer.",
            DocumentCount = 5
        },
        new PermitApplication
        {
            Id = "7",
            ReferenceNumber = "NPM-2025-0034",
            Type = PermitType.ProductionLicense,
            BlockNumber = "UAE-BLK-05",
            CompanyName = "Crescent Upstream Operations",
            ContactEmail = "regulatory@crescent-ops.ae",
            AreaKm2 = 1560.0,
            Location = "Abu Dhabi Offshore, Zone A",
            SubmittedAt = DateTimeOffset.Now.AddDays(-75),
            Status = ApplicationStatus.Issued,
            StatusNote = "Production license issued. Operations commenced Q1 2025.",
            DocumentCount = 11
        },
        new PermitApplication
        {
            Id = "8",
            ReferenceNumber = "NPM-2025-0085",
            Type = PermitType.TransferOfRights,
            BlockNumber = "UAE-BLK-18",
            CompanyName = "Masdar Oil & Gas Ventures",
            ContactEmail = "compliance@masdar-og.ae",
            AreaKm2 = 420.0,
            Location = "Ras Al Khaimah Onshore",
            SubmittedAt = DateTimeOffset.Now.AddDays(-8),
            Status = ApplicationStatus.UnderReview,
            StatusNote = "Transfer documentation under legal review.",
            DocumentCount = 8
        },
        new PermitApplication
        {
            Id = "9",
            ReferenceNumber = "NPM-2025-0091",
            Type = PermitType.ExplorationLicense,
            BlockNumber = "UAE-BLK-28",
            CompanyName = "Falcon Resources International",
            ContactEmail = "ops@falcon-resources.ae",
            AreaKm2 = 780.0,
            Location = "Umm Al Quwain Offshore",
            SubmittedAt = DateTimeOffset.Now.AddDays(-3),
            Status = ApplicationStatus.Submitted,
            StatusNote = "Application received and logged.",
            DocumentCount = 3
        },
        new PermitApplication
        {
            Id = "10",
            ReferenceNumber = "NPM-2025-0044",
            Type = PermitType.ProductionLicense,
            BlockNumber = "UAE-BLK-11",
            CompanyName = "Sahara Petroleum UAE",
            ContactEmail = "legal@sahara-uae.ae",
            AreaKm2 = 1890.0,
            Location = "Al Ain Region, Eastern Block",
            SubmittedAt = DateTimeOffset.Now.AddDays(-52),
            Status = ApplicationStatus.AuthorityApproval,
            StatusNote = "Pending final sign-off from Federal Authority for Natural Resources.",
            DocumentCount = 10
        }
    };

    private readonly AppUser _currentUser = new()
    {
        FullName = "Mahmut Can Çokçapar",
        Role = "Senior Compliance Officer",
        Email = "admin@npms.ae",
        Department = "Regulatory Affairs"
    };

    public Task<IReadOnlyList<PermitApplication>> GetApplicationsAsync()
    {
        return Task.FromResult<IReadOnlyList<PermitApplication>>(_applications.AsReadOnly());
    }

    public Task<PermitApplication?> GetByIdAsync(string id)
    {
        return Task.FromResult(_applications.FirstOrDefault(a => a.Id == id));
    }

    public Task<DashboardStats> GetStatsAsync()
    {
        var stats = new DashboardStats
        {
            ActivePermits = _applications.Count(a => a.Status == ApplicationStatus.Issued),
            PendingReview = _applications.Count(a => a.Status == ApplicationStatus.Submitted || a.Status == ApplicationStatus.UnderReview),
            Approved = _applications.Count(a => a.Status == ApplicationStatus.AuthorityApproval),
            Rejected = _applications.Count(a => a.Status == ApplicationStatus.Rejected),
            TotalApplications = _applications.Count
        };
        return Task.FromResult(stats);
    }

    public Task<AppUser> GetCurrentUserAsync()
    {
        return Task.FromResult(_currentUser);
    }

    public Task<PermitApplication> SubmitApplicationAsync(PermitType type, string blockNumber, string location, double areaKm2)
    {
        var index = _applications.Count + 1;
        var application = new PermitApplication
        {
            Id = Guid.NewGuid().ToString(),
            ReferenceNumber = $"NPM-2025-{(100 + index):D4}",
            Type = type,
            BlockNumber = blockNumber,
            CompanyName = _currentUser.FullName,
            ContactEmail = _currentUser.Email,
            AreaKm2 = areaKm2,
            Location = location,
            SubmittedAt = DateTimeOffset.Now,
            Status = ApplicationStatus.Submitted,
            StatusNote = "Application received and queued for initial review.",
            DocumentCount = 0
        };

        _applications.Insert(0, application);
        return Task.FromResult(application);
    }
}
