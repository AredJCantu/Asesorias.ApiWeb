using AsesoriasCore.DTOs;
using System.Globalization;

namespace Asesorias.Maui.Converters
{
    public class EstadoCupoConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is AsesoriaDTO a)
            {
                int disponibles = a.Cupo - a.NumeroAlumnos;
                if (disponibles <= 0) return "Llena";
                if (disponibles <= 3) return "Casi llena";
            }
            return "Disponible";
        }
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotImplementedException();
    }

    public class CuposTextConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is AsesoriaDTO a) return $"{a.NumeroAlumnos}/{a.Cupo} cupos";
            return string.Empty;
        }
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotImplementedException();
    }

    public class ProgresoConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is AsesoriaDTO a && a.Cupo > 0) return (double)a.NumeroAlumnos / a.Cupo;
            if (value is InscripcionDTO i && i.Cupo > 0) return (double)i.NumeroAlumnos / i.Cupo;
            return 0.0;
        }
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}