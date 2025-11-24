using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace wpf12_test.ValidationRules
{
    public class NameValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string name = value as string;

            if (string.IsNullOrWhiteSpace(name))
                return new ValidationResult(false, "Имя не может быть пустым");

            if (name.Length < 2)
                return new ValidationResult(false, "Имя должно содержать не менее 2 символов");

            return ValidationResult.ValidResult;
        }
    }
}
