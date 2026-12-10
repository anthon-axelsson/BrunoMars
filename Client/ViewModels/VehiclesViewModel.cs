using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Interfaces;
using System.Linq;
using Client.DTOs;
using Core.Entities;
using Client.Extensions;
using Core.Specifications;

namespace Client.ViewModels;
//kopierad av ProductsViewModel (ändrat instanser av produkts till "vehicles")
public partial class VehiclesViewModel : ViewModelBase
{
    private readonly IGenericRepository<Vehicles>? _vehicleRepo;
    // private readonly IProductRepository? _vehicleRepo;
    private readonly MainWindowViewModel? _mainWindowViewModel;
    private string _vehicleId = string.Empty;

    [ObservableProperty]
    public partial bool ShowDialog { get; set; }

    [ObservableProperty]

    public partial string SearchValue { get; set; } = string.Empty;

    [ObservableProperty]
    public partial ObservableCollection<VehicleListDto> Vehicle { get; set; } = [];

    public VehiclesViewModel()
    {
        PageTitle = "Våra Fordon";
    }

    public VehiclesViewModel(IGenericRepository<Vehicles> repo, MainWindowViewModel mainWindowViewModel)
    {
        _mainWindowViewModel = mainWindowViewModel;
        _vehicleRepo = repo;
        PageTitle = "Våra Fordon";
        Init();
    }

    [RelayCommand]
    private async Task Search()
    {
        Console.WriteLine(SearchValue);
        await LoadVehicle();
    }

    [RelayCommand]
    private async Task Delete(string id)
    {
        try
        {
            _vehicleId = id;
            _mainWindowViewModel!.IsBusy = true;
            ShowDialog = true;
        }
        catch (Exception ex)
        {
            Console.Write(ex.Message);
        }
    }

    [RelayCommand]
    private async Task Confirm()
    {
        ShowDialog = false;
        _mainWindowViewModel!.IsBusy = false;
    }

    [RelayCommand]
    private void Cancel()
    {
        Console.WriteLine("Jasååå, du ångrar dig, fegis!");
        ShowDialog = false;
        _mainWindowViewModel!.IsBusy = false;
    }

    [RelayCommand]


    private async void Init()
    {
        await LoadVehicle();
    }

    private async Task LoadVehicle()
    {
        try
        {
            _mainWindowViewModel!.IsBusy = true;
            if (_vehicleRepo is not null)
            {
                var entities = await _vehicleRepo.ListAsync(new VehicleSpecification(SearchValue, null));
                Vehicle = new ObservableCollection<VehicleListDto>(entities.Select(p => p.MapTo()).ToList());
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            _mainWindowViewModel!.IsBusy = false;
        }
    }
}





