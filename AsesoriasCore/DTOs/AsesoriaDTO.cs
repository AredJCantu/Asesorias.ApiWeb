using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace AsesoriasCore.DTOs
{
    public class AsesoriaDTO
    {
        public int Id { get; set; }
        public string? Materia { get; set; }
        public string? Tutor { get; set; }
        public int NumeroAlumnos { get; set; }//8 alumnos inscritos (solo ACEPTADOS)
        public int Cupo { get; set; }//10 cupos totales
        public DateOnly? Fecha { get; set; }
        public byte? Hora { get; set; }
        public string? Estado { get; set; } //Publicada, Llena, Realizada, Cancelada
        public string? Relacion { get; set; } //Oferente, Solicitante o Ninguna (relación de quien consulta)
    }

    public class DetallesAsesoriaDTO : AsesoriaDTO
    {
        public string? Descripcion { get; set; }
        public string? Lugar { get; set; }

        public MiInscripcionDTO? MiInscripcion { get; set; }
    }

    public class MiInscripcionDTO
    {
        public int Id { get; set; }
        public string? EstadoInscripcion { get; set; }
    }

    public class ValidarHorarioDTO
    {
        public int UserId { get; set; }
        public DateOnly Fecha { get; set; }
        public int Hora { get; set; }
        public int ExcluirAsesoriaId { get; set; }
    }


    public class CreateEditAsesoriaDTO
    {

        public string? Materia { get; set; }
        public DateOnly? Fecha { get; set; }
        public int? Hora { get; set; }
        public string? Lugar { get; set; }
        public int Cupo { get; set; }
        public string? Descripcion { get; set; }
    }


    public class DetallesAsesoriaTutorDTO : DetallesAsesoriaDTO
    {
        public List<AlumnosInscritosDTO>? ListaAlumnos { get; set; } = new();//Todos los alumnos con inscripciones con estado = pendiente o estado = aceptado
    }

}
