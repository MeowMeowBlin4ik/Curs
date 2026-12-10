using System.Windows;
using Curs.Models;
using Curs.ViewModels;

namespace Curs
{
    public partial class RegisterWindow : Window
    {
        private readonly RegisterViewModel _viewModel;

        public RegisterWindow()
        {
            InitializeComponent();
            _viewModel = new RegisterViewModel();
            _viewModel.RegistrationSucceeded += OnRegistrationSucceeded;
            DataContext = _viewModel;
        }

        private void OnRegistrationSucceeded(User user)
        {
            new GuestWindow(user).Show();
            Close();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            new StartWindow().Show();
            Close();
        }
    }
}