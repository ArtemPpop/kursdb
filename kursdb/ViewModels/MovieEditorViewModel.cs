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
    public class MovieEditorViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private Movie _movie;
        private Director? _selectedDirector;
        private List<Director> _directors = [];

        public Movie Movie
        {
            get => _movie;
            set { _movie = value; OnPropertyChanged(); }
        }

        public Director? SelectedDirector
        {
            get => _selectedDirector;
            set
            {
                _selectedDirector = value;
                Movie.DirectorId = value?.Id ?? 0;
                OnPropertyChanged();
            }
        }

        public List<Director> Directors
        {
            get => _directors;
            set { _directors = value; OnPropertyChanged(); }
        }

        public RelayCommand SaveCommand { get; }

        public MovieEditorViewModel(IDataService dataService, Movie? movie = null)
        {
            _dataService = dataService;
            Movie = movie ?? new Movie();
            SaveCommand = new RelayCommand(SaveAsync);

            LoadDirectorsAsync();
        }

        private async void LoadDirectorsAsync()
        {
            Directors = await _dataService.GetAllDirectorsAsync();
            if (Movie.DirectorId > 0)
            {
                SelectedDirector = Directors.FirstOrDefault(d => d.Id == Movie.DirectorId);
            }
        }

        private async void SaveAsync()
        {
            try
            {
                await _dataService.SaveMovieAsync(Movie);
                MessageBox.Show("Фильм сохранён", "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}