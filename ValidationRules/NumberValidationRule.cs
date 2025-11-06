using System.Globalization;
using System.Windows.Controls;

namespace _7.ValidationRules
{
    public class NumberValidationRule : ValidationRule
    {
        public string FieldName { get; set; } = "Поле";
        public int MinValue { get; set; } = 1;
        public int MaxValue { get; set; } = int.MaxValue;

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
                return new ValidationResult(false, $"{FieldName} обязательно для заполнения");

            if (!int.TryParse(input, out int number))
                return new ValidationResult(false, $"{FieldName} должно быть целым числом");

            if (number < MinValue)
                return new ValidationResult(false, $"{FieldName} должно быть не меньше {MinValue}");

            if (number > MaxValue)
                return new ValidationResult(false, $"{FieldName} должно быть не больше {MaxValue}");

            return ValidationResult.ValidResult;
        }
    }
}