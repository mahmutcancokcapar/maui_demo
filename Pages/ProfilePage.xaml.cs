using maui_demo.ViewModels;

namespace maui_demo.Pages;

public partial class ProfilePage : ContentPage
{
    private readonly ProfileViewModel _viewModel;

    public ProfilePage(ProfileViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        Opacity = 0;
        TranslationY = 14;
        base.OnAppearing();
        _viewModel.LoadCommand.Execute(null);

        await Task.WhenAll(
            this.FadeToAsync(1, 220),
            this.TranslateToAsync(0, 0, 220, Easing.CubicOut));
    }
}
