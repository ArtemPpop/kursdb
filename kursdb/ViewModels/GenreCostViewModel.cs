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
    public class GenreCostViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private ObservableCollection<GenreCostDto> _genres = [];

        public ObservableCollection<GenreCostDto> Genres
        {
            get => _genres;
            set { _genres = value; OnPropertyChanged(); }
        }

        public GenreCostViewModel(IDataService dataService)
        {
            _dataService = dataService;
            LoadData();
        }

        private async void LoadData()
        {
            var data = await _dataService.GetTotalCostByGenreAsync();
            Genres = new ObservableCollection<GenreCostDto>(data);
        }
    }
}
