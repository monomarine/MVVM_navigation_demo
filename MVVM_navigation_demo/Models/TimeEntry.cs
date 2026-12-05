using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVVM_navigation_demo.Models
{
    public partial class TimeEntry : ObservableObject
    {
        [ObservableProperty]
        private string _project = "";
        [ObservableProperty]
        private string _description = "";
        [ObservableProperty]
        private decimal _hours;
        [ObservableProperty]
        private decimal _hourlyRate; //Ставка в час
        public decimal Earnings => Hours * HourlyRate; //Заработок по задаче


    }
}
