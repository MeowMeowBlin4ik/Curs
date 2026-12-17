using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Curs.Data;
using Curs.Models;
using Curs.Services;

namespace Curs.ViewModels
{
    public class GuestViewModel : ObservableObject
    {
        private readonly HotelDatabaseService _dbService;
        private readonly IDialogService _dialogService;
        private readonly User _currentUser;
        private Guest _currentGuest;
        private Room _selectedRoom;
        private Booking _selectedBooking;
        private AddService _selectedService;
        private DateTime _checkInDate = DateTime.Today;
        private DateTime _checkOutDate = DateTime.Today.AddDays(1);
        private string _statusMessage;
        private bool _isBookingsPage;

        //currentUser = null: вход как гость, карточка создаётся при бронировании
        public GuestViewModel(User currentUser = null, HotelDatabaseService dbService = null, IDialogService dialogService = null)
        {
            _currentUser = currentUser;
            _dbService = dbService ?? new HotelDatabaseService();
            _dialogService = dialogService ?? new DefaultDialogService();

            Rooms = new ObservableCollection<Room>();
            Bookings = new ObservableCollection<Booking>();
            AddServices = new ObservableCollection<AddService>();

            RefreshCommand = new RelayCommand(_ => LoadData());
            CreateBookingCommand = new RelayCommand(_ => ExecuteCreateBooking(), _ => SelectedRoom != null && CheckOutDate.Date > CheckInDate.Date);
            AddServiceCommand = new RelayCommand(_ => ExecuteAddService(), _ => SelectedBooking != null && SelectedService != null);
            ShowBookingFormCommand = new RelayCommand(_ => IsBookingsPage = false);
            ShowBookingsCommand = new RelayCommand(_ => ShowBookings());

            LoadData();
        }

        //карточка гостя: null, пока гость не оформил бронь
        public Guest CurrentGuest
        {
            get => _currentGuest;
            private set
            {
                if (SetProperty(ref _currentGuest, value))
                    OnPropertyChanged(nameof(DisplayName));
            }
        }

        //имя в шапке: для аккаунта имя пользователя, для гостя имя из карточки
        public string DisplayName => _currentUser?.FullName ?? _currentGuest?.FullName ?? "Гость";
        public ObservableCollection<Room> Rooms { get; }
        public ObservableCollection<Booking> Bookings { get; }
        public ObservableCollection<AddService> AddServices { get; }

        public Room SelectedRoom
        {
            get => _selectedRoom;
            set => SetProperty(ref _selectedRoom, value);
        }

        public Booking SelectedBooking
        {
            get => _selectedBooking;
            set => SetProperty(ref _selectedBooking, value);
        }

        public AddService SelectedService
        {
            get => _selectedService;
            set => SetProperty(ref _selectedService, value);
        }

