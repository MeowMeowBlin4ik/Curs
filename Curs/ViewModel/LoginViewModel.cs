using System;
using System.Windows.Controls;
using System.Windows.Input;
using Curs.Data;
using Curs.Models;

namespace Curs.ViewModels
{
    public class LoginViewModel : ObservableObject
    {
        private readonly HotelDatabaseService _dbService;
        private string _login;
        private string _password;
        private string _errorMessage;

        public LoginViewModel(HotelDatabaseService dbService = null)
        {
            _dbService = dbService ?? new HotelDatabaseService();
            LoginCommand = new RelayCommand(ExecuteLogin, CanExecuteLogin);
        }

        public string Login
        {
            get => _login;
            set
            {
                if (SetProperty(ref _login, value))
                    ErrorMessage = null;
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                if (SetProperty(ref _password, value))
                    ErrorMessage = null;
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public ICommand LoginCommand { get; }

        public event Action<User> LoginSucceeded;

        private bool CanExecuteLogin(object parameter)
        {
            //пароль берём из PasswordBox, к нему нельзя привязаться напрямую
            var password = (parameter as PasswordBox)?.Password;
            return !string.IsNullOrWhiteSpace(Login) && !string.IsNullOrEmpty(password);
        }

        private void ExecuteLogin(object parameter)
        {
            if (parameter is PasswordBox pwdBox)
            {
                Password = pwdBox.Password;
            }

            try
            {
                var user = _dbService.Authenticate(Login.Trim(), Password);
                if (user == null)
                {
                    ErrorMessage = "Неверный логин или пароль.";
                    return;
                }

                ErrorMessage = null;
                LoginSucceeded?.Invoke(user);
            }
            catch (Exception ex)
            {
                ErrorMessage = "Ошибка подключения к БД: " + ex.Message;
            }
        }
    }
}