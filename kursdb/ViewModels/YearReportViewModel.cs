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
    class YearReportViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private int _year = DateTime.Now.Year;
        private ObservableCollection<MovieYearDto> _movies = [];

        public int Year { get => _year; set { _year = value; OnPropertyChanged(); } }
        public ObservableCollection<MovieYearDto> Movies { get => _movies; set { _movies = value; OnPropertyChanged(); } }
        public RelayCommand SearchCommand { get; }

        public YearReportViewModel(IDataService dataService)
        {
            _dataService = dataService;
            SearchCommand = new RelayCommand(async () =>
            {
                Movies = new ObservableCollection<MovieYearDto>(await _dataService.GetMoviesByYearAsync(Year));
            });
            SearchCommand.Execute(null); 
        }
    }
}
