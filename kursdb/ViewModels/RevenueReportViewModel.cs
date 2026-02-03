using kursdb.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kursdb.ViewModels
{
    class RevenueReportViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private DateOnly _startDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-30));
        private DateOnly _endDate = DateOnly.FromDateTime(DateTime.Today);
        private string _revenueText = "Нажмите «Рассчитать»";

        public DateOnly StartDate
        {
            get => _startDate;
            set { _startDate = value; OnPropertyChanged(); }
        }

        public DateOnly EndDate
        {
            get => _endDate;
            set { _endDate = value; OnPropertyChanged(); }
        }

        public string RevenueText
        {
            get => _revenueText;
            set { _revenueText = value; OnPropertyChanged(); }
        }

        public RelayCommand CalculateCommand { get; }

        public RevenueReportViewModel(IDataService dataService)
        {
            _dataService = dataService;
            CalculateCommand = new RelayCommand(CalculateAsync);
        }

        private async void CalculateAsync()
        {
            try
            {
                var revenue = await _dataService.GetRevenueByPeriodAsync(StartDate, EndDate);
                RevenueText = $"Выручка: {revenue:F2} руб.";
            }
            catch (Exception ex)
            {
                RevenueText = $"Ошибка: {ex.Message}";
            }
        }
    }
}