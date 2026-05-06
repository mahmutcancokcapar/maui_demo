using maui_demo.ViewModels;

namespace maui_demo.Pages;

public partial class LoginPage : ContentPage
{
    private readonly LoginViewModel _viewModel;

    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        LogoSection.Opacity = 0;
        LogoSection.TranslationY = -24;
        FormSection.Opacity = 0;
        FormSection.TranslationY = 20;

        base.OnAppearing();

        await Task.WhenAll(
            LogoSection.FadeToAsync(1, 280, Easing.CubicOut),
            LogoSection.TranslateToAsync(0, 0, 280, Easing.CubicOut));

        await Task.WhenAll(
            FormSection.FadeToAsync(1, 260, Easing.CubicOut),
            FormSection.TranslateToAsync(0, 0, 260, Easing.CubicOut));
    }
}

