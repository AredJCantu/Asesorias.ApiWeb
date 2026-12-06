using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Asesorias.Maui.Converters
{
    public class DateOnlyConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateOnly date) return date.ToDateTime(TimeOnly.MinValue);
            return DateTime.Now;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime dateTime) return DateOnly.FromDateTime(dateTime);
            return null;
        }
    }
}
