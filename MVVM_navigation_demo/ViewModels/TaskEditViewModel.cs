using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MVVM_navigation_demo.Models;
using MVVM_navigation_demo.Servises;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MVVM_navigation_demo.ViewModels
{
    public partial class TaskEditViewModel : ObservableObject
    {
        private readonly NavigationStore _navigation;
        private readonly TaskItem _task;
        private readonly TaskItemService _tasksService;
        [ObservableProperty]  private string _editTitle;
        [ObservableProperty]  private string _editContent;



        public TaskEditViewModel(TaskItem task, NavigationStore nav,
            TaskItemService serv)
        {
            _task = task;
            _editContent = task.Content;
            _editTitle = task.Title;
            _navigation = nav;
            _tasksService = serv;
        }

        [RelayCommand]
        private async Task Save()
        {
            _task.Title = EditTitle;
            _task.Content = EditContent;
            await _tasksService.UpdateAsync(_task);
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
