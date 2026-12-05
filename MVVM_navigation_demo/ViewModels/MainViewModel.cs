using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MVVM_navigation_demo.Models;
using MVVM_navigation_demo.Services;
using MVVM_navigation_demo.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace MVVM_navigation_demo.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IDialogService _dialogService;
        public ObservableCollection<TimeEntry> Entries { get; }


        [ObservableProperty] private string _newProject = "";
        [ObservableProperty] private string _newDescription = "";
        
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(AddEntryCommand))]
        private decimal _newHours;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(AddEntryCommand))]
        private decimal _newHourlyRate;

        [ObservableProperty] private decimal _totalHours;
        [ObservableProperty] private decimal _totalIncome;
        public MainViewModel(IDialogService dialogService)
        {
            _dialogService = dialogService;
            Entries = new ObservableCollection<TimeEntry>
            {
                new TimeEntry {Project = "Разработка", Description = "Написание кода", Hours = 5, HourlyRate = 1000 },
                new TimeEntry { Project = "Дизайн", Description = "Отрисовка макета", Hours = 3, HourlyRate = 800 },
                new TimeEntry { Project = "Тестирование", Description = "Поиск багов", Hours = 2, HourlyRate = 1200 }

            };
            UpdateTotals();
        }


        private void UpdateTotals()
        {
            TotalHours = Entries.Sum(x => x.Hours);
            TotalIncome = Entries.Sum(x => x.Earnings);
        }

        [RelayCommand(CanExecute = nameof(CanAddEntry))]
        private void AddEntry()
        {
            TimeEntry entry = new TimeEntry();
            entry.Project = NewProject;
            entry.Description = NewDescription;
            entry.Hours = NewHours;
            entry.HourlyRate = NewHourlyRate;

            Entries.Add(entry);
            UpdateTotals();

            NewProject = "";
            NewDescription = "";
            NewHours = 0;
            NewHourlyRate = 0;
        }
        private bool CanAddEntry()
        {
            return !string.IsNullOrWhiteSpace(NewProject) && NewHours > 0;
        }

        [ObservableProperty] private TimeEntry? _selectedEntry;

        [RelayCommand]
        private void DeleteEntry()
        {
            if (SelectedEntry == null)
            {
                _dialogService.ShowMessage("Сначала выберите задачу в списке!");
                return;
            }

            Entries.Remove(SelectedEntry);
            SelectedEntry = null;
            UpdateTotals();
        }



        [RelayCommand]
        private void ResetForm()
        {
            NewProject = "";
            NewDescription = "";
            NewHours = 0;
            NewHourlyRate = 0;

        }
    }
}
