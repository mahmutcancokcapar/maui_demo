using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using maui_demo.Models;
using maui_demo.Services;

namespace maui_demo.ViewModels;

public sealed partial class NewApplicationViewModel : BaseViewModel
{
    private readonly IApplicationService _applicationService;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsStep1))]
    [NotifyPropertyChangedFor(nameof(IsStep2))]
    [NotifyPropertyChangedFor(nameof(IsStep3))]
    [NotifyPropertyChangedFor(nameof(IsStep2OrMore))]
    [NotifyPropertyChangedFor(nameof(CanGoBack))]
    [NotifyPropertyChangedFor(nameof(CanGoNext))]
    [NotifyCanExecuteChangedFor(nameof(NextCommand))]
    [NotifyCanExecuteChangedFor(nameof(BackCommand))]
    private int _currentStep = 1;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(NextCommand))]
    private PermitType _selectedType = PermitType.ExplorationLicense;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(NextCommand))]
    private string _blockNumber = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(NextCommand))]
    private string _location = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(NextCommand))]
    private string _areaText = string.Empty;

    [ObservableProperty]
    private bool _submitted;

    public bool IsStep1 => CurrentStep == 1;
    public bool IsStep2 => CurrentStep == 2;
    public bool IsStep3 => CurrentStep == 3;
    public bool IsStep2OrMore => CurrentStep >= 2;
    public bool CanGoBack => CurrentStep > 1;

    public bool CanGoNext => CurrentStep switch
    {
        1 => true,
        2 => !string.IsNullOrWhiteSpace(BlockNumber) && !string.IsNullOrWhiteSpace(Location) && !string.IsNullOrWhiteSpace(AreaText),
        _ => false
    };

    public string SelectedTypeDisplayName => SelectedType switch
    {
        PermitType.ExplorationLicense => "Exploration License",
        PermitType.ProductionLicense => "Production License",
        PermitType.TransferOfRights => "Transfer of Rights",
        _ => string.Empty
    };

    public NewApplicationViewModel(IApplicationService applicationService)
    {
        _applicationService = applicationService;
        Title = "New Application";
    }

    [RelayCommand(CanExecute = nameof(CanGoNext))]
    private void Next()
    {
        if (CurrentStep < 3)
            CurrentStep++;
    }

    [RelayCommand(CanExecute = nameof(CanGoBack))]
    private void Back()
    {
        if (CurrentStep > 1)
            CurrentStep--;
    }

    [RelayCommand]
    private async Task SubmitAsync()
    {
        if (IsBusy)
            return;

        IsBusy = true;

        try
        {
            _ = double.TryParse(AreaText, out var area);
            await _applicationService.SubmitApplicationAsync(SelectedType, BlockNumber.Trim(), Location.Trim(), area);
            await Shell.Current.GoToAsync("..");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    public void SelectType(PermitType type)
    {
        SelectedType = type;
        OnPropertyChanged(nameof(SelectedTypeDisplayName));
    }
}
