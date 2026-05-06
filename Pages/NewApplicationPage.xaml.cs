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

    private void OnExplorationTapped(object? sender, TappedEventArgs e)
        => _viewModel.SelectType(PermitType.ExplorationLicense);

    private void OnProductionTapped(object? sender, TappedEventArgs e)
        => _viewModel.SelectType(PermitType.ProductionLicense);

    private void OnTransferTapped(object? sender, TappedEventArgs e)
        => _viewModel.SelectType(PermitType.TransferOfRights);
}
