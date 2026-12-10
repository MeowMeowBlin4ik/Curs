using System;
using System.Windows.Input;
using Curs.Data;
using Curs.Models;

namespace Curs.ViewModels
{
    public class GuestInfoViewModel : ObservableObject
    {
        private readonly Func<string, string> _validatePhone;
        private string _fullName;
        private string _phone;
        private string _errorMessage;

        public GuestInfoViewModel(string fullName = null, string phone = null, Func<string, string> validatePhone = null)
        {
            _fullName = fullName;
            _phone = phone;
            _validatePhone = validatePhone;

            OkCommand = new RelayCommand(
                _ => ExecuteOk(),
                _ => !string.IsNullOrWhiteSpace(FullName) && !string.IsNullOrWhiteSpace(Phone));
            CancelCommand = new RelayCommand(_ => CloseRequested?.Invoke(false));
        }

        public string FullName
        {
            get => _fullName;
            set
            {
                if (SetProperty(ref _fullName, value))
                    ErrorMessage = null;
            }
        }

        public string Phone
        {
            get => _phone;
            set
            {
                if (SetProperty(ref _phone, value))
                    ErrorMessage = null;
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public ICommand OkCommand { get; }
        public ICommand CancelCommand { get; }

        //окно подписывается на событие и закрывается с нужным результатом
        public event Action<bool> CloseRequested;

        private void ExecuteOk()
        {
            if (!HotelDatabaseService.TryNormalizePhone(Phone, out string normalized))
            {
                ErrorMessage = "Введите телефон в формате +7 900 123-45-67.";
                return;
            }

            Phone = normalized;

            //дополнительная проверка телефона снаружи (например, привязан ли он к аккаунту)
            var phoneError = _validatePhone?.Invoke(normalized);
            if (phoneError != null)
            {
                ErrorMessage = phoneError;
                return;
            }

            CloseRequested?.Invoke(true);
        }
    }
}