using System;
using System.Windows.Controls;
using System.Windows.Input;
using Curs.Data;
using Curs.Models;

namespace Curs.ViewModels
{
    public class RegisterViewModel : ObservableObject
    {
        private readonly HotelDatabaseService _dbService;
        private string _login;
        private string _password;
        private string _fullName;
        private string _phone;
        private string _errorMessage;

        public RegisterViewModel(HotelDatabaseService dbService = null)
        {
            _dbService = dbService ?? new HotelDatabaseService();
            RegisterCommand = new RelayCommand(ExecuteRegister, CanExecuteRegister);
        }

        public string Login
        {
            get => _login;
            set => SetProperty(ref _login, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string FullName
        {
            get => _fullName;
            set => SetProperty(ref _fullName, value);
        }

        public string Phone
        {
            get => _phone;
            set => SetProperty(ref _phone, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public ICommand RegisterCommand { get; }

        public event Action<User> RegistrationSucceeded;

        private bool CanExecuteRegister(object parameter)
        {
            var pwd = !string.IsNullOrEmpty(Password)
                ? Password
                : (parameter as PasswordBox)?.Password;

            return !string.IsNullOrWhiteSpace(Login)
                && !string.IsNullOrWhiteSpace(pwd)
                && !string.IsNullOrWhiteSpace(FullName);
        }

        private void ExecuteRegister(object parameter)
        {
            if (parameter is PasswordBox pwdBox)
            {
                Password = pwdBox.Password;
            }

            var user = new User
            {
                Login = Login.Trim(),
                Password = Password,
                FullName = FullName.Trim(),
                Phone = Phone?.Trim()
            };

            try
            {
                if (!_dbService.RegisterUser(user, out string error))
                {
                    ErrorMessage = error;
                    return;
                }

                ErrorMessage = null;
                RegistrationSucceeded?.Invoke(user);
            }
            catch (Exception ex)
            {
                ErrorMessage = "Ошибка регистрации: " + ex.Message;
            }
        }
    }
}