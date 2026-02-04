using kursdb.Model;
using kursdb.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kursdb.ViewModels
{
    class ClientRentalsViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private ObservableCollection<Client> _clients = [];
        private Client? _selectedClient;
        private ObservableCollection<ClientRentalDto> _rentals = [];

        public ObservableCollection<Client> Clients
        {
            get => _clients;
            set { _clients = value; OnPropertyChanged(); }
        }

        public Client? SelectedClient
        {
            get => _selectedClient;
            set { _selectedClient = value; OnPropertyChanged(); }
        }

        public ObservableCollection<ClientRentalDto> Rentals
        {
            get => _rentals;
            set { _rentals = value; OnPropertyChanged(); }
        }

        public RelayCommand SearchCommand { get; }

        public ClientRentalsViewModel(IDataService dataService)
        {
            _dataService = dataService;
            SearchCommand = new RelayCommand(LoadData);
            LoadClients();
        }

        private async void LoadClients()
        {
            Clients = new ObservableCollection<Client>(await _dataService.GetAllClientsAsync());
        }

        private async void LoadData()
        {
            if (SelectedClient != null)
            {
                Rentals = new ObservableCollection<ClientRentalDto>(
                    await _dataService.GetClientRentalsAsync(SelectedClient.Id));
            }
        }
    }
}
