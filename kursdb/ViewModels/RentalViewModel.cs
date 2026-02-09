using kursdb.Model;
using kursdb.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace kursdb.ViewModels
{
    class RentalViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private Client? _selectedClient;
        private AvailableMovieDto? _selectedMovie;
        private ObservableCollection<Client> _clients = [];
        private ObservableCollection<AvailableMovieDto> _movies = [];

        public ObservableCollection<Client> Clients
        {
            get => _clients;
            set { _clients = value; OnPropertyChanged(); }
        }

        public ObservableCollection<AvailableMovieDto> Movies
        {
            get => _movies;
            set { _movies = value; OnPropertyChanged(); }
        }

        public Client? SelectedClient
        {
            get => _selectedClient;
            set { _selectedClient = value; OnPropertyChanged(); }
        }

        public AvailableMovieDto? SelectedMovie
        {
            get => _selectedMovie;
            set { _selectedMovie = value; OnPropertyChanged(); }
        }

        public RelayCommand IssueCommand { get; }

        public RentalViewModel(IDataService dataService)
        {
            _dataService = dataService;
            IssueCommand = new RelayCommand(IssueAsync);
            LoadData();
        }

        private async void LoadData()
        {
            Clients = new ObservableCollection<Client>(await _dataService.GetAllClientsAsync());
            Movies = new ObservableCollection<AvailableMovieDto>(await _dataService.GetAvailableMoviesAsync());
        }

        private async void IssueAsync()
        {
            if (SelectedClient == null || SelectedMovie == null)
            {
                MessageBox.Show("Выберите клиента и фильм!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                await _dataService.IssueMovieAsync(SelectedClient.Id, SelectedMovie.Id);
                MessageBox.Show("Диск успешно выдан!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadData(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при выдаче: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
