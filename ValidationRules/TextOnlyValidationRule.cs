using System.Globalization;
using System.Linq;
using System.Windows.Controls;

namespace _7.ValidationRules
{
    public class TextOnlyValidationRule : ValidationRule
    {
        public string FieldName { get; set; } = "Поле";
        public bool AllowSpaces { get; set; } = true;
        public bool AllowHyphens { get; set; } = true;

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
                return new ValidationResult(false, $"{FieldName} обязательно для заполнения");

           
            bool isValid = input.All(c =>
                char.IsLetter(c) ||
                (AllowSpaces && char.IsWhiteSpace(c)) ||
                (AllowHyphens && c == '-')
            );

            if (!isValid)
            {
                var allowedSymbols = "";
                if (AllowSpaces) allowedSymbols += "пробелы, ";
                if (AllowHyphens) allowedSymbols += "дефисы, ";
                allowedSymbols = allowedSymbols.TrimEnd(',', ' ');

                return new ValidationResult(false,
                    $"{FieldName} должно содержать только буквы{(allowedSymbols != "" ? $" и {allowedSymbols}" : "")}");
            }

          
            if (input.Length < 2)
                return new ValidationResult(false, $"{FieldName} должно содержать минимум 2 символа");

            return ValidationResult.ValidResult;
        }
    }
}