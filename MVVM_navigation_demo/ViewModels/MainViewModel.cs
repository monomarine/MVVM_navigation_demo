using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MVVM_navigation_demo.Servises;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVVM_navigation_demo.ViewModels
{
    public partial class MainViewModel :ObservableObject
    {
        private readonly NavigationStore _navigation;
        public ObservableObject CurrentVM { get; private set; }

        public MainViewModel(NavigationStore navigation)
        {
            _navigation = navigation;
            CurrentVM = navigation.CurrentVM;

            _navigation.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(NavigationStore.CurrentVM) ||
                    e.PropertyName == nameof(NavigationStore.CanGoBack))
                {
                    CurrentVM = _navigation.CurrentVM;
                    OnPropertyChanged(nameof(CurrentVM));
                    GoBackCommand.NotifyCanExecuteChanged();
                }
            };

        }

        [RelayCommand] 
        private void GoBack() => _navigation.GoBack();
        private bool CanGoBack => _navigation.CanGoBack;

        
    }
}
