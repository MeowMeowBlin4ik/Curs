using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Curs.Models;

namespace Curs.Data
{
    public partial class HotelDatabaseService
    {
        public ReportData GetReportData(DateTime fromDate, DateTime toDate)
        {
            fromDate = fromDate.Date;
            toDate = toDate.Date;
            if (toDate < fromDate)
                throw new ArgumentException("Дата окончания не может быть раньше даты начала.");

            using (var db = new HotelDbContext())
            {
                var periodEndExclusive = toDate.AddDays(1);

                var bookings = db.Bookings
                    .Include(b => b.Room.RoomType)
                    .Include(b => b.ServiceDetails)
                    .Where(b => b.CheckInDate >= fromDate && b.CheckInDate < periodEndExclusive)
                    .ToList();

                return CalculateReportData(bookings);
            }
        }

        /// <summary>
        /// Чистая бизнес-логика расчёта отчёта по списку бронирований.
        /// Вынесена для модульного тестирования без обращения к БД.
        /// Отменённые бронирования учитываются в статистике количества,
        /// но не включаются в расчётную стоимость.
        /// </summary>
        public static ReportData CalculateReportData(IList<Booking> bookings)
        {
            if (bookings == null)
                bookings = new List<Booking>();

            var chargeableBookings = bookings.Where(b => b.BookingStatus != BookingStatus.Cancelled).ToList();
            var bookingServiceCost = chargeableBookings.Sum(b =>
                (decimal)(b.ServiceDetails?.Sum(sd => sd.PriceAtBooking) ?? 0));
            var bookingTotal = chargeableBookings.Sum(b => (decimal)b.TotalPrice);

            return new ReportData
            {
                BookingCount = bookings.Count,
                ReservedCount = bookings.Count(b => b.BookingStatus == BookingStatus.Reserved),
                SettledCount = bookings.Count(b => b.BookingStatus == BookingStatus.Settled),
                CompletedCount = bookings.Count(b => b.BookingStatus == BookingStatus.Completed),
                CancelledCount = bookings.Count(b => b.BookingStatus == BookingStatus.Cancelled),
                BookingRevenue = bookingTotal,
                BookingServiceRevenue = bookingServiceCost,
                RoomRevenue = bookingTotal - bookingServiceCost
            };
        }

        public List<ServiceReportRow> GetServiceReport(DateTime fromDate, DateTime toDate)
        {
            var periodEndExclusive = toDate.Date.AddDays(1);
            using (var db = new HotelDbContext())
            {
                return db.ServiceDetails
                    .Include(sd => sd.AddService)
                    .Where(sd => sd.DateProvided >= fromDate.Date && sd.DateProvided < periodEndExclusive)
                    .ToList()
                    .Where(sd => sd.AddService != null)
                    .GroupBy(sd => sd.AddService.Name)
                    .Select(g => new ServiceReportRow
                    {
                        ServiceName = g.Key,
                        Count = g.Count(),
                        TotalCost = g.Sum(sd => (decimal)sd.PriceAtBooking)
                    })
                    .OrderByDescending(x => x.Count)
                    .ToList();
            }
        }

        public List<RoomTypeReportRow> GetRoomTypeReport(DateTime fromDate, DateTime toDate)
        {
            var periodEndExclusive = toDate.Date.AddDays(1);
            using (var db = new HotelDbContext())
            {
                return db.Bookings
                    .Include(b => b.Room.RoomType)
                    .Where(b => b.CheckInDate >= fromDate.Date && b.CheckInDate < periodEndExclusive
                                && b.BookingStatusText != "Cancelled")
                    .ToList()
                    .Where(b => b.Room != null && b.Room.RoomType != null)
                    .GroupBy(b => b.Room.RoomType.Name)
                    .Select(g => new RoomTypeReportRow
                    {
                        RoomTypeName = g.Key,
                        BookingCount = g.Count()
                    })
                    .OrderByDescending(x => x.BookingCount)
                    .ToList();
            }
        }
    }
}
