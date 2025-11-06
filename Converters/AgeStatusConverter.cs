using System;
using System.Globalization;
using System.Windows.Data;

namespace _7.Converters
{
    public class AgeStatusConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || string.IsNullOrEmpty(value.ToString()))
                return "Неизвестно";

            if (DateTime.TryParse(value.ToString(), out DateTime birthDate))
            {
                var today = DateTime.Today;
                var age = today.Year - birthDate.Year;
                if (birthDate > today.AddYears(-age)) age--;

                return age >= 18 ? "Совершеннолетний" : "Несовершеннолетний";
            }

            return "Ошибка даты";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}