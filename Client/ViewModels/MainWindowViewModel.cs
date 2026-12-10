using Client.Factories;
using Client.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Client.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IPageViewFactory? _pageViewFactory;

    [ObservableProperty]
    public partial ViewModelBase CurrentView { get; set; } = new();

    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    public MainWindowViewModel() { }

    public MainWindowViewModel(IPageViewFactory pageViewFactory)
    {
        _pageViewFactory = pageViewFactory;
        GoToHome();
    }

    [RelayCommand]
    private void GoToHome() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.Home);
    [RelayCommand]
    private void GoToVehicles() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.Vehicles);
    [RelayCommand]
    private void GoToCustomers() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.Customers);
}
