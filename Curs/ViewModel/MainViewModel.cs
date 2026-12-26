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
        private string _statusMessage;
        private bool _isBookingsPage;
        private DateTime? _roomCheckInDate;
        private DateTime? _roomCheckOutDate;
        private string _additionalServiceName;
        private string _additionalServiceDescription;
        private int _additionalServicePrice;
        private string _additionalServiceType = AdditionalServiceTypes.Daily;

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
            AdditionalServiceTypeOptions = new ObservableCollection<AdditionalServiceTypeOption>
            {
                new AdditionalServiceTypeOption { Code = AdditionalServiceTypes.Daily, Title = "Ежедневная (период)" },
                new AdditionalServiceTypeOption { Code = AdditionalServiceTypes.SingleDate, Title = "На конкретную дату" },
                new AdditionalServiceTypeOption { Code = AdditionalServiceTypes.OneTime, Title = "Одноразовая (сегодня)" },
                new AdditionalServiceTypeOption { Code = AdditionalServiceTypes.CheckoutDate, Title = "В день выезда" }
            };
            Bookings = new ObservableCollection<Booking>();
            RoomCheckInDate = DateTime.Today;
            RoomCheckOutDate = DateTime.Today.AddDays(1);

            RefreshCommand = new RelayCommand(_ => LoadData());
            ApplyRoomDateFilterCommand = new RelayCommand(_ => ApplyRoomDateFilter());
            CheckInCommand = new RelayCommand(_ => ExecuteCheckIn(), _ => SelectedBooking != null);
            CompleteBookingCommand = new RelayCommand(_ => ExecuteComplete(), _ => SelectedBooking != null);
            CancelBookingCommand = new RelayCommand(_ => ExecuteCancel(), _ => SelectedBooking != null);
            CreateBookingCommand = new RelayCommand(_ => ExecuteCreateBooking());
            AddServiceCommand = new RelayCommand(_ => ExecuteAddService(), _ => SelectedBooking != null && SelectedService != null);

            OpenAddServiceCommand = new RelayCommand(_ => ExecuteOpenAddService(), _ => SelectedBooking != null);
            AddRoomCommand = new RelayCommand(_ => ExecuteAddRoom(), _ => IsAdmin);
            EditRoomCommand = new RelayCommand(_ => ExecuteEditRoom(), _ => IsAdmin && SelectedRoom != null);
            DeleteRoomCommand = new RelayCommand(_ => ExecuteDeleteRoom(), _ => IsAdmin && SelectedRoom != null);
            AddAdditionalServiceCommand = new RelayCommand(_ => ExecuteAddAdditionalService(), _ => IsAdmin);
            UpdateAdditionalServiceCommand = new RelayCommand(_ => ExecuteUpdateAdditionalService(), _ => IsAdmin && SelectedService != null);
            DeleteAdditionalServiceCommand = new RelayCommand(_ => ExecuteDeleteAdditionalService(), _ => IsAdmin && SelectedService != null);

            LoadData();
        }

        public User CurrentUser => _currentUser;
        public bool IsAdmin => _currentUser is Admin;

        public ObservableCollection<Room> Rooms { get; }
        public ObservableCollection<RoomType> RoomTypes { get; }
        public ObservableCollection<AddService> AddServices { get; }
        public ObservableCollection<Booking> Bookings { get; }

        public Booking SelectedBooking
        {
            get => _selectedBooking;
            set
            {
                if (SetProperty(ref _selectedBooking, value))
                    System.Windows.Input.CommandManager.InvalidateRequerySuggested();
            }
        }

        public Room SelectedRoom
        {
            get => _selectedRoom;
            set
            {
                if (SetProperty(ref _selectedRoom, value))
                    System.Windows.Input.CommandManager.InvalidateRequerySuggested();
            }
        }

        public DateTime? RoomCheckInDate
        {
            get => _roomCheckInDate;
            set => SetProperty(ref _roomCheckInDate, value);
        }

        public DateTime? RoomCheckOutDate
        {
            get => _roomCheckOutDate;
            set => SetProperty(ref _roomCheckOutDate, value);
        }

        public AddService SelectedService
        {
            get => _selectedService;
            set
            {
                if (SetProperty(ref _selectedService, value))
                {
                    if (value == null)
                    {
                        AdditionalServiceName = string.Empty;
                        AdditionalServiceDescription = string.Empty;
                        AdditionalServicePrice = 0;
                        AdditionalServiceType = AdditionalServiceTypes.Daily;
                    }
                    else
                    {
                        AdditionalServiceName = value.Name;
                        AdditionalServiceDescription = value.Description;
                        AdditionalServicePrice = value.PricePerDay;
                        AdditionalServiceType = value.ServiceType;
                    }
                    System.Windows.Input.CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public string AdditionalServiceName
        {
            get => _additionalServiceName;
            set => SetProperty(ref _additionalServiceName, value);
        }

        public string AdditionalServiceDescription
        {
            get => _additionalServiceDescription;
            set => SetProperty(ref _additionalServiceDescription, value);
        }

        public int AdditionalServicePrice
        {
            get => _additionalServicePrice;
            set => SetProperty(ref _additionalServicePrice, value);
        }

        public string AdditionalServiceType
        {
            get => _additionalServiceType;
            set => SetProperty(ref _additionalServiceType, value);
        }

        public ObservableCollection<AdditionalServiceTypeOption> AdditionalServiceTypeOptions { get; }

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
        public ICommand ApplyRoomDateFilterCommand { get; }
        public ICommand CheckInCommand { get; }
        public ICommand CompleteBookingCommand { get; }
        public ICommand CancelBookingCommand { get; }
        public ICommand AddServiceCommand { get; }
        public ICommand CreateBookingCommand { get; }
        public ICommand OpenAddServiceCommand { get; }
        public ICommand AddRoomCommand { get; }
        public ICommand EditRoomCommand { get; }
        public ICommand DeleteRoomCommand { get; }
        public ICommand AddAdditionalServiceCommand { get; }
        public ICommand UpdateAdditionalServiceCommand { get; }
        public ICommand DeleteAdditionalServiceCommand { get; }

        public void LoadData()
        {
            try
            {
                Rooms.Clear();
                foreach (var r in _dbService.GetRooms(RoomCheckInDate ?? DateTime.Today, RoomCheckOutDate ?? DateTime.Today.AddDays(1)))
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

        private void ApplyRoomDateFilter()
        {
            if (!RoomCheckInDate.HasValue || !RoomCheckOutDate.HasValue)
            {
                StatusMessage = "Укажите даты заезда и выезда.";
                return;
            }

            if (RoomCheckOutDate.Value.Date <= RoomCheckInDate.Value.Date)
            {
                StatusMessage = "Дата выезда должна быть позже даты заезда.";
                return;
            }

            SelectedRoom = null;
            LoadData();
            StatusMessage = "Доступность номеров обновлена на выбранный период.";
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

        private void ExecuteAddRoom()
        {
            if (!IsAdmin) return;
            var viewModel = new RoomEditViewModel(RoomTypes);
            var window = new RoomEditWindow(viewModel);
            var owner = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
            if (owner != null) window.Owner = owner;
            if (window.ShowDialog() != true) return;

            try
            {
                _dbService.CreateRoom(viewModel.Number, viewModel.Floor, viewModel.SelectedRoomType.Id);
                StatusMessage = "Номер добавлен.";
                SelectedRoom = null;
                LoadData();
            }
            catch (Exception ex) { StatusMessage = "Ошибка добавления номера: " + ex.Message; }
        }

        private void ExecuteEditRoom()
        {
            if (!IsAdmin || SelectedRoom == null) return;
            var roomId = SelectedRoom.Id;
            var viewModel = new RoomEditViewModel(RoomTypes, SelectedRoom);
            var window = new RoomEditWindow(viewModel);
            var owner = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
            if (owner != null) window.Owner = owner;
            if (window.ShowDialog() != true) return;

            try
            {
                _dbService.UpdateRoom(roomId, viewModel.Number, viewModel.Floor, viewModel.SelectedRoomType.Id);
                StatusMessage = "Данные номера изменены.";
                LoadData();
                SelectedRoom = Rooms.FirstOrDefault(r => r.Id == roomId);
            }
            catch (Exception ex) { StatusMessage = "Ошибка изменения номера: " + ex.Message; }
        }

        private void ExecuteDeleteRoom()
        {
            if (!IsAdmin || SelectedRoom == null) return;
            var room = SelectedRoom;
            var result = MessageBox.Show(
                "Удалить номер " + room.Number + "?",
                "Удаление номера",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                _dbService.DeleteRoom(room.Id);
                StatusMessage = "Номер удалён.";
                SelectedRoom = null;
                LoadData();
            }
            catch (Exception ex) { StatusMessage = "Ошибка удаления номера: " + ex.Message; }
        }

        private void ExecuteAddAdditionalService()
        {
            if (!IsAdmin) return;

            try
            {
                _dbService.CreateAdditionalService(
                    AdditionalServiceName,
                    AdditionalServiceDescription,
                    AdditionalServicePrice,
                    AdditionalServiceType);

                StatusMessage = "Дополнительная услуга добавлена.";
                LoadData();
                SelectedService = null;
            }
            catch (Exception ex)
            {
                StatusMessage = "Ошибка добавления услуги: " + ex.Message;
            }
        }

        private void ExecuteUpdateAdditionalService()
        {
            if (!IsAdmin || SelectedService == null) return;

            try
            {
                int serviceId = SelectedService.Id;
                _dbService.UpdateAdditionalService(
                    serviceId,
                    AdditionalServiceName,
                    AdditionalServiceDescription,
                    AdditionalServicePrice,
                    AdditionalServiceType);

                StatusMessage = "Дополнительная услуга изменена.";
                LoadData();
                SelectedService = AddServices.FirstOrDefault(s => s.Id == serviceId);
            }
            catch (Exception ex)
            {
                StatusMessage = "Ошибка изменения услуги: " + ex.Message;
            }
        }

        private void ExecuteDeleteAdditionalService()
        {
            if (!IsAdmin || SelectedService == null) return;

            var service = SelectedService;
            var result = MessageBox.Show(
                "Удалить услугу «" + service.Name + "»?\n\nЕсли услуга уже использовалась в бронированиях, удалить её не получится.",
                "Удаление дополнительной услуги",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                _dbService.DeleteAdditionalService(service.Id);
                StatusMessage = "Дополнительная услуга удалена.";
                SelectedService = null;
                LoadData();
            }
            catch (Exception ex)
            {
                StatusMessage = "Не удалось удалить услугу: " + ex.Message;
                MessageBox.Show(StatusMessage, "Удаление услуги", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void ExecuteCreateBooking()
        {
            if (SelectedRoom == null)
            {
                StatusMessage = "Сначала выберите номер.";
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
                _dbService.SetBookingStatus(SelectedBooking.Id, BookingStatus.Settled);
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
                _dbService.SetBookingStatus(SelectedBooking.Id, BookingStatus.Completed);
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
                _dbService.SetBookingStatus(SelectedBooking.Id, BookingStatus.Cancelled);
                StatusMessage = "Бронирование отменено.";
                LoadData();
            }
            catch (Exception ex)
            {
                StatusMessage = "Ошибка отмены: " + ex.Message;
            }
        }



        private void ExecuteOpenAddService()
        {
            try
            {
                if (SelectedBooking == null)
                {
                    MessageBox.Show("Сначала выберите бронирование.");
                    return;
                }

                int bookingId = SelectedBooking.Id;

                if (SelectedBooking.BookingStatus != BookingStatus.Reserved &&
                    SelectedBooking.BookingStatus != BookingStatus.Settled)
                {
                    MessageBox.Show("К этой брони нельзя добавлять услуги.");
                    return;
                }

                if (SelectedBooking.CheckOutDate.Date <= DateTime.Today)
                {
                    MessageBox.Show("Период бронирования уже закончился.");
                    return;
                }

                var viewModel = new EmployeeServiceViewModel(SelectedBooking, AddServices);
                var window = new EmployeeServiceWindow(viewModel);

                var owner = Application.Current.Windows
                    .OfType<Window>()
                    .FirstOrDefault(w => w.IsActive);

                if (owner != null)
                    window.Owner = owner;

                bool? result = window.ShowDialog();

                if (result != true)
                    return;

                if (viewModel.SelectedService == null)
                {
                    MessageBox.Show("Не выбрана услуга.");
                    return;
                }

                foreach (var serviceDate in viewModel.GetDatesProvided())
                {
                    _dbService.AddServiceToBooking(
                        bookingId,
                        viewModel.SelectedService.Id,
                        serviceDate);
                }

                StatusMessage = "Дополнительная услуга добавлена.";

                LoadData();

                SelectedBooking = Bookings.FirstOrDefault(b => b.Id == bookingId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "Ошибка дополнительной услуги",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void ExecuteAddService()
        {
            try
            {
                _dbService.AddServiceToBooking(SelectedBooking.Id, SelectedService.Id, DateTime.Today);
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