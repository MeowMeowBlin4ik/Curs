using System.Windows;
using Curs.ViewModels;

namespace Curs
{
    public partial class EmployeeServiceWindow : Window
    {
        public EmployeeServiceWindow(EmployeeServiceViewModel viewModel)
        {
            InitializeComponent();
            viewModel.CloseRequested += result => DialogResult = result;
            DataContext = viewModel;
        }
    }
}
