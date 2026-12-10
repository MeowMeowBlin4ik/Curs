using System;
using System.Linq;
using System.Windows;
using Curs.ViewModels;

namespace Curs.Services
{
    public interface IDialogService
    {
        string GuestFullName { get; }
        string GuestPhone { get; }

        //открывает окно ввода ФИО и телефона, возвращает false при отмене
        //validatePhone получает нормализованный телефон и возвращает текст ошибки или null
        bool ShowGuestInfoDialog(string fullName, string phone, Func<string, string> validatePhone);
    }

    public class DefaultDialogService : IDialogService
    {
        public string GuestFullName { get; private set; }
        public string GuestPhone { get; private set; }

        public bool ShowGuestInfoDialog(string fullName, string phone, Func<string, string> validatePhone)
        {
            var viewModel = new GuestInfoViewModel(fullName, phone, validatePhone);
            var window = new GuestInfoWindow(viewModel);

            var owner = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive);
            if (owner != null)
            {
                window.Owner = owner;
                window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            }

            if (window.ShowDialog() != true)
                return false;

            GuestFullName = viewModel.FullName.Trim();
            GuestPhone = viewModel.Phone;
            return true;
        }
    }
}