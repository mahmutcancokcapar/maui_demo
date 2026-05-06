using maui_demo.ViewModels;

namespace maui_demo.Pages;

public partial class DashboardPage : ContentPage
{
    private readonly DashboardViewModel _viewModel;

    public DashboardPage(DashboardViewModel viewModel)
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

        _ = PulseSkeletonAsync();

        await Task.WhenAll(
            this.FadeToAsync(1, 220),
            this.TranslateToAsync(0, 0, 220, Easing.CubicOut));
    }

    private async Task PulseSkeletonAsync()
    {
        while (_viewModel.IsBusy)
        {
            await SkeletonContainer.FadeToAsync(0.35, 480);
            if (!_viewModel.IsBusy) break;
            await SkeletonContainer.FadeToAsync(0.9, 480);
        }
        SkeletonContainer.Opacity = 1;
    }
}

