using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MVVM_navigation_demo.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace MVVM_navigation_demo.ViewModels
{
    internal partial class TasksViewModel : ObservableObject
    {
        private readonly ObservableCollection<TaskItem> _tasks;
        public ObservableCollection<TaskItem> Tasks { get; }

        public TasksViewModel(ObservableCollection<TaskItem> tasks)
        {
            _tasks = tasks;
            Tasks = tasks;
        }

        [ObservableProperty]
        private TaskItem? _selectedTask;

        [RelayCommand]
        private void OpenSelectedTask()
        {
            if (SelectedTask == null) return;

            //TODO открыть VM для отображения содержимого заметки
        }

        [RelayCommand]
        private void AddTask()
        {
            var newTask = new TaskItem
            {
                Title = "новая заметка",
                Content = ""
            };

            _tasks.Add(newTask);
        }
    }
}
