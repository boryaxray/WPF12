using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace wpf12_test.ValidationRules
{
    public class DateValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value is DateTime date)
            {
                if (date > DateTime.Now)
                    return new ValidationResult(false, "Дата создания не может быть в будущем");
            }
            else
            {
                return new ValidationResult(false, "Некорректная дата");
            }

            return ValidationResult.ValidResult;
        }
    }
}
