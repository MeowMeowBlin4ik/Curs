using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace Curs.Models
{
    public class AddService : ObservableObject
    {
        private int _id;
        private string _name;
        private string _description;
        private int _pricePerDay;

        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public int PricePerDay
        {
            get => _pricePerDay;
            set => SetProperty(ref _pricePerDay, value);
        }
    }

    public class ServicesDetails : ObservableObject
    {
        private int _bookingId;
        private int _addServiceId;
        private int _quantity;
        private int _priceAtBooking;
        private DateTime _dateProvided;
        private AddService _addService;
        private Booking _booking;

        public int BookingId
        {
            get => _bookingId;
            set => SetProperty(ref _bookingId, value);
        }

        public int AddServiceId
        {
            get => _addServiceId;
            set => SetProperty(ref _addServiceId, value);
        }

        public virtual AddService AddService
        {
            get => _addService;
            set => SetProperty(ref _addService, value);
        }

        public virtual Booking Booking
        {
            get => _booking;
            set => SetProperty(ref _booking, value);
        }

        public int Quantity
        {
            get => _quantity;
            set => SetProperty(ref _quantity, value);
        }

        public int PriceAtBooking
        {
            get => _priceAtBooking;
            set => SetProperty(ref _priceAtBooking, value);
        }

        public DateTime DateProvided
        {
            get => _dateProvided;
            set => SetProperty(ref _dateProvided, value);
        }
    }

    public class Booking : ObservableObject
    {
        private int _id;
        private int _guestId;
        private int _roomId;
        private DateTime _checkInDate;
        private DateTime _checkOutDate;
        private BookingStatus _bookingStatus;
        private int _totalPrice;
        private Guest _guest;
        private Room _room;

        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public int GuestId
        {
            get => _guestId;
            set => SetProperty(ref _guestId, value);
        }

        public virtual Guest Guest
        {
            get => _guest;
            set => SetProperty(ref _guest, value);
        }

        public int RoomId
        {
            get => _roomId;
            set => SetProperty(ref _roomId, value);
        }

        public virtual Room Room
        {
            get => _room;
            set => SetProperty(ref _room, value);
        }

        public DateTime CheckInDate
        {
            get => _checkInDate;
            set => SetProperty(ref _checkInDate, value);
        }

        public DateTime CheckOutDate
        {
            get => _checkOutDate;
            set => SetProperty(ref _checkOutDate, value);
        }

        public BookingStatus BookingStatus
        {
            get => _bookingStatus;
            set => SetProperty(ref _bookingStatus, value);
        }

        //текстовое представление для столбца booking_status
        public string BookingStatusText
        {
            get => _bookingStatus.ToString();
            set
            {
                if (!Enum.TryParse(value, true, out BookingStatus parsed))
                    throw new InvalidOperationException("Неизвестный статус бронирования: " + value);
                BookingStatus = parsed;
            }
        }

        public int TotalPrice
        {
            get => _totalPrice;
            set => SetProperty(ref _totalPrice, value);
        }

        public virtual ObservableCollection<ServicesDetails> ServiceDetails { get; set; } = new ObservableCollection<ServicesDetails>();

        public void AddServiceDetail(AddService service, int quantity, DateTime dateProvided)
        {
            if (service == null || quantity <= 0) return;

            var detail = new ServicesDetails
            {
                BookingId = Id,
                AddServiceId = service.Id,
                AddService = service,
                Quantity = quantity,
                PriceAtBooking = service.PricePerDay,
                DateProvided = dateProvided
            };

            ServiceDetails.Add(detail);
            RecalculateTotalPrice();
        }

        public void RecalculateTotalPrice()
        {
            var nights = Math.Max(1, (CheckOutDate.Date - CheckInDate.Date).Days);
            var roomCost = nights * (Room?.RoomType?.PricePerNight ?? 0);
            var servicesCost = ServiceDetails.Sum(s => s.Quantity * s.PriceAtBooking);
            TotalPrice = roomCost + servicesCost;
        }

        //подпись статуса для интерфейса
        public string BookingStatusDisplay
        {
            get
            {
                switch (BookingStatus)
                {
                    case BookingStatus.Reserved: return "Забронировано";
                    case BookingStatus.Cancelled: return "Отменено";
                    case BookingStatus.Settled: return "Заселён";
                    case BookingStatus.Completed: return "Завершено";
                    default: return BookingStatus.ToString();
                }
            }
        }

        //список заказанных услуг одной строкой
        public string ServicesSummary
        {
            get
            {
                var items = ServiceDetails
                    .Where(sd => sd.AddService != null)
                    .GroupBy(sd => sd.AddService.Name)
                    .Select(group => group.Key + " ×" + group.Count());

                var text = string.Join(", ", items);

                return text.Length == 0 ? "-" : text;
            }
        }
    }
}