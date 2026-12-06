using System;
using System.Collections.Generic;
using System.Text;

namespace AsesoriasCore.DTOs
{
    public class InscripcionDTO
    {
        public int Id { get; set; }//Id de la inscripción
        public int IdAsesoria { get; set; }
        public string? Materia { get; set; }
        public string? Tutor { get; set; }
        public int NumeroAlumnos { get; set; }//8 alumnos inscritos
        public int Cupo { get; set; }//10 cupos totales
        public DateOnly? Fecha { get; set; }
        public byte? Hora { get; set; }
        public string? Lugar { get; set; }
        public string? EstadoAsesoria { get; set; }//Publicada, Llena, Realizada, Cancelada
        public string? EstadoInscripcion { get; set; }//Pendiente, Aceptada, Rechazada, Cancelada, CanceladaPorTutor
    }

    public class AlumnosInscritosDTO
    {
        public int Id { get; set; }//Id de la INSCRIPCIÓN (es el que se usa para aceptar / rechazar)
        public int IdAlumno { get; set; }
        public string? Nombre { get; set; }
        public string? Matricula { get; set; }
        public string? EstadoInscripcion { get; set; }
    }
    public class DetallesInscripcionDTO : InscripcionDTO
    {
        public string? Lugar { get; set; }
        public string? Descripcion { get; set; }
    }
}
