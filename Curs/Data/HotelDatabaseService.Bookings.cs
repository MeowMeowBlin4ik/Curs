using System;
using System.Collections.Generic;
using System.Linq;
using Curs.Models;
using Curs.Data.Repositories;
using Curs.Data.Repositories.Interfaces;

namespace Curs.Data
{
    public partial class HotelDatabaseService
    {
        public List<Booking> GetBookings(int? guestId = null)
        {
            using (var db = new HotelDbContext())
            {
                IBookingRepository bookings = new BookingRepository(db);
                return bookings.GetAll(guestId);
            }
        }

        public Guest FindGuestByUser(int userId)
        {
            using (var db = new HotelDbContext())
            {
                IGuestRepository guests = new GuestRepository(db);
                return guests.GetByUserId(userId);
            }
        }

        public bool IsPhoneLinkedToAccount(string normalizedPhone, int? currentUserId)
        {
            using (var db = new HotelDbContext())
            {
                IGuestRepository guests = new GuestRepository(db);
                return guests.GetLinkedGuests()
                    .Any(g => g.UserId != currentUserId && SamePhone(g.Phone, normalizedPhone));
            }
        }

        public Booking CreateBooking(string fullName, string phone, int? userId, Room room,
            DateTime checkIn, DateTime checkOut, bool allowPhoneLinkedToAccount = false)
        {
            if (room == null)
                throw new ArgumentException("Не выбран номер.");
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Не указано ФИО гостя.");
            if (!TryNormalizePhone(phone, out string normalizedPhone))
                throw new ArgumentException("Телефон указан неверно.");
            if (checkOut.Date <= checkIn.Date)
                throw new ArgumentException("Дата выезда должна быть позже даты заезда.");

            // Гость не может использовать телефон чужого аккаунта; сотрудник может.
            if (!allowPhoneLinkedToAccount && IsPhoneLinkedToAccount(normalizedPhone, userId))
                throw new InvalidOperationException("Этот номер привязан к аккаунту. Войдите в аккаунт через главное меню.");

            using (var db = new HotelDbContext())
            {
                IRoomRepository rooms = new RoomRepository(db);
                IBookingRepository bookings = new BookingRepository(db);
                var dbRoom = rooms.GetById(room.Id);

                if (dbRoom == null)
                    throw new InvalidOperationException("Номер не найден.");
                if (dbRoom.Status != RoomStatus.Available)
                    throw new InvalidOperationException("Номер уже занят.");

                var guest = FindOrCreateGuest(db, fullName.Trim(), normalizedPhone, userId,
                    allowPhoneLinkedToAccount);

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

                bookings.Add(booking);
                dbRoom.SetStatus(RoomStatus.Occupied);
                db.SaveChanges();
                return booking;
            }
        }

        private static Guest FindOrCreateGuest(HotelDbContext db, string fullName, string phone,
            int? userId, bool includeAccountGuests = false)
        {
            IGuestRepository guests = new GuestRepository(db);

            if (userId.HasValue)
            {
                var own = guests.GetByUserId(userId.Value);
                if (own != null)
                    return own;
            }

            var candidates = includeAccountGuests
                ? guests.GetAll()
                : guests.GetUnlinkedGuests();

            var found = candidates.FirstOrDefault(g => SamePhone(g.Phone, phone));
            if (found != null)
            {
                if (userId.HasValue)
                    found.UserId = userId;
                return found;
            }

            var card = new Guest { FullName = fullName, Phone = phone, UserId = userId };
            guests.Add(card);
            return card;
        }

        public void SetBookingStatus(int bookingId, BookingStatus newStatus, RoomStatus? roomStatus = null)
        {
            using (var db = new HotelDbContext())
            {
                IBookingRepository bookings = new BookingRepository(db);
                var booking = bookings.GetByIdWithRoom(bookingId);
                if (booking == null)
                    return;

                booking.BookingStatus = newStatus;
                if (roomStatus.HasValue && booking.Room != null)
                    booking.Room.SetStatus(roomStatus.Value);

                db.SaveChanges();
            }
        }
    }
}
