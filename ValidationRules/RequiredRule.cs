using System.Globalization;
using System.Windows.Controls;

namespace _7.ValidationRules
{
    public class RequiredRule : ValidationRule
    {
        public string FieldName { get; set; } = "Поле";
        public string ErrorMessage { get; set; }
        public int MinLength { get; set; } = 1;

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
            {
                var message = string.IsNullOrEmpty(ErrorMessage)
                    ? $"{FieldName} обязательно для заполнения"
                    : ErrorMessage;
                return new ValidationResult(false, message);
            }

            if (input.Length < MinLength)
            {
                return new ValidationResult(false,
                    $"{FieldName} должно содержать минимум {MinLength} символов");
            }

            return ValidationResult.ValidResult;
        }
    }
}