using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MVVM_navigation_demo.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVVM_navigation_demo.ViewModels
{
    internal partial class TaskEditViewModel : ObservableObject
    {
        private readonly TaskItem _task;
        [ObservableProperty]  private string _editTitle;
        [ObservableProperty]  private string _editContent;


        public TaskEditViewModel(TaskItem task)
        {
            _task = task;
            _editContent = task.Title;
            _editTitle = task.Title;
        }

        [RelayCommand]
        private void Save()
        {
            _task.Title = EditTitle;
            _task.Content = EditContent;
            //TODO по навигации вернуться назад
        }
        [RelayCommand]
        private void Cancel()
        {
            //TODO по навигации вернуться назад без сохранения
        }
    }
}
