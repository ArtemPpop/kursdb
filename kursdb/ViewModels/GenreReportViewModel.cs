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
    class GenreReportViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private ObservableCollection<Genre> _genres = [];
        private Genre? _selectedGenre;
        private ObservableCollection<MovieGenreDto> _movies = [];

        public ObservableCollection<Genre> Genres
        {
            get => _genres;
            set { _genres = value; OnPropertyChanged(); }
        }

        public Genre? SelectedGenre
        {
            get => _selectedGenre;
            set { _selectedGenre = value; OnPropertyChanged(); }
        }

        public ObservableCollection<MovieGenreDto> Movies
        {
            get => _movies;
            set { _movies = value; OnPropertyChanged(); }
        }

        public RelayCommand SearchCommand { get; }

        public GenreReportViewModel(IDataService dataService)
        {
            _dataService = dataService;
            SearchCommand = new RelayCommand(LoadData);
            LoadGenres();
        }

        private async void LoadGenres()
        {
            Genres = new ObservableCollection<Genre>(await _dataService.GetAllGenresAsync());
        }

        private async void LoadData()
        {
            if (SelectedGenre != null)
            {
                Movies = new ObservableCollection<MovieGenreDto>(
                    await _dataService.GetMoviesByGenreAsync(SelectedGenre.Id));
            }
        }
    }
}
