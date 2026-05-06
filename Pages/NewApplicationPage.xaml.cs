using maui_demo.Models;
using maui_demo.ViewModels;

namespace maui_demo.Pages;

public partial class NewApplicationPage : ContentPage
{
    private readonly NewApplicationViewModel _viewModel;

    public NewApplicationPage(NewApplicationViewModel viewModel)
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

    private void OnExplorationTapped(object? sender, TappedEventArgs e)
        => _viewModel.SelectType(PermitType.ExplorationLicense);

    private void OnProductionTapped(object? sender, TappedEventArgs e)
        => _viewModel.SelectType(PermitType.ProductionLicense);

    private void OnTransferTapped(object? sender, TappedEventArgs e)
        => _viewModel.SelectType(PermitType.TransferOfRights);
}
