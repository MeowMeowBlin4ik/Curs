using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Curs.Data;
using Curs.Models;

namespace Curs.ViewModels
{
    public class ReportsViewModel : ObservableObject
    {
        private readonly HotelDatabaseService _dbService;
        private DateTime? _fromDate;
        private DateTime? _toDate;
        private string _statusMessage;
        private int _bookingCount;
        private int _reservedCount;
        private int _settledCount;
        private int _completedCount;
        private int _cancelledCount;
        private decimal _bookingRevenue;
        private decimal _roomRevenue;
        private decimal _bookingServiceRevenue;

        public ReportsViewModel()
        {
            _dbService = new HotelDatabaseService();
            ServiceRows = new ObservableCollection<ServiceReportRow>();
            RoomTypeRows = new ObservableCollection<RoomTypeReportRow>();
            FromDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            ToDate = DateTime.Today;
            GenerateCommand = new RelayCommand(_ => GenerateReport());
            GenerateReport();
        }

        public DateTime? FromDate { get => _fromDate; set => SetProperty(ref _fromDate, value); }
        public DateTime? ToDate { get => _toDate; set => SetProperty(ref _toDate, value); }
        public string StatusMessage { get => _statusMessage; set => SetProperty(ref _statusMessage, value); }
        public int BookingCount { get => _bookingCount; set => SetProperty(ref _bookingCount, value); }
        public int ReservedCount { get => _reservedCount; set => SetProperty(ref _reservedCount, value); }
        public int SettledCount { get => _settledCount; set => SetProperty(ref _settledCount, value); }
        public int CompletedCount { get => _completedCount; set => SetProperty(ref _completedCount, value); }
        public int CancelledCount { get => _cancelledCount; set => SetProperty(ref _cancelledCount, value); }
        public decimal BookingRevenue { get => _bookingRevenue; set => SetProperty(ref _bookingRevenue, value); }
        public decimal RoomRevenue { get => _roomRevenue; set => SetProperty(ref _roomRevenue, value); }
        public decimal BookingServiceRevenue { get => _bookingServiceRevenue; set => SetProperty(ref _bookingServiceRevenue, value); }
        public ObservableCollection<ServiceReportRow> ServiceRows { get; }
        public ObservableCollection<RoomTypeReportRow> RoomTypeRows { get; }
        public ICommand GenerateCommand { get; }

        public void GenerateReport()
        {
            if (!FromDate.HasValue || !ToDate.HasValue)
            {
                StatusMessage = "Укажите обе даты периода.";
                return;
            }
            if (ToDate.Value.Date < FromDate.Value.Date)
            {
                StatusMessage = "Дата окончания не может быть раньше даты начала.";
                return;
            }

            try
            {
                var report = _dbService.GetReportData(FromDate.Value, ToDate.Value);
                BookingCount = report.BookingCount;
                ReservedCount = report.ReservedCount;
                SettledCount = report.SettledCount;
                CompletedCount = report.CompletedCount;
                CancelledCount = report.CancelledCount;
                BookingRevenue = report.BookingRevenue;
                RoomRevenue = report.RoomRevenue;
                BookingServiceRevenue = report.BookingServiceRevenue;

                ServiceRows.Clear();
                var serviceRows = _dbService.GetServiceReport(FromDate.Value, ToDate.Value);
                var maxServiceCount = serviceRows.Count == 0 ? 0 : serviceRows.Max(x => x.Count);
                foreach (var row in serviceRows)
                {
                    row.SharePercent = maxServiceCount == 0 ? 0 : row.Count * 100.0 / maxServiceCount;
                    ServiceRows.Add(row);
                }

                RoomTypeRows.Clear();
                var roomTypeRows = _dbService.GetRoomTypeReport(FromDate.Value, ToDate.Value);
                var maxRoomTypeCount = roomTypeRows.Count == 0 ? 0 : roomTypeRows.Max(x => x.BookingCount);
                foreach (var row in roomTypeRows)
                {
                    row.SharePercent = maxRoomTypeCount == 0 ? 0 : row.BookingCount * 100.0 / maxRoomTypeCount;
                    RoomTypeRows.Add(row);
                }

                StatusMessage = "Отчёт сформирован за период " + FromDate.Value.ToString("dd.MM.yyyy") + " — " + ToDate.Value.ToString("dd.MM.yyyy");
            }
            catch (Exception ex)
            {
                StatusMessage = "Не удалось сформировать отчёт: " + ex.Message;
            }
        }
    }
}
