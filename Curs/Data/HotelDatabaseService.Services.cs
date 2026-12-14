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
        public List<AddService> GetAddServices()
        {
            using (var db = new HotelDbContext())
            {
                IAdditionalServiceRepository services = new AdditionalServiceRepository(db);
                return services.GetAll();
            }
        }

        public void AddServiceToBooking(int bookingId, int addServiceId, int quantity, DateTime dateProvided)
        {
            using (var db = new HotelDbContext())
            {
                IBookingRepository bookings = new BookingRepository(db);
                IAdditionalServiceRepository services = new AdditionalServiceRepository(db);
                var booking = bookings.GetByIdWithRoomAndServices(bookingId);
                var service = services.GetById(addServiceId);

                if (booking == null)
                    throw new InvalidOperationException("Бронирование не найдено.");
                if (service == null)
                    throw new InvalidOperationException("Услуга не найдена.");
                if (quantity <= 0)
                    throw new InvalidOperationException("Количество услуги должно быть больше нуля.");
                if (booking.BookingStatus != BookingStatus.Reserved && booking.BookingStatus != BookingStatus.Settled)
                    throw new InvalidOperationException("Услуги можно добавлять только к активному бронированию.");
                if (booking.CheckOutDate.Date <= DateTime.Today)
                    throw new InvalidOperationException("Период бронирования уже закончился.");

                var todayOrCheckIn = booking.CheckInDate.Date > DateTime.Today
                    ? booking.CheckInDate.Date : DateTime.Today;
                var date = dateProvided.Date;

                // SPA, мини-бар и поздний выезд — разовые услуги без выбора даты.
                if (addServiceId == 3 || addServiceId == 6 || addServiceId == 7)
                {
                    date = DateTime.Today;
                }
                // Трансфер может быть оказан и в день выезда.
                else if (addServiceId == 4)
                {
                    if (date < todayOrCheckIn || date > booking.CheckOutDate.Date)
                        throw new InvalidOperationException("Дата трансфера должна находиться в пределах оставшейся части бронирования.");
                }
                // Завтрак, парковка и уборка — по дням проживания, без дня выезда.
                else if (date < todayOrCheckIn || date >= booking.CheckOutDate.Date)
                {
                    throw new InvalidOperationException("Дата услуги должна находиться в пределах оставшегося проживания.");
                }

                var existing = booking.ServiceDetails
                    .FirstOrDefault(sd => sd.AddServiceId == service.Id && sd.DateProvided.Date == date);

                if (existing != null)
                {
                    existing.Quantity += quantity;
                }
                else
                {
                    services.AddDetail(new ServicesDetails
                    {
                        BookingId = booking.Id,
                        AddServiceId = service.Id,
                        Quantity = quantity,
                        PriceAtBooking = service.PricePerDay,
                        DateProvided = date
                    });
                }

                booking.RecalculateTotalPrice();
                db.SaveChanges();
            }
        }
    }
}
