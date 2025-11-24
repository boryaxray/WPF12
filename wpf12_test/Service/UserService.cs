using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using wpf12_test.Data;

namespace wpf12_test.Service
{
    public class UserService
    {
        private readonly AppDbContext1 _db = BaseDbService.Instance.Context;
        public ObservableCollection<User> Users { get; set; } = new();

        public UserService()
        {
            GetAll();
        }

        public (bool success, string error) Add(User user)
        {
            // Проверка уникальности логина (независимо от регистра)
            if (_db.Users.Any(u => u.Login.ToLower() == user.Login.ToLower()))
                return (false, "Пользователь с таким логином уже существует");

            // Проверка уникальности email
            if (_db.Users.Any(u => u.Email.ToLower() == user.Email.ToLower()))
                return (false, "Пользователь с таким email уже существует");

            var _user = new User
            {
                Login = user.Login.Trim(),
                Name = user.Name.Trim(),
                Email = user.Email.Trim().ToLower(),
                Password = user.Password,
                CreatedAt = DateTime.Now
            };

            _db.Add<User>(_user);
            Commit();

            // Автоматически добавляем в коллекцию
            Users.Add(_user);
            return (true, "Пользователь успешно добавлен");
        }

        public (bool success, string error) Update(User user)
        {
            // Проверка уникальности логина (исключая текущего пользователя)
            if (_db.Users.Any(u => u.Id != user.Id && u.Login.ToLower() == user.Login.ToLower()))
                return (false, "Пользователь с таким логином уже существует");

            // Проверка уникальности email (исключая текущего пользователя)
            if (_db.Users.Any(u => u.Id != user.Id && u.Email.ToLower() == user.Email.ToLower()))
                return (false, "Пользователь с таким email уже существует");

            var existingUser = _db.Users.FirstOrDefault(u => u.Id == user.Id);
            if (existingUser == null)
                return (false, "Пользователь не найден");

            // Обновляем данные
            existingUser.Login = user.Login.Trim();
            existingUser.Name = user.Name.Trim();
            existingUser.Email = user.Email.Trim().ToLower();
            existingUser.Password = user.Password;

            Commit();

            // Находим и обновляем пользователя в коллекции
            var userInCollection = Users.FirstOrDefault(u => u.Id == user.Id);
            if (userInCollection != null)
            {
                var index = Users.IndexOf(userInCollection);
                Users[index] = existingUser;
            }

            return (true, "Пользователь успешно обновлен");
        }

        public (bool success, string error) Remove(User user)
        {
            if (user == null)
                return (false, "Пользователь не выбран");

            _db.Remove<User>(user);
            if (Commit() > 0)
            {
                // Автоматически удаляем из коллекции
                if (Users.Contains(user))
                    Users.Remove(user);

                return (true, "Пользователь успешно удален");
            }
            return (false, "Не удалось удалить пользователя");
        }

        public int Commit() => _db.SaveChanges();

        public void GetAll()
        {
            var users = _db.Users.OrderBy(u => u.Login).ToList();
            Users.Clear();
            foreach (var user in users)
            {
                Users.Add(user);
            }
        }
    }
}
