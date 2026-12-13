using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Curs.Data;
using Curs.Models;
using Curs.Services;
using Curs;

namespace Curs.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        private readonly HotelDatabaseService _dbService;
        private readonly User _currentUser;
        private readonly IDialogService _dialogService;
        private Booking _selectedBooking;
        private Room _selectedRoom;
        private AddService _selectedService;
        private int _serviceQuantity = 1;
        private string _statusMessage;
        private bool _isBookingsPage;

        public MainViewModel(
            User currentUser = null,
            HotelDatabaseService dbService = null,
            IDialogService dialogService = null)
        {
            _currentUser = currentUser;
            _dbService = dbService ?? new HotelDatabaseService();
            _dialogService = dialogService ?? new DefaultDialogService();

            Rooms = new ObservableCollection<Room>();
            RoomTypes = new ObservableCollection<RoomType>();
            AddServices = new ObservableCollection<AddService>();
            Bookings = new ObservableCollection<Booking>();

            RefreshCommand = new RelayCommand(_ => LoadData());
            CheckInCommand = new RelayCommand(_ => ExecuteCheckIn(), _ => SelectedBooking != null);
            CompleteBookingCommand = new RelayCommand(_ => ExecuteComplete(), _ => SelectedBooking != null);
            CancelBookingCommand = new RelayCommand(_ => ExecuteCancel(), _ => SelectedBooking != null);
            CreateBookingCommand = new RelayCommand(_ => ExecuteCreateBooking());
            AddServiceCommand = new RelayCommand(_ => ExecuteAddService(), _ => SelectedBooking != null && SelectedService != null && ServiceQuantity > 0);

            LoadData();
        }

        public User CurrentUser => _currentUser;

        public ObservableCollection<Room> Rooms { get; }
        public ObservableCollection<RoomType> RoomTypes { get; }
        public ObservableCollection<AddService> AddServices { get; }
        public ObservableCollection<Booking> Bookings { get; }

        public Booking SelectedBooking
        {
            get => _selectedBooking;
            set => SetProperty(ref _selectedBooking, value);
        }

        public Room SelectedRoom
        {
            get => _selectedRoom;
            set => SetProperty(ref _selectedRoom, value);
        }

        public AddService SelectedService
        {
            get => _selectedService;
            set => SetProperty(ref _selectedService, value);
        }

        public int ServiceQuantity
        {
            get => _serviceQuantity;
            set => SetProperty(ref _serviceQuantity, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        //какая вкладка открыта: от неё зависят метрики сверху
        public bool IsBookingsPage
        {
            get => _isBookingsPage;
            set
            {
                if (SetProperty(ref _isBookingsPage, value))
                    RaiseMetricsChanged();
            }
        }

        public string Metric1Title => _isBookingsPage ? "Активные брони" : "Всего номеров";
        public string Metric2Title => _isBookingsPage ? "Завершённые" : "Свободно";
        public string Metric3Title => _isBookingsPage ? "Отменённые" : "Занято";

        public int Metric1Value => _isBookingsPage
            ? Bookings.Count(b => b.BookingStatus == BookingStatus.Reserved || b.BookingStatus == BookingStatus.Settled)
            : Rooms.Count;

        public int Metric2Value => _isBookingsPage
            ? Bookings.Count(b => b.BookingStatus == BookingStatus.Completed)
            : Rooms.Count(r => r.Status == RoomStatus.Available);

        public int Metric3Value => _isBookingsPage
            ? Bookings.Count(b => b.BookingStatus == BookingStatus.Cancelled)
            : Rooms.Count(r => r.Status == RoomStatus.Occupied);

        public ICommand RefreshCommand { get; }
        public ICommand CheckInCommand { get; }
        public ICommand CompleteBookingCommand { get; }
        public ICommand CancelBookingCommand { get; }
        public ICommand AddServiceCommand { get; }
        public ICommand CreateBookingCommand { get; }

        public void LoadData()
        {
            try
            {
                Rooms.Clear();
                foreach (var r in _dbService.GetRooms())
                    Rooms.Add(r);

                RoomTypes.Clear();
                foreach (var rt in _dbService.GetRoomTypes())
                    RoomTypes.Add(rt);

                AddServices.Clear();
                foreach (var s in _dbService.GetAddServices())
                    AddServices.Add(s);

                Bookings.Clear();
                foreach (var b in _dbService.GetBookings())
                    Bookings.Add(b);
            }
            catch (Exception ex)
            {
                StatusMessage = "Ошибка загрузки данных: " + ex.Message;
            }

            //после каждой загрузки пересчитываем метрики сверху
            RaiseMetricsChanged();
        }

        private void RaiseMetricsChanged()
        {
            OnPropertyChanged(nameof(Metric1Title));
            OnPropertyChanged(nameof(Metric2Title));
            OnPropertyChanged(nameof(Metric3Title));
            OnPropertyChanged(nameof(Metric1Value));
            OnPropertyChanged(nameof(Metric2Value));
            OnPropertyChanged(nameof(Metric3Value));
        }

        private void ExecuteCreateBooking()
        {
            if (SelectedRoom == null)
            {
                StatusMessage = "Сначала выберите номер.";
                return;
            }

            if (SelectedRoom.Status != RoomStatus.Available)
            {
                StatusMessage = "Бронирование можно создать только для свободного номера.";
                return;
            }

            var viewModel = new EmployeeBookingViewModel();
            var window = new EmployeeBookingWindow(viewModel);

            var owner = Application.Current.Windows
                .OfType<Window>()
                .FirstOrDefault(w => w.IsActive);

            if (owner != null)
                window.Owner = owner;

            if (window.ShowDialog() != true)
                return;

            try
            {
                _dbService.CreateBooking(
                    viewModel.FullName,
                    viewModel.Phone,
                    null,
                    SelectedRoom,
                    viewModel.CheckInDate.Value,
                    viewModel.CheckOutDate.Value,
                    allowPhoneLinkedToAccount: true);

                StatusMessage = "Бронирование создано.";
                SelectedRoom = null;
                LoadData();
            }
            catch (Exception ex)
            {
                StatusMessage = "Ошибка создания бронирования: " + ex.Message;
            }
        }

        private void ExecuteCheckIn()
        {
            try
            {
                _dbService.SetBookingStatus(SelectedBooking.Id, BookingStatus.Settled, RoomStatus.Occupied);
                StatusMessage = "Гость заселён.";
                LoadData();
            }
            catch (Exception ex)
            {
                StatusMessage = "Ошибка заселения: " + ex.Message;
            }
        }

        private void ExecuteComplete()
        {
            try
            {
                _dbService.SetBookingStatus(SelectedBooking.Id, BookingStatus.Completed, RoomStatus.Available);
                StatusMessage = "Бронирование завершено, номер освобождён.";
                LoadData();
            }
            catch (Exception ex)
            {
                StatusMessage = "Ошибка завершения: " + ex.Message;
            }
        }

        private void ExecuteCancel()
        {
            try
            {
                _dbService.SetBookingStatus(SelectedBooking.Id, BookingStatus.Cancelled, RoomStatus.Available);
                StatusMessage = "Бронирование отменено.";
                LoadData();
            }
            catch (Exception ex)
            {
                StatusMessage = "Ошибка отмены: " + ex.Message;
            }
        }

        private void ExecuteAddService()
        {
            try
            {
                _dbService.AddServiceToBooking(SelectedBooking.Id, SelectedService.Id, ServiceQuantity, DateTime.Today);
                StatusMessage = "Допуслуга добавлена.";
                LoadData();
            }
            catch (Exception ex)
            {
                StatusMessage = "Ошибка добавления услуги: " + ex.Message;
            }
        }
    }
}