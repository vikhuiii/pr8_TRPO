using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Controls;

namespace pr8.Validation
{
    public class Date:ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value is DateTime date && date.Date > DateTime.Today ) return new ValidationResult(false, "Дата не может быть из будущего");
            if (value == null) return new ValidationResult(false, "Выберите дату");
            return ValidationResult.ValidResult;
        }
    }
}
