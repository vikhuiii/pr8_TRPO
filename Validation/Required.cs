using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Controls;

namespace pr8.Validation
{
    public class Required:ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();
            if (string.IsNullOrEmpty(input)) return new ValidationResult(false, "Поле обязательно для заполнения");
            return ValidationResult.ValidResult;
        }
    }
}
