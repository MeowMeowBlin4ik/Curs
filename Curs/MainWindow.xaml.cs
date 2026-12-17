using System.Windows;
using System.Windows.Media;
using Curs.ViewModels;

namespace Curs
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            if (DataContext == null)
            {
                DataContext = new MainViewModel();
            }
        }

        private void RoomsTabButton_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Номера";
            RoomsTabButton.Background = (Brush)FindResource("Blue");
            RoomsTabButton.Foreground = Brushes.White;
            BookingsTabButton.Background = Brushes.Transparent;
            BookingsTabButton.Foreground = new SolidColorBrush(Color.FromRgb(220, 231, 245));

            RoomsActions.Visibility = Visibility.Visible;
            BookingsActions.Visibility = Visibility.Collapsed;
            RoomsTable.Visibility = Visibility.Visible;
            RoomDateFilters.Visibility = Visibility.Visible;
            BookingsTable.Visibility = Visibility.Collapsed;

            SetBookingsPage(false);
        }

        private void BookingsTabButton_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Бронирования";
            BookingsTabButton.Background = (Brush)FindResource("Blue");
            BookingsTabButton.Foreground = Brushes.White;
            RoomsTabButton.Background = Brushes.Transparent;
            RoomsTabButton.Foreground = new SolidColorBrush(Color.FromRgb(220, 231, 245));

            RoomsActions.Visibility = Visibility.Collapsed;
            BookingsActions.Visibility = Visibility.Visible;
            RoomsTable.Visibility = Visibility.Collapsed;
            RoomDateFilters.Visibility = Visibility.Collapsed;
            BookingsTable.Visibility = Visibility.Visible;

            SetBookingsPage(true);
        }

        //сообщаем ViewModel, какая вкладка открыта: от неё зависят метрики сверху
        private void SetBookingsPage(bool isBookingsPage)
        {
            if (DataContext is MainViewModel viewModel)
                viewModel.IsBookingsPage = isBookingsPage;
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            new StartWindow().Show();
            Close();
        }
    }
}