using System.Windows;
using Curs.ViewModels;

namespace Curs
{
    public partial class RoomEditWindow : Window
    {
        public RoomEditWindow(RoomEditViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            viewModel.RequestClose += result => DialogResult = result;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is RoomEditViewModel vm)
                vm.SaveCommand.Execute(null);
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is RoomEditViewModel vm)
                vm.CancelCommand.Execute(null);
        }
    }
}
