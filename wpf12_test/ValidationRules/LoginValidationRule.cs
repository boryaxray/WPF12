using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace wpf12_test.ValidationRules
{
    public class LoginValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string login = value as string;

            if (string.IsNullOrWhiteSpace(login))
                return new ValidationResult(false, "Логин не может быть пустым");

            if (login.Length < 5)
                return new ValidationResult(false, "Логин должен содержать не менее 5 символов");

            if (!Regex.IsMatch(login, @"^[a-zA-Z0-9_]+$"))
                return new ValidationResult(false, "Логин может содержать только буквы, цифры и символ подчеркивания");

            return ValidationResult.ValidResult;
        }
    }
}
