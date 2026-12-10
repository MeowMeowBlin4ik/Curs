using System.Windows;

namespace Curs
{
    public partial class StartWindow : Window
    {
        public StartWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            Close();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            new RegisterWindow().Show();
            Close();
        }

        private void Guest_Click(object sender, RoutedEventArgs e)
        {
            new GuestWindow().Show();
            Close();
        }
    }
}