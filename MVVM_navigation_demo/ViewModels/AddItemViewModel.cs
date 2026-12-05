using CommunityToolkit.Mvvm.ComponentModel;
using MVVM_navigation_demo.Models;
using MVVM_navigation_demo.Services;
using MVVM_navigation_demo.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVVM_navigation_demo.ViewModels
{
    public partial class AddItemViewModel : ObservableObject
    {
        private readonly NavigationStore _navigationStore;
        private readonly IDataService _dataService;

        [ObservableProperty] private string _newTitle;
        [ObservableProperty] public string _newDescription;
        [ObservableProperty] private decimal _newHours;
        [ObservableProperty] private decimal _newHourlyRate;

        public AddItemViewModel(string newTitle, string newDescription, decimal newHours, decimal newHourlyRate, NavigationStore navigationStore, IDataService dataService)
        {
            _navigationStore = navigationStore;
            _dataService = dataService;

            _newTitle = newTitle;
            _newDescription = newDescription;
            _newHours = newHours;
            _newHourlyRate = newHourlyRate;
        }

        public void AddEntry()
        {
            TimeEntry entry = new TimeEntry();
            entry.Project = _newTitle;
            entry.Description = _newDescription;
            entry

        }
    }
}
