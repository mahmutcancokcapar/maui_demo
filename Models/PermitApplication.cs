namespace maui_demo.Models;

public enum PermitType
{
    ExplorationLicense,
    ProductionLicense,
    TransferOfRights
}

public sealed class PermitApplication
{
    public string Id { get; init; } = Guid.NewGuid().ToString();
    public string ReferenceNumber { get; init; } = string.Empty;
    public PermitType Type { get; init; }
    public string BlockNumber { get; init; } = string.Empty;
    public string CompanyName { get; init; } = string.Empty;
    public string ContactEmail { get; init; } = string.Empty;
    public double AreaKm2 { get; init; }
    public string Location { get; init; } = string.Empty;
    public DateTimeOffset SubmittedAt { get; init; }
    public ApplicationStatus Status { get; set; }
    public string StatusNote { get; set; } = string.Empty;
    public int DocumentCount { get; init; }
}
