using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVVM_navigation_demo.Models
{
    public partial class TaskItem : ObservableObject
    {
        public int Id { get; set; } //автоматом первичный ключ
        [ObservableProperty]
        private string _title = "";
        [ObservableProperty]
        private string _content = "";
        public DateTime CreationalTime { get; set; } = DateTime.UtcNow;

    }
}
