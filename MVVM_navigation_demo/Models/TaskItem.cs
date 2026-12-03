using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVVM_navigation_demo.Models
{
    public partial class TaskItem : ObservableObject
    {
        [ObservableProperty]
        private string _title = "";
        [ObservableProperty]
        private string _content = "";
        private DateTime CreationalTime { get; } = DateTime.Now;

    }
}
