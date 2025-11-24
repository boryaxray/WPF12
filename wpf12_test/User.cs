using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace wpf12_test
{
    public class User : ObservableObject, IDataErrorInfo
    {
        private int _id;
        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        private string _login;
        public string Login
        {
            get => _login;
            set => SetProperty(ref _login, value);
        }

        private string _name;
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        private string _email;
        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        private string _password;
        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        private DateTime _createdAt;
        public DateTime CreatedAt
        {
            get => _createdAt;
            set => SetProperty(ref _createdAt, value);
        }

        public string Error => null;

        public string this[string columnName]
        {
            get
            {
                string error = string.Empty;

                switch (columnName)
                {
                    case nameof(Login):
                        error = ValidateLogin();
                        break;

                    case nameof(Name):
                        error = ValidateName();
                        break;

                    case nameof(Email):
                        error = ValidateEmail();
                        break;

                    case nameof(Password):
                        error = ValidatePassword();
                        break;

                    case nameof(CreatedAt):
                        error = ValidateCreatedAt();
                        break;
                }

                return error;
            }
        }

        private string ValidateLogin()
        {
            if (string.IsNullOrWhiteSpace(Login))
                return "Логин не может быть пустым";

            if (Login.Length < 5)
                return "Логин должен содержать не менее 5 символов";

            if (!Regex.IsMatch(Login, @"^[a-zA-Z0-9_]+$"))
                return "Логин может содержать только буквы, цифры и символ подчеркивания";

            return string.Empty;
        }

        private string ValidateName()
        {
            if (string.IsNullOrWhiteSpace(Name))
                return "Имя не может быть пустым";

            if (Name.Length < 2)
                return "Имя должно содержать не менее 2 символов";

            return string.Empty;
        }

        private string ValidateEmail()
        {
            if (string.IsNullOrWhiteSpace(Email))
                return "Email не может быть пустым";

            if (!Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return "Некорректный формат email";

            return string.Empty;
        }

        private string ValidatePassword()
        {
            if (string.IsNullOrWhiteSpace(Password))
                return "Пароль не может быть пустым";

            if (Password.Length < 8)
                return "Пароль должен содержать не менее 8 символов";

            if (!Regex.IsMatch(Password, "[a-z]"))
                return "Пароль должен содержать хотя бы одну строчную букву";

            if (!Regex.IsMatch(Password, "[A-Z]"))
                return "Пароль должен содержать хотя бы одну заглавную букву";

            if (!Regex.IsMatch(Password, @"\d"))
                return "Пароль должен содержать хотя бы одну цифру";

            if (!Regex.IsMatch(Password, @"[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]"))
                return "Пароль должен содержать хотя бы один специальный символ";

            return string.Empty;
        }

        private string ValidateCreatedAt()
        {
            if (CreatedAt > DateTime.Now)
                return "Дата создания не может быть в будущем";

            return string.Empty;
        }

        public bool IsValid()
        {
            return string.IsNullOrEmpty(ValidateLogin()) &&
                   string.IsNullOrEmpty(ValidateName()) &&
                   string.IsNullOrEmpty(ValidateEmail()) &&
                   string.IsNullOrEmpty(ValidatePassword()) &&
                   string.IsNullOrEmpty(ValidateCreatedAt());
        }
    }
}
