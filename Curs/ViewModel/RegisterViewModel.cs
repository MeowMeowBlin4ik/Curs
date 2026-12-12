using System;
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
        private string _confirmPassword;
        private string _fullName;
        private string _phone;
        private string _errorMessage;

        public RegisterViewModel(HotelDatabaseService dbService = null)
        {
            _dbService = dbService ?? new HotelDatabaseService();
            RegisterCommand = new RelayCommand(_ => ExecuteRegister(), _ => CanExecuteRegister());
        }

        public string Login
        {
            get => _login;
            set => Update(ref _login, value);
        }

        public string Password
        {
            get => _password;
            set => Update(ref _password, value);
        }

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set => Update(ref _confirmPassword, value);
        }

        public string FullName
        {
            get => _fullName;
            set => Update(ref _fullName, value);
        }

        public string Phone
        {
            get => _phone;
            set => Update(ref _phone, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public ICommand RegisterCommand { get; }

        public event Action<User> RegistrationSucceeded;

        //при любом изменении поля сбрасываем ошибку и обновляем доступность кнопки
        private void Update(ref string field, string value)
        {
            if (SetProperty(ref field, value))
            {
                ErrorMessage = null;
                CommandManager.InvalidateRequerySuggested();
            }
        }

        private bool CanExecuteRegister()
        {
            return !string.IsNullOrWhiteSpace(Login)
                && !string.IsNullOrWhiteSpace(FullName)
                && !string.IsNullOrWhiteSpace(Phone)
                && !string.IsNullOrEmpty(Password)
                && !string.IsNullOrEmpty(ConfirmPassword);
        }

        private void ExecuteRegister()
        {
            var login = Login.Trim();

            if (login.Length < 3)
            {
                ErrorMessage = "Логин должен быть не короче 3 символов.";
                return;
            }

            if (Password.Length < 6)
            {
                ErrorMessage = "Пароль должен быть не короче 6 символов.";
                return;
            }

            if (Password != ConfirmPassword)
            {
                ErrorMessage = "Пароли не совпадают.";
                return;
            }

            var user = new User
            {
                Login = login,
                Password = Password,
                FullName = FullName.Trim(),
                Phone = Phone.Trim()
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
                ErrorMessage = "Ошибка регистрации: " + GetFullMessage(ex);
            }
        }

        private static string GetFullMessage(Exception ex)
        {
            while (ex.InnerException != null)
                ex = ex.InnerException;
            return ex.Message;
        }
    }
}