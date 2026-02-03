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
    internal class MoviesViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private ObservableCollection<Movie> _movies = [];

        public ObservableCollection<Movie> Movies
        {
            get => _movies;
            set { _movies = value; OnPropertyChanged(); }
        }

        public MoviesViewModel(IDataService dataService)
        {
            _dataService = dataService;
            LoadMovies();
        }

        private async void LoadMovies()
        {
            var movies = await _dataService.GetAllMoviesAsync();
            Movies = new ObservableCollection<Movie>(movies);
        }
    }
}
