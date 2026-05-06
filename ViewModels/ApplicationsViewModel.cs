using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using maui_demo.Models;
using maui_demo.Services;

namespace maui_demo.ViewModels;

public sealed partial class ApplicationsViewModel : BaseViewModel
{
    private readonly IApplicationService _applicationService;
    private IReadOnlyList<PermitApplication> _allApplications = Array.Empty<PermitApplication>();

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string _activeFilter = "All";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsSearchHidden))]
    private bool _isSearchVisible;

    public bool IsSearchHidden => !IsSearchVisible;

    [RelayCommand]
    private void ToggleSearch()
    {
        IsSearchVisible = !IsSearchVisible;
        if (!IsSearchVisible)
            SearchText = string.Empty;
    }

    public ObservableCollection<PermitApplication> Applications { get; } = new();

    public ApplicationsViewModel(IApplicationService applicationService)
    {
        _applicationService = applicationService;
        Title = "Applications";
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;

        try
        {
            _allApplications = await _applicationService.GetApplicationsAsync();
            ApplyFilter();
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void SetFilter(string filter)
    {
        ActiveFilter = filter;
        ApplyFilter();
    }

    partial void OnSearchTextChanged(string value) => ApplyFilter();

    private void ApplyFilter()
    {
        var filtered = _allApplications.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var term = SearchText.Trim().ToLower();
            filtered = filtered.Where(a =>
                a.ReferenceNumber.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                a.CompanyName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                a.BlockNumber.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        filtered = ActiveFilter switch
        {
            "Submitted" => filtered.Where(a => a.Status == ApplicationStatus.Submitted),
            "Under Review" => filtered.Where(a => a.Status == ApplicationStatus.UnderReview),
            "Authority Approval" => filtered.Where(a => a.Status == ApplicationStatus.AuthorityApproval),
            "Issued" => filtered.Where(a => a.Status == ApplicationStatus.Issued),
            "Rejected" => filtered.Where(a => a.Status == ApplicationStatus.Rejected),
            _ => filtered
        };

        Applications.Clear();
        foreach (var app in filtered)
            Applications.Add(app);
    }

    [RelayCommand]
    private async Task SelectApplicationAsync(PermitApplication application)
    {
        await Shell.Current.GoToAsync("applicationdetail", new Dictionary<string, object>
        {
            { "ApplicationId", application.Id }
        });
    }

    [RelayCommand]
    private async Task NewApplicationAsync()
    {
        await Shell.Current.GoToAsync("newapplication");
    }
}
