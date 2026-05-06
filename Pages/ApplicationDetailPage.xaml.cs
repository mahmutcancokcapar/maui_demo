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
}
