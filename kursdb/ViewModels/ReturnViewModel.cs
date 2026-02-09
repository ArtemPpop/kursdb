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
    class ReturnViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private ActiveRentalDto? _selectedRental;
        private ObservableCollection<ActiveRentalDto> _rentals = [];

        public ObservableCollection<ActiveRentalDto> Rentals { get => _rentals; set { _rentals = value; OnPropertyChanged(); } }
        public ActiveRentalDto? SelectedRental { get => _selectedRental; set { _selectedRental = value; OnPropertyChanged(); } }

        public RelayCommand ReturnCommand { get; }
        public RelayCommand RefreshCommand { get; }

        public ReturnViewModel(IDataService dataService)
        {
            _dataService = dataService;
            ReturnCommand = new RelayCommand(ReturnAsync);
            RefreshCommand = new RelayCommand(LoadRentals);
            LoadRentals();
        }

        private async void LoadRentals()
        {
            Rentals = new ObservableCollection<ActiveRentalDto>(await _dataService.GetActiveRentalsAsync());
        }

        private async void ReturnAsync()
        {
            if (SelectedRental == null)
            {
                MessageBox.Show("Выберите запись для возврата");
                return;
            }

            try
            {
                await _dataService.ReturnMovieAsync(SelectedRental.RentalId);
                MessageBox.Show("Диск возвращён");
                LoadRentals();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}
