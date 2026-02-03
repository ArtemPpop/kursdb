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
    class PopularMoviesViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private ObservableCollection<PopularMovieDto> _movies = [];

        public ObservableCollection<PopularMovieDto> Movies
        {
            get => _movies;
            set { _movies = value; OnPropertyChanged(); }
        }

        public PopularMoviesViewModel(IDataService dataService)
        {
            _dataService = dataService;
            LoadMovies();
        }

        private async void LoadMovies()
        {
            var movies = await _dataService.GetPopularMoviesAsync();
            Movies = new ObservableCollection<PopularMovieDto>(movies);
        }
    }
}