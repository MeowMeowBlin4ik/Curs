using System;

namespace Curs.Models
{
    public class ServiceReportRow
    {
        public string ServiceName { get; set; }
        public int Count { get; set; }
        public decimal TotalCost { get; set; }
        public double SharePercent { get; set; }
    }

    public class RoomTypeReportRow
    {
        public string RoomTypeName { get; set; }
        public int BookingCount { get; set; }
        public double SharePercent { get; set; }
    }

    public class ReportData
    {
        public int BookingCount { get; set; }
        public int ReservedCount { get; set; }
        public int SettledCount { get; set; }
        public int CompletedCount { get; set; }
        public int CancelledCount { get; set; }
        public decimal BookingRevenue { get; set; }
        public decimal RoomRevenue { get; set; }
        public decimal BookingServiceRevenue { get; set; }
    }
}
