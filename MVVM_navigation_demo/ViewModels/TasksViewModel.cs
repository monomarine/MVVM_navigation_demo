using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MVVM_navigation_demo.Models;
using MVVM_navigation_demo.Servises;
using MVVM_navigation_demo.Servises.Interfaces;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace MVVM_navigation_demo.ViewModels
{
    public partial class TasksViewModel : ObservableObject
    {
        private readonly NavigationStore _navigation;
        private readonly IDialogService _dialogService;
        private readonly ObservableCollection<TaskItem> _tasks;
        public ObservableCollection<TaskItem> Tasks { get; }

        public TasksViewModel(ObservableCollection<TaskItem> tasks,
            NavigationStore nav,
            IDialogService serv)
        {
            _navigation = nav;
            _tasks = tasks;
            Tasks = tasks;
            _dialogService = serv;
        }

        [ObservableProperty]
        private TaskItem? _selectedTask;

        [RelayCommand]
        private void OpenSelectedTask()
        {
            if (SelectedTask == null) return;

            //TODO открыть VM для отображения содержимого заметки
            var editVM = new TaskEditViewModel( SelectedTask, _navigation);
            _navigation.Navigate(editVM);

        }

        [RelayCommand]
        private void AddTask()
        {
            var newTask = _dialogService.ShowCreateTaskDialog();
            if(newTask != null) 
               _tasks.Add(newTask);
        }
    }
}
