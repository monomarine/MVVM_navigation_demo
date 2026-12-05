using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MVVM_navigation_demo.Models;
using MVVM_navigation_demo.Services;
using MVVM_navigation_demo.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Animation;

namespace MVVM_navigation_demo.ViewModels
{
    internal partial class DashboardViewModel : ObservableObject
    {
        private readonly IDataService _dataService;
        private readonly NavigationStore _navigationStore;

        public ObservableCollection<TimeEntry> Entries => _dataService.Tasks;

        [ObservableProperty] private decimal _totalHours;
        [ObservableProperty] private decimal _totalIncome;

        [ObservableProperty] private TimeEntry? _selectedEntry;

        public DashboardViewModel(IDataService dataService, NavigationStore navigationStore)
        {
            _dataService = dataService;
            _navigationStore = navigationStore;
            UpdateTotals();
        }

        private void UpdateTotals()
        {
            TotalHours = Entries.Sum(x => x.Hours);
            TotalIncome = Entries.Sum(x => x.Earnings);
        }

        [RelayCommand]
        private void DeleteEntry(TimeEntry entry)
        {
            if (SelectedEntry != null)
            {
                _dataService.Remove(SelectedEntry);
                SelectedEntry = null;
                UpdateTotals() ;    
            }
        }

    }
}
