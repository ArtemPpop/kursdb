using kursdb.Model;
using kursdb.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace kursdb.ViewModels
{
    class ClientEditorViewModel : ViewModelBase
    {

        private readonly IDataService _dataService;
        private Client _client;

        public Client Client
        {
            get => _client;
            set { _client = value; OnPropertyChanged(); }
        }

        public RelayCommand SaveCommand { get; }

        public ClientEditorViewModel(IDataService dataService)
        {
            _dataService = dataService;
            _client = new Client();
            SaveCommand = new RelayCommand(SaveAsync);
        }

        private async void SaveAsync()
        {
            try
            {
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(_dataService.GetConnectionString());
                await conn.OpenAsync();
                using var cmd = new Microsoft.Data.SqlClient.SqlCommand(
                    "INSERT INTO Clients (FullName, Phone, Email) VALUES (@FullName, @Phone, @Email)", conn);
                cmd.Parameters.AddWithValue("@FullName", Client.FullName ?? "");
                cmd.Parameters.AddWithValue("@Phone", Client.Phone ?? "");
                cmd.Parameters.AddWithValue("@Email", Client.Email ?? "");
                await cmd.ExecuteNonQueryAsync();
                MessageBox.Show("Клиент сохранён!", "Успех", MessageBoxButton.OK);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}
