using AsesoriasCore.DTOs;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Asesorias.Maui.Converters
{
    public class EstadoCupoConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Verificamos que el valor sea de nuestro DTO
            if (value is DetallesAsesoriaDTO asesoria)
            {
                int disponibles = asesoria.Cupo - asesoria.NumeroAlumnos;

                if (disponibles <= 0) return "Llena";
                if (disponibles <= 3) return "Casi llena";
                if (disponibles >= 5) return "Disponible";

                return "Disponible"; // Por si quedan exactamente 4
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    // 1. Convierte el DTO al texto "8/10 cupos"
    public class CuposTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DetallesAsesoriaDTO asesoria)
                return $"{asesoria.NumeroAlumnos}/{asesoria.Cupo} cupos";
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    // 2. Convierte el DTO a un valor de 0.0 a 1.0 para la ProgressBar
    public class ProgresoConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DetallesAsesoriaDTO asesoria && asesoria.Cupo > 0)
                return (double)asesoria.NumeroAlumnos / asesoria.Cupo;
            return 0.0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
