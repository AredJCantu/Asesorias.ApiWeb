using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Asesorias.Maui.Converters
{
    public class TimeStringToIntConverter : IValueConverter
    {
        // Convierte de Int (DTO) a String (Picker)
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int hour) return $"{hour:00}:00";
            return null;
        }

        // Convierte de String (Picker) a Int (DTO)
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string timeStr)
            {
                var parts = timeStr.Split(':');
                if (parts.Length > 0 && int.TryParse(parts[0], out int hour))
                    return hour;
            }
            return null;
        }
    }
}
