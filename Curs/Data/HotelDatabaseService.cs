using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Curs.Models;

namespace Curs.Data
{
    public class HotelDatabaseService
    {
        public User Authenticate(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                return null;

            using (var db = new HotelDbContext())
            {
                return db.Users.FirstOrDefault(u => u.Login == login && u.Password == password);
            }
        }

        public bool RegisterUser(User user, out string error)
        {
            error = null;

            if (user == null
                || string.IsNullOrWhiteSpace(user.Login)
                || string.IsNullOrEmpty(user.Password)
                || string.IsNullOrWhiteSpace(user.FullName))
            {
                error = "Заполните все поля.";
                return false;
            }

            if (!TryNormalizePhone(user.Phone, out string phone))
            {
                error = "Введите телефон в формате +7 900 123-45-67.";
                return false;
            }
            user.Phone = phone;

            using (var db = new HotelDbContext())
            {
                if (db.Users.Any(u => u.Login == user.Login))
                {
                    error = "Пользователь с таким логином уже существует.";
                    return false;
                }

                //телефон должен быть свободен: ни у другого аккаунта, ни у карточки, привязанной к аккаунту
                var phoneTaken = db.Users.ToList().Any(u => SamePhone(u.Phone, phone))
                    || db.Guests.Where(g => g.UserId != null).ToList().Any(g => SamePhone(g.Phone, phone));
                if (phoneTaken)
                {
                    error = "Этот номер телефона уже привязан к аккаунту.";
                    return false;
                }

                //пользователь и его карточка гостя создаются вместе или не создаются вовсе
                using (var transaction = db.Database.BeginTransaction())
                {
                    db.Users.Add(user);
                    db.SaveChanges();

                    //карточка с этим телефоном (гостевые брони) привязывается к аккаунту
                    var card = db.Guests
                        .Where(g => g.UserId == null)
                        .ToList()
                        .FirstOrDefault(g => SamePhone(g.Phone, phone));

                    if (card != null)
                    {
                        card.UserId = user.Id;
                    }
                    else
                    {
                        db.Guests.Add(new Guest { FullName = user.FullName, Phone = phone, UserId = user.Id });
                    }

                    db.SaveChanges();
                    transaction.Commit();
                }

                return true;
            }
        }

        //приводит телефон к виду +7XXXXXXXXXX, чтобы карточку можно было искать по точному совпадению
        public static bool TryNormalizePhone(string input, out string normalized)
        {
            normalized = null;
            if (string.IsNullOrWhiteSpace(input))
                return false;

            var digits = new string(input.Where(char.IsDigit).ToArray());

            if (digits.Length == 11 && digits[0] == '8')
                digits = "7" + digits.Substring(1);
            else if (digits.Length == 10)
                digits = "7" + digits;

            if (digits.Length < 11 || digits.Length > 15)
                return false;

            normalized = "+" + digits;
            return true;
        }

        public List<Room> GetRooms()
        {
            using (var db = new HotelDbContext())
            {
                return db.Rooms
                    .Include(r => r.RoomType)
                    .OrderBy(r => r.Number)
                    .ToList();
            }
        }

        public List<RoomType> GetRoomTypes()
        {
            using (var db = new HotelDbContext())
            {
                return db.RoomTypes.OrderBy(rt => rt.Id).ToList();
            }
        }

        public List<AddService> GetAddServices()
        {
            using (var db = new HotelDbContext())
            {
                return db.AddServices.OrderBy(s => s.Id).ToList();
            }
        }

        public List<Booking> GetBookings(int? guestId = null)
        {
            using (var db = new HotelDbContext())
            {
                var query = db.Bookings
                    .Include(b => b.Guest)
                    .Include(b => b.Room)
                    .Include(b => b.Room.RoomType)
                    .Include(b => b.ServiceDetails.Select(sd => sd.AddService))
                    .AsQueryable();

                if (guestId.HasValue)
                {
                    query = query.Where(b => b.GuestId == guestId.Value);
                }

                return query.OrderByDescending(b => b.Id).ToList();
            }
        }

        public Guest FindGuestByUser(int userId)
        {
            using (var db = new HotelDbContext())
            {
                return db.Guests.FirstOrDefault(g => g.UserId == userId);
            }
        }

        //true, если карточка с этим телефоном привязана к чужому аккаунту
        public bool IsPhoneLinkedToAccount(string normalizedPhone, int? currentUserId)
        {
            using (var db = new HotelDbContext())
            {
                return db.Guests
                    .Where(g => g.UserId != null)
                    .ToList()
                    .Any(g => g.UserId != currentUserId && SamePhone(g.Phone, normalizedPhone));
            }
        }

