using System.Windows;
using Curs.ViewModels;
using Curs.Models;
using System;

namespace Curs
{
    public partial class ReportsWindow : Window
    {
        public ReportsWindow(User currentUser)
        {
            if (!(currentUser is Admin))
                throw new InvalidOperationException("Отчётность доступна только администратору.");

            InitializeComponent();
            DataContext = new ReportsViewModel();
        }
    }
}
