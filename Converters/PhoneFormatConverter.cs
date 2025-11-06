using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace _7.Converters
{
    public class PhoneFormatConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
                return "Не указан";

           
            var cleanPhone = new string(input.Where(char.IsDigit).ToArray());

            if (cleanPhone.Length == 11 && cleanPhone.StartsWith("7"))
            {
                return $"+7 ({cleanPhone.Substring(1, 3)}) {cleanPhone.Substring(4, 3)}-{cleanPhone.Substring(7, 2)}-{cleanPhone.Substring(9, 2)}";
            }
            if (cleanPhone.Length == 11 && cleanPhone.StartsWith("8"))
            {
                return $"8 ({cleanPhone.Substring(1, 3)}) {cleanPhone.Substring(4, 3)}-{cleanPhone.Substring(7, 2)}-{cleanPhone.Substring(9, 2)}";
            }

            return input; 
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
           
            var input = (value ?? "").ToString();
            return new string(input.Where(char.IsDigit).ToArray());
        }
    }
}