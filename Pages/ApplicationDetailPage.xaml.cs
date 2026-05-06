using maui_demo.ViewModels;

namespace maui_demo.Pages;

public partial class ApplicationDetailPage : ContentPage
{
    private readonly ApplicationDetailViewModel _viewModel;

    public ApplicationDetailPage(ApplicationDetailViewModel viewModel)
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

        await Task.WhenAll(
            this.FadeToAsync(1, 220),
            this.TranslateToAsync(0, 0, 220, Easing.CubicOut));
    }
}
