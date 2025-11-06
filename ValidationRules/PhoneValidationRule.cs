using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace _7.ValidationRules
{
    public class PhoneValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
                return new ValidationResult(false, "Телефон обязателен для заполнения");

            var cleanPhone = input.StartsWith("+")
                ? "+" + new string(input.Substring(1).Where(char.IsDigit).ToArray())
                : new string(input.Where(char.IsDigit).ToArray());

           
            if (cleanPhone.StartsWith("+7"))
            {
                if (cleanPhone.Length != 12)
                    return new ValidationResult(false, "Телефон в формате +7 должен содержать 11 цифр после +");
            }
           
            else if (cleanPhone.StartsWith("7") || cleanPhone.StartsWith("8"))
            {
                if (cleanPhone.Length != 11)
                    return new ValidationResult(false, "Телефон должен содержать 11 цифр");
            }
            else
            {
                return new ValidationResult(false, "Телефон должен начинаться с +7, 7 или 8");
            }

            return ValidationResult.ValidResult;
        }
    }
}