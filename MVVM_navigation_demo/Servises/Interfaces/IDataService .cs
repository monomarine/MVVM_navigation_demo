using CommunityToolkit.Mvvm.ComponentModel;
using MVVM_navigation_demo.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVVM_navigation_demo.Services.Interfaces
{
    public interface IDataService
    {
        ObservableCollection<TimeEntry> Tasks { get; }
        void Add(TimeEntry task);
        void Remove(TimeEntry task);

    }
}
