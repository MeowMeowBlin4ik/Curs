using System.Windows;
using Curs.Models;
using Curs.ViewModels;

namespace Curs
{
    public partial class GuestWindow : Window
    {
        public GuestWindow() : this(null)
        {
        }

        public GuestWindow(User user)
        {
            InitializeComponent();
            DataContext = new GuestViewModel(user);
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            new StartWindow().Show();
            Close();
        }
    }
}