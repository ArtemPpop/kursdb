using kursdb.Services;
using kursdb.Views;
using System.Windows;
using System.Windows.Input;

namespace kursdb.ViewModels;

// Сделай класс public!
public class MainViewModel : ViewModelBase
{
    private object? _currentView;
    private readonly IDataService _dataService;

    public object? CurrentView
    {
        get => _currentView;
        set { _currentView = value; OnPropertyChanged(); }
    }

    // === Основные команды ===
    public ICommand ShowPriceListCommand { get; }
    public ICommand ShowAddMovieCommand { get; }
    public ICommand ShowClientFormCommand { get; }

    // === Отчёты ===
    public ICommand ShowByYearCommand { get; }
    public ICommand ShowByDirectorCommand { get; }
    public ICommand ShowByGenreCommand { get; }
    public ICommand ShowByActorCommand { get; }
    public ICommand ShowPopularMoviesCommand { get; }
    public ICommand ShowCostByGenreCommand { get; }
    public ICommand ShowRevenueReportCommand { get; }
    public ICommand ShowClientRentalsCommand { get; }

    public MainViewModel(IDataService dataService)
    {
        _dataService = dataService;

        // Основное
        ShowPriceListCommand = new RelayCommand(() => NavigateTo(new MoviesView(), new MoviesViewModel(_dataService)));
        ShowAddMovieCommand = new RelayCommand(() => NavigateTo(new MovieEditorView(), new MovieEditorViewModel(_dataService)));
        ShowClientFormCommand = new RelayCommand(() => NavigateTo(new ClientEditorView(), new ClientEditorViewModel(_dataService)));

        // Отчёты
        ShowByYearCommand = new RelayCommand(() => NavigateTo(new YearReportView(), new YearReportViewModel(_dataService)));
        ShowByDirectorCommand = new RelayCommand(() => NavigateTo(new DirectorReportView(), new DirectorReportViewModel(_dataService)));
        ShowByGenreCommand = new RelayCommand(() => NavigateTo(new GenreReportView(), new GenreReportViewModel(_dataService)));
        ShowByActorCommand = new RelayCommand(() => NavigateTo(new ActorSearchView(), new ActorSearchViewModel(_dataService)));
        ShowPopularMoviesCommand = new RelayCommand(() => NavigateTo(new PopularMoviesView(), new PopularMoviesViewModel(_dataService)));
        ShowCostByGenreCommand = new RelayCommand(() => NavigateTo(new GenreCostView(), new GenreCostViewModel(_dataService)));
        ShowRevenueReportCommand = new RelayCommand(() => NavigateTo(new RevenueReportView(), new RevenueReportViewModel(_dataService)));
        ShowClientRentalsCommand = new RelayCommand(() => NavigateTo(new ClientRentalsView(), new ClientRentalsViewModel(_dataService)));

        // По умолчанию — прайс-лист
        NavigateTo(new MoviesView(), new MoviesViewModel(_dataService));
    }

    private void NavigateTo(object view, object viewModel)
    {
        if (view is FrameworkElement fe)
            fe.DataContext = viewModel;
        CurrentView = view;
    }
}