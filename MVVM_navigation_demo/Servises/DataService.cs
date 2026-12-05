using MVVM_navigation_demo.Models;
using MVVM_navigation_demo.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVVM_navigation_demo.Services
{
    public class DataService : IDataService
    {
        public ObservableCollection<TimeEntry> Tasks { get; } = new();

        public DataService()
        {
            Tasks.Add(new TimeEntry { Project = "Разработка", Description = "Написание кода", Hours = 5, HourlyRate = 1000 });

        }
        public void Add(TimeEntry task)
        {
            Tasks.Add(task);
        }

        public void Remove(TimeEntry task)
        {
            Tasks.Remove(task);
        }
    }
}