        //находит или создаёт карточку гостя и оформляет бронь одной транзакцией
        public Booking CreateBooking(string fullName, string phone, int? userId, Room room, DateTime checkIn, DateTime checkOut, bool allowPhoneLinkedToAccount = false)
        {
            if (room == null)
                throw new ArgumentException("Не выбран номер.");
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Не указано ФИО гостя.");
            if (!TryNormalizePhone(phone, out string normalizedPhone))
                throw new ArgumentException("Телефон указан неверно.");
            if (checkOut.Date <= checkIn.Date)
                throw new ArgumentException("Дата выезда должна быть позже даты заезда.");
            // Для самостоятельного бронирования гостем телефон, привязанный к другому аккаунту, запрещён.
            // Сотрудник может оформить бронь на существующую карточку зарегистрированного гостя.
            if (!allowPhoneLinkedToAccount && IsPhoneLinkedToAccount(normalizedPhone, userId))
                throw new InvalidOperationException("Этот номер привязан к аккаунту. Войдите в аккаунт через главное меню.");

            using (var db = new HotelDbContext())
            {
                var dbRoom = db.Rooms.Include(r => r.RoomType).FirstOrDefault(r => r.Id == room.Id);
                if (dbRoom == null)
                    throw new InvalidOperationException("Номер не найден.");
                if (dbRoom.Status != RoomStatus.Available)
                    throw new InvalidOperationException("Номер уже занят.");

                var guest = FindOrCreateGuest(db, fullName.Trim(), normalizedPhone, userId, allowPhoneLinkedToAccount);

                var booking = new Booking
                {
                    Guest = guest,
                    Room = dbRoom,
                    RoomId = dbRoom.Id,
                    CheckInDate = checkIn.Date,
                    CheckOutDate = checkOut.Date,
                    BookingStatus = BookingStatus.Reserved
                };
                booking.RecalculateTotalPrice();

                db.Bookings.Add(booking);
                dbRoom.SetStatus(RoomStatus.Occupied);

                db.SaveChanges();
                return booking;
            }
        }

        private static Guest FindOrCreateGuest(HotelDbContext db, string fullName, string phone, int? userId, bool includeAccountGuests = false)
        {
            if (userId.HasValue)
            {
                //у аккаунта уже есть карточка
                var own = db.Guests.FirstOrDefault(g => g.UserId == userId.Value);
                if (own != null)
                    return own;
            }

            //ключ карточки: телефон. сравниваем в памяти, потому что форматы в БД могут отличаться
            var guests = db.Guests.AsQueryable();
            if (!includeAccountGuests)
                guests = guests.Where(g => g.UserId == null);

            var found = guests
                .ToList()
                .FirstOrDefault(g => SamePhone(g.Phone, phone));

            if (found != null)
            {
                //если бронирует зарегистрированный пользователь, привязываем карточку к аккаунту
                if (userId.HasValue)
                    found.UserId = userId;
                return found;
            }

            var card = new Guest { FullName = fullName, Phone = phone, UserId = userId };
            db.Guests.Add(card);
            return card;
        }

        private static bool SamePhone(string storedPhone, string normalizedPhone)
        {
            return TryNormalizePhone(storedPhone, out string stored) && stored == normalizedPhone;
        }

        public void SetBookingStatus(int bookingId, BookingStatus newStatus, RoomStatus? roomStatus = null)
        {
            using (var db = new HotelDbContext())
            {
                var booking = db.Bookings.Include(b => b.Room).FirstOrDefault(b => b.Id == bookingId);
                if (booking == null) return;

                booking.BookingStatus = newStatus;
                if (roomStatus.HasValue && booking.Room != null)
                {
                    booking.Room.SetStatus(roomStatus.Value);
                }

                db.SaveChanges();
            }
        }

        public void AddServiceToBooking(int bookingId, int addServiceId, int quantity, DateTime dateProvided)
        {
            using (var db = new HotelDbContext())
            {
                var booking = db.Bookings
                    .Include(b => b.Room.RoomType)
                    .Include(b => b.ServiceDetails)
                    .FirstOrDefault(b => b.Id == bookingId);
                var service = db.AddServices.Find(addServiceId);

                if (booking == null || service == null || quantity <= 0)
                    return;

                var date = dateProvided.Date;

                //услуга на эту дату уже есть: увеличиваем количество, иначе добавляем новую запись
                var existing = booking.ServiceDetails
                    .FirstOrDefault(sd => sd.AddServiceId == service.Id && sd.DateProvided == date);

                if (existing != null)
                {
                    existing.Quantity += quantity;
                }
                else
                {
                    var detail = new ServicesDetails
                    {
                        BookingId = booking.Id,
                        AddServiceId = service.Id,
                        Quantity = quantity,
                        PriceAtBooking = service.PricePerDay,
                        DateProvided = date
                    };

                    db.ServiceDetails.Add(detail);
                    booking.ServiceDetails.Add(detail);
                }

                booking.RecalculateTotalPrice();

                db.SaveChanges();
            }
        }
    }
}