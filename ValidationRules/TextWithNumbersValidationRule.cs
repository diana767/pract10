using System.Globalization;
using System.Linq;
using System.Windows.Controls;

namespace _7.ValidationRules
{
    public class TextWithNumbersValidationRule : ValidationRule
    {
        public string FieldName { get; set; } = "Поле";
        public bool AllowSpaces { get; set; } = true;
        public bool AllowPunctuation { get; set; } = true;

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
                return new ValidationResult(false, $"{FieldName} обязательно для заполнения");

          
            bool isValid = input.All(c =>
                char.IsLetterOrDigit(c) ||
                (AllowSpaces && char.IsWhiteSpace(c)) ||
                (AllowPunctuation && (c == '-' || c == '.' || c == ',' || c == '!' || c == '?'))
            );

            if (!isValid)
            {
                return new ValidationResult(false,
                    $"{FieldName} должно содержать только буквы, цифры{(AllowSpaces ? ", пробелы" : "")}{(AllowPunctuation ? " и знаки препинания" : "")}");
            }

            return ValidationResult.ValidResult;
        }
    }
}