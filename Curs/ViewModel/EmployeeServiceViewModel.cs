using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Curs.Models;

namespace Curs.ViewModels
{
    public class EmployeeServiceViewModel : ObservableObject
    {
        private readonly Booking _booking;
        private AddService _selectedService;
        private DateTime? _selectedDate;
        private DateTime? _startDate;
        private DateTime? _endDate;
        private string _errorMessage;

        public EmployeeServiceViewModel(Booking booking, System.Collections.Generic.IEnumerable<AddService> services)
        {
            _booking = booking ?? throw new ArgumentNullException(nameof(booking));
            Services = new ObservableCollection<AddService>(services ?? Enumerable.Empty<AddService>());
            _selectedService = Services.FirstOrDefault();
            _selectedDate = DateMin;
            _startDate = DateMin;
            _endDate = DateMin;
            ConfirmCommand = new RelayCommand(_ => Confirm());
            CancelCommand = new RelayCommand(_ => CloseRequested?.Invoke(false));
        }

        public ObservableCollection<AddService> Services { get; }
        public string BookingInfo => $"Бронь №{_booking.Id} • {_booking.Guest?.FullName} • номер {_booking.Room?.Number}";

        public AddService SelectedService
        {
            get => _selectedService;
            set
            {
                if (SetProperty(ref _selectedService, value))
                {
                    OnPropertyChanged(nameof(IsDateRequired));
                    OnPropertyChanged(nameof(IsDateRangeRequired));
                    OnPropertyChanged(nameof(IsSingleDateRequired));
                    OnPropertyChanged(nameof(IsDateAutomatic));
                    OnPropertyChanged(nameof(DateMin));
                    OnPropertyChanged(nameof(DateMax));
                    SelectedDate = DateMin;
                    StartDate = DateMin;
                    EndDate = DateMin;
                }
            }
        }

        // Даты выбираются для завтрака, парковки, трансфера и уборки.
        // SPA, мини-бар и поздний выезд получают дату автоматически.
        public bool IsDateRangeRequired => SelectedService != null &&
            (SelectedService.Id == 1 || SelectedService.Id == 2 || SelectedService.Id == 5);

        public bool IsSingleDateRequired => SelectedService != null && SelectedService.Id == 4;
        public bool IsDateRequired => IsDateRangeRequired || IsSingleDateRequired;
        public bool IsDateAutomatic => !IsDateRequired;

        public DateTime DateMin => _booking.CheckInDate.Date > DateTime.Today
            ? _booking.CheckInDate.Date : DateTime.Today;

        public DateTime DateMax => SelectedService != null && SelectedService.Id == 4
            ? _booking.CheckOutDate.Date
            : _booking.CheckOutDate.Date.AddDays(-1);

        public DateTime? SelectedDate
        {
            get => _selectedDate;
            set { if (SetProperty(ref _selectedDate, value)) ErrorMessage = null; }
        }

        public DateTime? StartDate
        {
            get => _startDate;
            set { if (SetProperty(ref _startDate, value)) ErrorMessage = null; }
        }

        public DateTime? EndDate
        {
            get => _endDate;
            set { if (SetProperty(ref _endDate, value)) ErrorMessage = null; }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public ICommand ConfirmCommand { get; }
        public ICommand CancelCommand { get; }
        public event Action<bool> CloseRequested;

        public System.Collections.Generic.List<DateTime> GetDatesProvided()
        {
            if (SelectedService.Id == 7)
                return new System.Collections.Generic.List<DateTime> { _booking.CheckOutDate.Date };

            // Разовые услуги получают сегодняшнюю дату независимо от дат проживания.
            if (SelectedService.Id == 3 || SelectedService.Id == 6 || SelectedService.Id == 7)
                return new System.Collections.Generic.List<DateTime> { DateTime.Today };

            if (SelectedService.Id == 4)
                return new System.Collections.Generic.List<DateTime> { SelectedDate.Value.Date };

            var dates = new System.Collections.Generic.List<DateTime>();
            for (var date = StartDate.Value.Date; date <= EndDate.Value.Date; date = date.AddDays(1))
                dates.Add(date);
            return dates;
        }

        private void Confirm()
        {
            if (SelectedService == null)
            {
                ErrorMessage = "Выберите дополнительную услугу.";
                return;
            }

            if (IsDateRangeRequired)
            {
                if (!StartDate.HasValue || !EndDate.HasValue)
                {
                    ErrorMessage = "Укажите начало и конец периода оказания услуги.";
                    return;
                }
                if (StartDate.Value.Date < DateMin || EndDate.Value.Date > DateMax || EndDate.Value.Date < StartDate.Value.Date)
                {
                    ErrorMessage = "Период услуги должен находиться в пределах оставшегося проживания.";
                    return;
                }
            }

            if (IsSingleDateRequired && (!SelectedDate.HasValue || SelectedDate.Value.Date < DateMin || SelectedDate.Value.Date > DateMax))
            {
                ErrorMessage = "Дата трансфера должна находиться в пределах бронирования.";
                return;
            }

            CloseRequested?.Invoke(true);
        }
    }
}
