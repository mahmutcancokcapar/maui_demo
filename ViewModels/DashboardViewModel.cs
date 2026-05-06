using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using maui_demo.Models;
using maui_demo.Services;

namespace maui_demo.ViewModels;

public sealed partial class DashboardViewModel : BaseViewModel
{
    private readonly IApplicationService _applicationService;

    [ObservableProperty]
    private DashboardStats _stats = new();

    [ObservableProperty]
    private string _welcomeMessage = string.Empty;

    [ObservableProperty]
    private string _userRole = string.Empty;

    public ObservableCollection<PermitApplication> RecentApplications { get; } = new();

    public DashboardViewModel(IApplicationService applicationService)
    {
        _applicationService = applicationService;
        Title = "Dashboard";
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;

        try
        {
            await Task.Delay(650);

            var user = await _applicationService.GetCurrentUserAsync();
            WelcomeMessage = $"Welcome, {user.FullName}";
            UserRole = user.Role;

            Stats = await _applicationService.GetStatsAsync();

            var applications = await _applicationService.GetApplicationsAsync();
            RecentApplications.Clear();

            foreach (var app in applications.Take(4))
                RecentApplications.Add(app);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ViewApplicationAsync(PermitApplication application)
    {
        await Shell.Current.GoToAsync("applicationdetail", new Dictionary<string, object>
        {
            { "ApplicationId", application.Id }
        });
    }
}
