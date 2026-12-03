using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVVM_navigation_demo.Servises
{
    public partial class NavigationStore :ObservableObject
    {
        private readonly Stack<ObservableObject> _backStack = new();
        [ObservableProperty] private ObservableObject _currentVM;
        public bool CanGoBack => _backStack.Count > 0;

        public void Navigate(ObservableObject vm)
        {
            if (CurrentVM != null)
                _backStack.Push(CurrentVM);

            CurrentVM = vm;
            OnPropertyChanged(nameof(CanGoBack));
        }

        public bool GoBack()
        {
            if (!CanGoBack) return false;

            CurrentVM = _backStack.Pop();
            OnPropertyChanged(nameof(CanGoBack));
            return true;
        }
    }
}
