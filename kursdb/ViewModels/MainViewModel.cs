using kursdb.Services;
using kursdb.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace kursdb.ViewModels
{
    class MainViewModel : ViewModelBase
    {
        private object? _currentView;
        private readonly IDataService _dataService;

        public object? CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        public ICommand ShowMoviesCommand { get; }
        public ICommand ShowAddMovieCommand { get; }
        public ICommand ShowPopularMoviesCommand { get; }
        public ICommand ShowRevenueReportCommand { get; }
        public ICommand ShowGenreCostCommand { get; }
        public ICommand ShowActorSearchCommand { get; }


        public MainViewModel(IDataService dataService)
        {
            _dataService = dataService;
            ShowMoviesCommand = new RelayCommand(() => NavigateTo(new MoviesView(), new MoviesViewModel(_dataService)));
            ShowAddMovieCommand = new RelayCommand(() => NavigateTo(new MovieEditorView(), new MovieEditorViewModel(_dataService)));
            ShowPopularMoviesCommand = new RelayCommand(() => NavigateTo(new PopularMoviesView(), new PopularMoviesViewModel(_dataService)));
            ShowRevenueReportCommand = new RelayCommand(() => NavigateTo(new RevenueReportView(), new RevenueReportViewModel(_dataService)));
            ShowGenreCostCommand = new RelayCommand(() => NavigateTo(new GenreCostView(), new GenreCostViewModel(_dataService)));
            ShowActorSearchCommand = new RelayCommand(() => NavigateTo(new ActorSearchView(), new ActorSearchViewModel(_dataService)));

            // По умолчанию — список фильмов
            NavigateTo(new MoviesView(), new MoviesViewModel(_dataService));
        }

        private void NavigateTo(object view, object viewModel)
        {
            if (view is FrameworkElement fe)
                fe.DataContext = viewModel;
            CurrentView = view;
        }
    }
}
