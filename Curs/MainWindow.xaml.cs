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
            ServicesTabButton.Background = Brushes.Transparent;
            ServicesTabButton.Foreground = new SolidColorBrush(Color.FromRgb(220, 231, 245));

            MetricsPanel.Visibility = Visibility.Visible;
            RoomsActions.Visibility = Visibility.Visible;
            BookingsActions.Visibility = Visibility.Collapsed;
            ServicesActions.Visibility = Visibility.Collapsed;
            RoomsTable.Visibility = Visibility.Visible;
            RoomDateFilters.Visibility = Visibility.Visible;
            BookingsTable.Visibility = Visibility.Collapsed;
            ServicesTable.Visibility = Visibility.Collapsed;

            SetBookingsPage(false);
        }

        private void BookingsTabButton_Click(object sender, RoutedEventArgs e)
        {
            PageTitle.Text = "Бронирования";
            BookingsTabButton.Background = (Brush)FindResource("Blue");
            BookingsTabButton.Foreground = Brushes.White;
            RoomsTabButton.Background = Brushes.Transparent;
            RoomsTabButton.Foreground = new SolidColorBrush(Color.FromRgb(220, 231, 245));
            ServicesTabButton.Background = Brushes.Transparent;
            ServicesTabButton.Foreground = new SolidColorBrush(Color.FromRgb(220, 231, 245));

            MetricsPanel.Visibility = Visibility.Visible;
            RoomsActions.Visibility = Visibility.Collapsed;
            BookingsActions.Visibility = Visibility.Visible;
            ServicesActions.Visibility = Visibility.Collapsed;
            RoomsTable.Visibility = Visibility.Collapsed;
            RoomDateFilters.Visibility = Visibility.Collapsed;
            BookingsTable.Visibility = Visibility.Visible;
            ServicesTable.Visibility = Visibility.Collapsed;

            SetBookingsPage(true);
        }

        private void ServicesTabButton_Click(object sender, RoutedEventArgs e)
        {
            if (!(DataContext is MainViewModel viewModel) || !viewModel.IsAdmin)
                return;

            PageTitle.Text = "Дополнительные услуги";
            ServicesTabButton.Background = (Brush)FindResource("Blue");
            ServicesTabButton.Foreground = Brushes.White;
            RoomsTabButton.Background = Brushes.Transparent;
            RoomsTabButton.Foreground = new SolidColorBrush(Color.FromRgb(220, 231, 245));
            BookingsTabButton.Background = Brushes.Transparent;
            BookingsTabButton.Foreground = new SolidColorBrush(Color.FromRgb(220, 231, 245));

            MetricsPanel.Visibility = Visibility.Collapsed;
            RoomsActions.Visibility = Visibility.Collapsed;
            BookingsActions.Visibility = Visibility.Collapsed;
            ServicesActions.Visibility = Visibility.Visible;
            RoomsTable.Visibility = Visibility.Collapsed;
            RoomDateFilters.Visibility = Visibility.Collapsed;
            BookingsTable.Visibility = Visibility.Collapsed;
            ServicesTable.Visibility = Visibility.Visible;

            viewModel.IsBookingsPage = false;
        }

        //сообщаем ViewModel, какая вкладка открыта: от неё зависят метрики сверху
        private void SetBookingsPage(bool isBookingsPage)
        {
            if (DataContext is MainViewModel viewModel)
                viewModel.IsBookingsPage = isBookingsPage;
        }

        private void ReportsButton_Click(object sender, RoutedEventArgs e)
        {
            if (!(DataContext is MainViewModel viewModel) || !viewModel.IsAdmin)
                return;

            var reportsWindow = new ReportsWindow(viewModel.CurrentUser) { Owner = this };
            reportsWindow.ShowDialog();
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            new StartWindow().Show();
            Close();
        }
    }
}