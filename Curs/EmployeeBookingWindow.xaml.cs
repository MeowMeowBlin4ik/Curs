using System.Windows;
using Curs.ViewModels;

namespace Curs
{
    public partial class EmployeeBookingWindow : Window
    {
        public EmployeeBookingWindow(EmployeeBookingViewModel viewModel)
        {
            InitializeComponent();
            viewModel.CloseRequested += result => DialogResult = result;
            DataContext = viewModel;
        }
    }
}
