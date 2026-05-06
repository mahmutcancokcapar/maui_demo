using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using maui_demo.Models;
using maui_demo.Services;

namespace maui_demo.ViewModels;

public sealed partial class ProfileViewModel : BaseViewModel
{
    private readonly IApplicationService _applicationService;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(UserInitials))]
    private AppUser _user = new();

    public string UserInitials => string.IsNullOrEmpty(User.FullName)
        ? "?"
        : string.Concat(User.FullName.Split(' ').Where(w => w.Length > 0).Take(2).Select(w => w[0]));

    public ProfileViewModel(IApplicationService applicationService)
    {
        _applicationService = applicationService;
        Title = "Profile";
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        User = await _applicationService.GetCurrentUserAsync();
    }

    [RelayCommand]
    private async Task SignOutAsync()
    {
        await Shell.Current.GoToAsync("//login");
    }
}
