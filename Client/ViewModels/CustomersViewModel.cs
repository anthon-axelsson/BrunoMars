using System.Collections.ObjectModel;
using Client.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Client.ViewModels
{
    public partial class CustomersViewModel : ViewModelBase
    {
        [ObservableProperty]
        public partial ObservableCollection<CustomersListDto> Customers { get; set; } = [];
    }
}
