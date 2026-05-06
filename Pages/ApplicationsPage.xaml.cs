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
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.LoadCommand.Execute(null);
    }
}
