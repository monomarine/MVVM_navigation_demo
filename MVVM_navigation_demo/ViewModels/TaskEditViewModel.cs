using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MVVM_navigation_demo.Models;
using MVVM_navigation_demo.Servises;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVVM_navigation_demo.ViewModels
{
    public partial class TaskEditViewModel : ObservableObject
    {
        private readonly NavigationStore _navigation;
        private readonly TaskItem _task;
        [ObservableProperty]  private string _editTitle;
        [ObservableProperty]  private string _editContent;


        public TaskEditViewModel(TaskItem task, NavigationStore nav)
        {
            _task = task;
            _editContent = task.Content;
            _editTitle = task.Title;
            _navigation = nav;
        }

        [RelayCommand]
        private void Save()
        {
            _task.Title = EditTitle;
            _task.Content = EditContent;
            //TODO по навигации вернуться назад
            _navigation.GoBack();
        }
        [RelayCommand]
        private void Cancel()
        {
            //TODO по навигации вернуться назад без сохранения
            _navigation.GoBack();
        }
    }
}
