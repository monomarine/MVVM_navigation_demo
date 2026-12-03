using MVVM_navigation_demo.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVVM_navigation_demo.Servises.Interfaces
{
    public interface IDialogService
    {
        TaskItem? ShowCreateTaskDialog();
    }
}
