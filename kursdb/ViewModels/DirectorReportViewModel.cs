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
    class DirectorReportViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private ObservableCollection<Director> _directors = [];
        private Director? _selectedDirector;
        private ObservableCollection<MovieDirectorDto> _movies = [];

        public ObservableCollection<Director> Directors
        {
            get => _directors;
            set { _directors = value; OnPropertyChanged(); }
        }

        public Director? SelectedDirector
        {
            get => _selectedDirector;
            set { _selectedDirector = value; OnPropertyChanged(); }
        }

        public ObservableCollection<MovieDirectorDto> Movies
        {
            get => _movies;
            set { _movies = value; OnPropertyChanged(); }
        }

        public RelayCommand SearchCommand { get; }

        public DirectorReportViewModel(IDataService dataService)
        {
            _dataService = dataService;
            SearchCommand = new RelayCommand(LoadData);
            LoadDirectors();
        }

        private async void LoadDirectors()
        {
            Directors = new ObservableCollection<Director>(await _dataService.GetAllDirectorsAsync());
        }

        private async void LoadData()
        {
            if (SelectedDirector != null)
            {
                Movies = new ObservableCollection<MovieDirectorDto>(
                    await _dataService.GetMoviesByDirectorAsync(SelectedDirector.Id));
            }
        }
    }
}
