using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Controls;

namespace pr8.Validation
{
    public class Number:ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();
            if (!int.TryParse(input, out int num) || num <= 0) return new ValidationResult(false, "Введите целое положительное число");
            return ValidationResult.ValidResult;
        }
    }
}
