using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Controls;

namespace pr8.Validation
{
    public class MinLength:ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();
            if (input.Length < 3) return new ValidationResult(false, "Минимум 3 символа");
            return ValidationResult.ValidResult;
        }
    }
}
