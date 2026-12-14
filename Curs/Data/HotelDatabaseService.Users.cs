using System;
using System.Collections.Generic;
using System.Linq;
using Curs.Models;
using Curs.Data.Repositories;
using Curs.Data.Repositories.Interfaces;

namespace Curs.Data
{
    public partial class HotelDatabaseService
    {
        public User Authenticate(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                return null;

            using (var db = new HotelDbContext())
            {
                IUserRepository users = new UserRepository(db);
                return users.GetByCredentials(login, password);
            }
        }

        public bool RegisterUser(User user, out string error)
        {
            error = null;

            if (user == null
                || string.IsNullOrWhiteSpace(user.Login)
                || string.IsNullOrEmpty(user.Password)
                || string.IsNullOrWhiteSpace(user.FullName))
            {
                error = "Заполните все поля.";
                return false;
            }

            if (!TryNormalizePhone(user.Phone, out string phone))
            {
                error = "Введите телефон в формате +7 900 123-45-67.";
                return false;
            }
            user.Phone = phone;

            using (var db = new HotelDbContext())
            {
                IUserRepository users = new UserRepository(db);
                IGuestRepository guests = new GuestRepository(db);

                if (users.LoginExists(user.Login))
                {
                    error = "Пользователь с таким логином уже существует.";
                    return false;
                }

                // Телефон не должен принадлежать другому аккаунту.
                var phoneTaken = users.GetAll().Any(u => SamePhone(u.Phone, phone))
                    || guests.GetLinkedGuests().Any(g => SamePhone(g.Phone, phone));
                if (phoneTaken)
                {
                    error = "Этот номер телефона уже привязан к аккаунту.";
                    return false;
                }

                // Пользователь и его карточка гостя создаются в одной транзакции.
                using (var transaction = db.Database.BeginTransaction())
                {
                    users.Add(user);
                    db.SaveChanges();

                    var card = guests.GetUnlinkedGuests()
                        .FirstOrDefault(g => SamePhone(g.Phone, phone));

                    if (card != null)
                    {
                        card.UserId = user.Id;
                    }
                    else
                    {
                        guests.Add(new Guest
                        {
                            FullName = user.FullName,
                            Phone = phone,
                            UserId = user.Id
                        });
                    }

                    db.SaveChanges();
                    transaction.Commit();
                }

                return true;
            }
        }
    }
}
