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

        public void CreateAdditionalService(string name, string description, int pricePerDay, string serviceType)
        {
            ValidateAdditionalService(name, pricePerDay, serviceType);

            using (var db = new HotelDbContext())
            {
                var repository = new AdditionalServiceRepository(db);
                repository.Add(new AddService
                {
                    Name = name.Trim(),
                    Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
                    PricePerDay = pricePerDay,
                    ServiceType = serviceType
                });
                db.SaveChanges();
            }
        }

        public void UpdateAdditionalService(int id, string name, string description, int pricePerDay, string serviceType)
        {
            ValidateAdditionalService(name, pricePerDay, serviceType);

            using (var db = new HotelDbContext())
            {
                var repository = new AdditionalServiceRepository(db);
                if (repository.GetById(id) == null)
                    throw new InvalidOperationException("Дополнительная услуга не найдена.");

                repository.Update(new AddService
                {
                    Id = id,
                    Name = name.Trim(),
                    Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
                    PricePerDay = pricePerDay,
                    ServiceType = serviceType
                });
                db.SaveChanges();
            }
        }

        public void DeleteAdditionalService(int id)
        {
            using (var db = new HotelDbContext())
            {
                // Нельзя удалять услугу, которая уже использовалась в бронированиях:
                // это сохранит историю оказанных услуг и позволит строить отчёты.
                bool isUsed = db.ServiceDetails.Any(sd => sd.AddServiceId == id);
                if (isUsed)
                    throw new InvalidOperationException(
                        "Нельзя удалить эту услугу: она уже добавлялась в бронирования. Чтобы сохранить историю и отчёты, оставьте её в каталоге.");

                var repository = new AdditionalServiceRepository(db);
                var service = repository.GetById(id);
                if (service == null)
                    throw new InvalidOperationException("Дополнительная услуга не найдена.");

                repository.Delete(service);
                db.SaveChanges();
            }
        }

        private static void ValidateAdditionalService(string name, int pricePerDay, string serviceType)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidOperationException("Введите название услуги.");
            if (pricePerDay <= 0)
                throw new InvalidOperationException("Стоимость услуги должна быть больше нуля.");

            if (serviceType != AdditionalServiceTypes.Daily &&
                serviceType != AdditionalServiceTypes.SingleDate &&
                serviceType != AdditionalServiceTypes.OneTime &&
                serviceType != AdditionalServiceTypes.CheckoutDate)
                throw new InvalidOperationException("Выберите корректный тип услуги.");
        }

        public void AddServiceToBooking(int bookingId, int addServiceId, DateTime dateProvided)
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
                if (booking.BookingStatus != BookingStatus.Reserved && booking.BookingStatus != BookingStatus.Settled)
                    throw new InvalidOperationException("Услуги можно добавлять только к активному бронированию.");
                if (booking.CheckOutDate.Date <= DateTime.Today)
                    throw new InvalidOperationException("Период бронирования уже закончился.");

                var todayOrCheckIn = booking.CheckInDate.Date > DateTime.Today
                    ? booking.CheckInDate.Date : DateTime.Today;
                var date = dateProvided.Date;

                if (service.ServiceType == AdditionalServiceTypes.OneTime)
                {
                    date = todayOrCheckIn;
                }
                else if (service.ServiceType == AdditionalServiceTypes.CheckoutDate)
                {
                    date = booking.CheckOutDate.Date;
                }
                else if (service.ServiceType == AdditionalServiceTypes.SingleDate)
                {
                    if (date < todayOrCheckIn || date > booking.CheckOutDate.Date)
                        throw new InvalidOperationException("Дата услуги должна находиться в пределах оставшейся части бронирования.");
                }
                else if (service.ServiceType == AdditionalServiceTypes.Daily)
                {
                    if (date < todayOrCheckIn || date >= booking.CheckOutDate.Date)
                        throw new InvalidOperationException("Дата услуги должна находиться в пределах оставшегося проживания.");
                }
                else
                {
                    throw new InvalidOperationException("У услуги указан неизвестный тип.");
                }

                var existing = booking.ServiceDetails
                    .FirstOrDefault(sd => sd.AddServiceId == service.Id && sd.DateProvided.Date == date);

                // Одна услуга хранится одной записью на конкретную дату.
                // Повторный вызов не увеличивает количество и не меняет стоимость.
                if (existing == null)
                {
                    services.AddDetail(new ServicesDetails
                    {
                        BookingId = booking.Id,
                        AddServiceId = service.Id,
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
