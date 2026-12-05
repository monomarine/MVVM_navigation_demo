using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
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
    internal partial class ItemEditViewModel : ObservableObject
    {
        private NavigationStore _navigation;

        [ObservableProperty] private string _editProject = "";
        [ObservableProperty] private string _editDescription = "";
        [ObservableProperty] private decimal _editHours;
        [ObservableProperty] private decimal _editHourlyRate;

        private readonly TimeEntry _entry;

        public ItemEditViewModel( TimeEntry entry, NavigationStore navigation)
        {
            _navigation = navigation;

            _editProject = entry.Project;
            _editDescription = entry.Description;
            _editHours = entry.Hours;
            _editHourlyRate = entry.HourlyRate;
        }

        [RelayCommand]
        private void Save()
        {
            _entry.Project = _editProject;
            _entry.Description = _editDescription;
            _entry.Hours = _editHours;
            _entry.HourlyRate = _editHourlyRate;

            _navigation.GoBack();
        }

        [RelayCommand]
        private void Cancel()
        {

            _navigation.GoBack();
        }



    }

}
