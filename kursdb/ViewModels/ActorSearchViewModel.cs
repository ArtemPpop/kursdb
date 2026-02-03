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
    public class ActorSearchViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private char _startChar = 'А';
        private char _endChar = 'Я';
        private ObservableCollection<MovieByActorDto> _movies = [];

        public char StartChar
        {
            get => _startChar;
            set { _startChar = value; OnPropertyChanged(); }
        }

        public char EndChar
        {
            get => _endChar;
            set { _endChar = value; OnPropertyChanged(); }
        }

        public ObservableCollection<MovieByActorDto> Movies
        {
            get => _movies;
            set { _movies = value; OnPropertyChanged(); }
        }

        public RelayCommand SearchCommand { get; }

        public ActorSearchViewModel(IDataService dataService)
        {
            _dataService = dataService;
            SearchCommand = new RelayCommand(SearchAsync);
            SearchAsync(); // загрузить по умолчанию
        }

        private async void SearchAsync()
        {
            var movies = await _dataService.GetMoviesByActorInitialsAsync(StartChar, EndChar);
            Movies = new ObservableCollection<MovieByActorDto>(movies);
        }
    }
}
