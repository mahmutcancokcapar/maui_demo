using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using maui_demo.Models;
using maui_demo.Services;

namespace maui_demo.ViewModels;

[QueryProperty(nameof(ApplicationId), "ApplicationId")]
public sealed partial class ApplicationDetailViewModel : BaseViewModel
{
    private readonly IApplicationService _applicationService;

    [ObservableProperty]
    private string _applicationId = string.Empty;

    [ObservableProperty]
    private PermitApplication? _application;

    [ObservableProperty]
    private int _currentStepIndex;

    public ObservableCollection<string> Documents { get; } = new();

    private static readonly string[] StepLabels =
    {
        "Submitted",
        "Under Review",
        "Authority Approval",
        "License Issued"
    };

    public string[] Steps => StepLabels;

    public ApplicationDetailViewModel(IApplicationService applicationService)
    {
        _applicationService = applicationService;
        Title = "Application Detail";
    }

    partial void OnApplicationIdChanged(string value) => _ = LoadAsync();

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (string.IsNullOrEmpty(ApplicationId) || IsBusy)
            return;

        IsBusy = true;

        try
        {
            Application = await _applicationService.GetByIdAsync(ApplicationId);

            if (Application is null)
                return;

            CurrentStepIndex = Application.Status switch
            {
                ApplicationStatus.Submitted => 0,
                ApplicationStatus.UnderReview => 1,
                ApplicationStatus.AuthorityApproval => 2,
                ApplicationStatus.Issued => 3,
                ApplicationStatus.Rejected => 0,
                _ => 0
            };

            Documents.Clear();
            for (var i = 1; i <= Application.DocumentCount; i++)
            {
                var suffix = i switch
                {
                    1 => "Application Form",
                    2 => "Geological Survey Report",
                    3 => "Environmental Impact Assessment",
                    4 => "Financial Guarantee",
                    5 => "Company Registration",
                    6 => "Technical Qualification",
                    7 => "Site Coordinates",
                    8 => "Legal Authorization",
                    9 => "Ministry Clearance",
                    10 => "HSE Compliance Certificate",
                    _ => $"Supporting Document {i}"
                };
                Documents.Add(suffix);
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task GoBackAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
