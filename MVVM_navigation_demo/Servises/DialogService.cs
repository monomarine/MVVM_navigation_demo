using MVVM_navigation_demo.Models;
using MVVM_navigation_demo.Servises.Interfaces;
using MVVM_navigation_demo.ViewModels;
using MVVM_navigation_demo.Views;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace MVVM_navigation_demo.Servises
{
    public class DialogService : IDialogService
    {
        public TaskItem? ShowCreateTaskDialog()
        {
            var dialogViewModel = new CreateTaskViewModel();
            var dialog = new CreateTaskDialog
            {
                DataContext = dialogViewModel,
                Owner = Application.Current.MainWindow,
            };

            return dialog.ShowDialog () == true 
                ?
                new TaskItem
                {
                    Title = dialogViewModel.Title,
                    Content = dialogViewModel.Content,
                }
                :
                null;
        }
    }
}
