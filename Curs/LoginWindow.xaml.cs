using System.Windows;
using Curs.Models;
using Curs.ViewModels;

namespace Curs
{
    public partial class LoginWindow : Window
    {
        private readonly LoginViewModel _viewModel;

        public LoginWindow()
        {
            InitializeComponent();
            _viewModel = new LoginViewModel();
            _viewModel.LoginSucceeded += OnLoginSucceeded;
            DataContext = _viewModel;
        }

        private void OnLoginSucceeded(User user)
        {
            //админ и ресепшн идут в рабочее окно, остальные на ту же страницу гостя, но из аккаунта
            Window nextWindow = (user is Admin || user is Receptionist)
                ? (Window)new MainWindow { DataContext = new MainViewModel(user) }
                : new GuestWindow(user);

            nextWindow.Show();
            Close();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            new StartWindow().Show();
            Close();
        }
    }
}