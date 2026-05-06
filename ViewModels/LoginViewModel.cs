using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace maui_demo.ViewModels;

public sealed partial class LoginViewModel : BaseViewModel
{
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SignInCommand))]
    private string _email = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SignInCommand))]
    private string _password = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    private bool CanSignIn => !IsBusy && !string.IsNullOrWhiteSpace(Email) && !string.IsNullOrWhiteSpace(Password);

    [RelayCommand(CanExecute = nameof(CanSignIn))]
    private async Task SignInAsync()
    {
        ErrorMessage = string.Empty;
        IsBusy = true;

        try
        {
            await Task.Delay(800);

            if (Email.Trim().Equals("admin@npms.ae", StringComparison.OrdinalIgnoreCase) && Password == "password123")
            {
                await Shell.Current.GoToAsync("//dashboard");
            }
            else
            {
                ErrorMessage = "Invalid credentials. Please try again.";
            }
        }
        finally
        {
            IsBusy = false;
        }
    }
}
