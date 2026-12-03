using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVVM_navigation_demo.ViewModels
{
    public partial class CreateTaskViewModel : ObservableObject
    {
        [ObservableProperty] private string _title = "";
        [ObservableProperty] private string _content = "";

        // событие для закрытия окна — View подпишется
        public event Action<bool>? RequestClose;

        [RelayCommand]
        private void Save()
        {
            if (string.IsNullOrWhiteSpace(Title)) return;
            RequestClose?.Invoke(true);
        }

        [RelayCommand]
        private void Cancel() => RequestClose?.Invoke(false);
    }
}
