using maui_demo.ViewModels;

namespace maui_demo.Pages;

public partial class ApplicationsPage : ContentPage
{
    private readonly ApplicationsViewModel _viewModel;

    public ApplicationsPage(ApplicationsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;

        FabButton.Pressed += async (s, e) =>
            await FabButton.ScaleToAsync(0.85, 80, Easing.CubicIn);

        FabButton.Released += async (s, e) =>
            await FabButton.ScaleToAsync(1.0, 130, Easing.SpringOut);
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

