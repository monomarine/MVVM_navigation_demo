
using MVVM_navigation_demo.Services;
using MVVM_navigation_demo.ViewModels;
using System.Windows;

namespace MVVM_navigation_demo
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var dialogService = new DialogService();

            var mainVM = new MainViewModel(dialogService);

            var mainWindow = new MainWindow();
            mainWindow.DataContext = mainVM;

            mainWindow.Show();
        }
    }
}

