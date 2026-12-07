using MVVM_navigation_demo.Models;
using MVVM_navigation_demo.Servises;
using MVVM_navigation_demo.ViewModels;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Data;
using System.Windows;

namespace MVVM_navigation_demo
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            var navigation = new NavigationStore();
            var dialogService = new DialogService();
            var mainVM = new MainViewModel(navigation);
            var tasksService = new TaskItemService();

            navigation.Navigate(new TasksViewModel(navigation, dialogService, tasksService));

            new MainWindow(mainVM).Show();
        }
    }

}
