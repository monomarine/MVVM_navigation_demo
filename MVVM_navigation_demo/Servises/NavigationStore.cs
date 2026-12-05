using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace MVVM_navigation_demo.Services
{
    internal partial class NavigationStore : ObservableObject
    {
        private readonly Stack<ObservableObject> _backStack = new();
        [ObservableProperty] private ObservableObject _currentVM;
        public bool CanGoBack => _backStack.Count > 0;
        
        public void Navigate(ObservableObject vm)
        {
            if (_currentVM != null)
            {
                _backStack.Push(CurrentVM);

                _currentVM = vm;
                OnPropertyChanged(nameof(CanGoBack));
            }

            CurrentVM = vm;
            OnPropertyChanged(nameof(CurrentVM));
        }

        public bool GoBack()
        {
            if (!CanGoBack) return false;

            CurrentVM = _backStack.Pop();
            OnPropertyChanged(nameof(GoBack));
            return true;
        }

    }
}
