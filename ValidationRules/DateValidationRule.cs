using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace _7.ValidationRules
{
    public class DateValidationRule : ValidationRule
    {
        public string FieldName { get; set; } = "Дата";
        public bool AllowFutureDates { get; set; } = false;
        public int MinAge { get; set; } = 0;
        public int MaxAge { get; set; } = 150;

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
                return new ValidationResult(false, $"{FieldName} обязательна для заполнения");

            if (!DateTime.TryParse(input, out DateTime date))
                return new ValidationResult(false, $"Неверный формат {FieldName.ToLower()}");

            if (!AllowFutureDates && date > DateTime.Today)
                return new ValidationResult(false, $"{FieldName} не может быть в будущем");

            
            var age = DateTime.Today.Year - date.Year;
            if (date > DateTime.Today.AddYears(-age)) age--;

            if (age < MinAge)
                return new ValidationResult(false, $"{FieldName}: возраст не может быть меньше {MinAge} лет");

            if (age > MaxAge)
                return new ValidationResult(false, $"{FieldName}: возраст не может быть больше {MaxAge} лет");

            return ValidationResult.ValidResult;
        }
    }
}