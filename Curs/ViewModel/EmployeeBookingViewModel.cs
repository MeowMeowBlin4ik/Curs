using System;
using System.Windows.Input;
using Curs.Data;
using Curs.Models;

namespace Curs.ViewModels
{
    public class EmployeeBookingViewModel : ObservableObject
    {
        private string _fullName;
        private string _phone;
        private DateTime? _checkInDate = DateTime.Today;
        private DateTime? _checkOutDate = DateTime.Today.AddDays(1);
        private string _errorMessage;

        public EmployeeBookingViewModel()
        {
            ConfirmCommand = new RelayCommand(_ => Confirm());
            CancelCommand = new RelayCommand(_ => CloseRequested?.Invoke(false));
        }

        public string FullName
        {
            get => _fullName;
            set { if (SetProperty(ref _fullName, value)) ErrorMessage = null; }
        }

        public string Phone
        {
            get => _phone;
            set { if (SetProperty(ref _phone, value)) ErrorMessage = null; }
        }

        public DateTime? CheckInDate
        {
            get => _checkInDate;
            set { if (SetProperty(ref _checkInDate, value)) ErrorMessage = null; }
        }

        public DateTime? CheckOutDate
        {
            get => _checkOutDate;
            set { if (SetProperty(ref _checkOutDate, value)) ErrorMessage = null; }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public ICommand ConfirmCommand { get; }
        public ICommand CancelCommand { get; }

        public event Action<bool> CloseRequested;

        private void Confirm()
        {
            if (string.IsNullOrWhiteSpace(FullName))
            {
                ErrorMessage = "Введите ФИО гостя.";
                return;
            }

            if (!HotelDatabaseService.TryNormalizePhone(Phone, out string normalizedPhone))
            {
                ErrorMessage = "Введите корректный номер телефона.";
                return;
            }

            if (!CheckInDate.HasValue || !CheckOutDate.HasValue)
            {
                ErrorMessage = "Укажите даты заезда и выезда.";
                return;
            }

            if (CheckOutDate.Value.Date <= CheckInDate.Value.Date)
            {
                ErrorMessage = "Дата выезда должна быть позже даты заезда.";
                return;
            }

            Phone = normalizedPhone;
            FullName = FullName.Trim();
            CloseRequested?.Invoke(true);
        }
    }
}
