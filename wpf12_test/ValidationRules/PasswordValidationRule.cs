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
    public class PasswordValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string password = value as string;

            if (string.IsNullOrWhiteSpace(password))
                return new ValidationResult(false, "Пароль не может быть пустым");

            if (password.Length < 8)
                return new ValidationResult(false, "Пароль должен содержать не менее 8 символов");

            if (!Regex.IsMatch(password, "[a-z]"))
                return new ValidationResult(false, "Пароль должен содержать хотя бы одну строчную букву");

            if (!Regex.IsMatch(password, "[A-Z]"))
                return new ValidationResult(false, "Пароль должен содержать хотя бы одну заглавную букву");

            if (!Regex.IsMatch(password, @"\d"))
                return new ValidationResult(false, "Пароль должен содержать хотя бы одну цифру");

            if (!Regex.IsMatch(password, @"[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]"))
                return new ValidationResult(false, "Пароль должен содержать хотя бы один специальный символ");

            return ValidationResult.ValidResult;
        }
    }
}