        public DateTime CheckInDate
        {
            get => _checkInDate;
            set
            {
                if (SetProperty(ref _checkInDate, value))
                {
                    LoadAvailableRooms();
                    System.Windows.Input.CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public DateTime CheckOutDate
        {
            get => _checkOutDate;
            set
            {
                if (SetProperty(ref _checkOutDate, value))
                {
                    LoadAvailableRooms();
                    System.Windows.Input.CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        //какая вкладка открыта: форма бронирования или список бронирований
        public bool IsBookingsPage
        {
            get => _isBookingsPage;
            private set
            {
                if (SetProperty(ref _isBookingsPage, value))
                {
                    OnPropertyChanged(nameof(IsBookingFormPage));
                    OnPropertyChanged(nameof(PageTitle));
                    OnPropertyChanged(nameof(PageSubtitle));
                }
            }
        }

        public bool IsBookingFormPage => !_isBookingsPage;
        public string PageTitle => _isBookingsPage ? "Мои бронирования" : "Новое бронирование";
        public string PageSubtitle => _isBookingsPage ? "История и текущие бронирования" : "Параметры проживания";

        public ICommand RefreshCommand { get; }
        public ICommand CreateBookingCommand { get; }
        public ICommand AddServiceCommand { get; }
        public ICommand ShowBookingFormCommand { get; }
        public ICommand ShowBookingsCommand { get; }

        public void LoadData()
        {
            try
            {
                LoadAvailableRooms();

                AddServices.Clear();
                foreach (var srv in _dbService.GetAddServices())
                    AddServices.Add(srv);

                LoadBookings();
            }
            catch (Exception ex)
            {
                StatusMessage = "Ошибка БД: " + GetFullMessage(ex);
            }
        }

        private void LoadAvailableRooms()
        {
            Rooms.Clear();
            if (CheckOutDate.Date <= CheckInDate.Date)
                return;

            foreach (var room in _dbService.GetAvailableRooms(CheckInDate, CheckOutDate))
                Rooms.Add(room);

            if (SelectedRoom != null && Rooms.All(r => r.Id != SelectedRoom.Id))
                SelectedRoom = null;
        }

        private void LoadBookings()
        {
            //для аккаунта подтягиваем карточку гостя, если она уже есть
            if (_currentGuest == null && _currentUser != null)
                CurrentGuest = _dbService.FindGuestByUser(_currentUser.Id);

            Bookings.Clear();
            if (_currentGuest == null)
                return;

            foreach (var b in _dbService.GetBookings(_currentGuest.Id))
                Bookings.Add(b);
        }

        private void ShowBookings()
        {
            try
            {
                //обновляем только бронирования, чтобы не сбрасывать выбранный номер в форме
                LoadBookings();
            }
            catch (Exception ex)
            {
                StatusMessage = "Ошибка БД: " + GetFullMessage(ex);
            }

            IsBookingsPage = true;
        }

        private void ExecuteCreateBooking()
        {
            //для аккаунта подставляем то, что уже известно
            var initialName = _currentGuest?.FullName ?? _currentUser?.FullName;
            var initialPhone = _currentGuest?.Phone ?? _currentUser?.Phone;

            if (!_dialogService.ShowGuestInfoDialog(initialName, initialPhone, ValidateGuestPhone))
            {
                StatusMessage = "Ввод данных гостя отменён.";
                return;
            }

            try
            {
                var booking = _dbService.CreateBooking(
                    _dialogService.GuestFullName,
                    _dialogService.GuestPhone,
                    _currentUser?.Id,
                    SelectedRoom,
                    CheckInDate,
                    CheckOutDate);

                CurrentGuest = booking.Guest;
                StatusMessage = "Бронирование создано.";
                LoadData();
            }
            catch (Exception ex)
            {
                StatusMessage = "Ошибка бронирования: " + GetFullMessage(ex);
            }
        }

        //возвращает текст ошибки, если телефон нельзя использовать, иначе null
        private string ValidateGuestPhone(string normalizedPhone)
        {
            try
            {
                if (!_dbService.IsPhoneLinkedToAccount(normalizedPhone, _currentUser?.Id))
                    return null;

                return _currentUser == null
                    ? "Этот номер привязан к аккаунту. Войдите в аккаунт через главное меню (кнопка «На главный экран»)."
                    : "Этот номер привязан к другому аккаунту.";
            }
            catch (Exception ex)
            {
                return "Ошибка БД: " + GetFullMessage(ex);
            }
        }

        private void ExecuteAddService()
        {
            try
            {
                _dbService.AddServiceToBooking(SelectedBooking.Id, SelectedService.Id, DateTime.Today);
                StatusMessage = "Услуга добавлена к бронированию.";
                LoadData();
            }
            catch (Exception ex)
            {
                StatusMessage = "Ошибка добавления услуги: " + GetFullMessage(ex);
            }
        }

        private static string GetFullMessage(Exception ex)
        {
            while (ex.InnerException != null)
                ex = ex.InnerException;
            return ex.Message;
        }
    }
}