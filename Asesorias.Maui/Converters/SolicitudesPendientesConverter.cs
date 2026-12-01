using AsesoriasCore.DTOs;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Asesorias.Maui.Converters
{
    public class SolicitudesPendientesConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DetallesAsesoriaTutorDTO asesoria)
            {
                int pendientes = asesoria.ListaAlumnos?.Count(x => x.EstadoInscripcion == "Pendiente") ?? 0;
                if (pendientes > 0)
                    return $"⚠️ {pendientes} solicitudes pendientes";
            }
            return string.Empty;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}
