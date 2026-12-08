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
        private readonly ObservableCollection<TaskItem> _tasks = new();
        private readonly ITaskItemService _tasksService;
        public ObservableCollection<TaskItem> Tasks { get; } 

        public TasksViewModel(NavigationStore nav,
            IDialogService serv,
            ITaskItemService serv2)
        {
            _navigation = nav;
            _dialogService = serv;
            _tasksService = serv2;
            _ =  LoadData();
            Tasks = _tasks;
        }

        [ObservableProperty]
        private TaskItem? _selectedTask;

        [RelayCommand]
        private void OpenSelectedTask()
        {
            if (SelectedTask == null) return;

            //TODO открыть VM для отображения содержимого заметки
            var editVM = new TaskEditViewModel( SelectedTask, _navigation, _tasksService);
            _navigation.Navigate(editVM);

        }

        [RelayCommand]
        private async Task AddTask()
        {
            var newTask = _dialogService.ShowCreateTaskDialog();
            if (newTask != null)
            {
                await _tasksService.AddTaskItem(newTask);
                _tasks.Add(newTask);
            }
        }

        private async Task LoadData()
        {
            var data = await _tasksService.GetAllTaskItemsAsync();
            if(data != null)
            {
                foreach (var d in data)
                    _tasks.Add(d);
            }
        }
    }
}
