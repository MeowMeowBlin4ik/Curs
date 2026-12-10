using System.Windows;
using Curs.ViewModels;

namespace Curs
{
    public partial class GuestInfoWindow : Window
    {
        public GuestInfoWindow(GuestInfoViewModel viewModel)
        {
            InitializeComponent();
            viewModel.CloseRequested += result => DialogResult = result;
            DataContext = viewModel;
        }
    }
}