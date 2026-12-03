using MVVM_navigation_demo.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MVVM_navigation_demo.Views
{
    /// <summary>
    /// Логика взаимодействия для CreateTaskDialog.xaml
    /// </summary>
    public partial class CreateTaskDialog : Window
    {
        public CreateTaskDialog()
        {
            InitializeComponent();
            DataContextChanged += (_, e) =>
            {
                if (e.NewValue is CreateTaskViewModel viewModel)
                {
                    viewModel.RequestClose += res =>
                    {
                        DialogResult = res;
                    };
                }
            };
        }
    }
}
