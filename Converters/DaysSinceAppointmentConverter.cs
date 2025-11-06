using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace _7.Converters
{
    public class DaysSinceAppointmentConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var histories = value as List<AppointmentHistory>;

            if (histories == null || histories.Count == 0)
                return "Первый прием в клинике";

            var lastAppointment = histories
                .Where(a => DateTime.TryParse(a.Date, out _))
                .OrderByDescending(a => DateTime.Parse(a.Date))
                .FirstOrDefault();

            if (lastAppointment != null && DateTime.TryParse(lastAppointment.Date, out DateTime lastDate))
            {
                var days = (DateTime.Today - lastDate).Days;
                return $"Прошло дней с последнего приема: {days}";
            }

            return "Первый прием в клинике";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}