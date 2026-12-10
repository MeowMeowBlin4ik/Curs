using System;

namespace Curs.Models
{
    public class User : ObservableObject
    {
        private int _id;
        private string _login;
        private string _password;
        private string _fullName;
        private string _phone;

        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public string Login
        {
            get => _login;
            set => SetProperty(ref _login, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string FullName
        {
            get => _fullName;
            set => SetProperty(ref _fullName, value);
        }

        public string Phone
        {
            get => _phone;
            set => SetProperty(ref _phone, value);
        }

        public bool LoginUser(string login, string password)
        {
            return !string.IsNullOrWhiteSpace(login)
                && Login == login
                && Password == password;
        }

        public void Logout()
        {
        }
    }

    //карточка гостя: отдельная сущность, привязка к аккаунту необязательна
    public class Guest : ObservableObject
    {
        private int _id;
        private string _fullName;
        private string _phone;
        private int? _userId;

        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public string FullName
        {
            get => _fullName;
            set => SetProperty(ref _fullName, value);
        }

        public string Phone
        {
            get => _phone;
            set => SetProperty(ref _phone, value);
        }

        public int? UserId
        {
            get => _userId;
            set => SetProperty(ref _userId, value);
        }

        public Booking CreateBooking(Room room, DateTime checkIn, DateTime checkOut)
        {
            var nights = Math.Max(1, (checkOut.Date - checkIn.Date).Days);
            var rate = room?.RoomType?.PricePerNight ?? 0;

            return new Booking
            {
                GuestId = Id,
                Guest = this,
                RoomId = room?.Id ?? 0,
                Room = room,
                CheckInDate = checkIn.Date,
                CheckOutDate = checkOut.Date,
                BookingStatus = BookingStatus.Reserved,
                TotalPrice = nights * rate
            };
        }
    }

    public class Admin : User
    {
        private string _accessLevel;

        //в БД access_level это строка (ссылка на access_levels.name)
        public string AccessLevel
        {
            get => _accessLevel;
            set => SetProperty(ref _accessLevel, value);
        }
    }

    public class Receptionist : User
    {
        private int _employeeId;

        public int EmployeeId
        {
            get => _employeeId;
            set => SetProperty(ref _employeeId, value);
        }

        public void ProcessCheckIn(Booking booking)
        {
            if (booking == null) return;
            booking.BookingStatus = BookingStatus.Settled;
            if (booking.Room != null)
            {
                booking.Room.SetStatus(RoomStatus.Occupied);
            }
        }

        public Booking CreateBooking(Guest guest, Room room, DateTime checkIn, DateTime checkOut)
        {
            return guest?.CreateBooking(room, checkIn, checkOut);
        }
    }
}