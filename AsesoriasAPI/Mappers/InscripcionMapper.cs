using AsesoriasAPI.Models.Entities;
using AsesoriasCore.Common;
using AsesoriasCore.DTOs;

namespace AsesoriasAPI.Mappers;

public static class InscripcionMapper
{

    public static InscripcionDTO ToDTO(this Inscripcion entity)
    {
        var asesoria = entity.IdAsesoriaNavigation;

        return new InscripcionDTO
        {
            Id = entity.Id,
            IdAsesoria = entity.IdAsesoria,
            Materia = asesoria.Materia,
            Tutor = asesoria.IdTutorNavigation.Nombre,
            NumeroAlumnos = asesoria.Inscripcion.Count(i => i.Estado == EstadoInscripcion.Aceptada),
            Cupo = asesoria.Cupo,
            Fecha = asesoria.Fecha,
            Hora = (byte)asesoria.Hora,
            Lugar = asesoria.Lugar,
            EstadoAsesoria = asesoria.Estado,
            EstadoInscripcion = entity.Estado
        };
    }


    public static AlumnosInscritosDTO ToAlumnoInscritoDTO(this Inscripcion entity)
    {
        return new AlumnosInscritosDTO
        {
            Id = entity.Id,
            IdAlumno = entity.IdAlumno,
            Nombre = entity.IdAlumnoNavigation.Nombre,
            Matricula = entity.IdAlumnoNavigation.Matricula,
            EstadoInscripcion = entity.Estado
        };
    }
    public static DetallesInscripcionDTO ToDetallesDTO(this Inscripcion entity)
    {
        if (entity == null) return null;

        var asesoria = entity.IdAsesoriaNavigation;

        return new DetallesInscripcionDTO
        {
            Id = entity.Id,
            Materia = asesoria?.Materia, // Si Materia es una entidad, usa asesoria.Materia?.Nombre
            Tutor = asesoria?.IdTutorNavigation?.Nombre, // Ajusta según cómo tengas la relación con el tutor
            NumeroAlumnos = asesoria?.Inscripcion?.Count(i => i.Estado == EstadoInscripcion.Aceptada) ?? 0,
            Cupo = asesoria?.Cupo ?? 0,
            Fecha = asesoria?.Fecha,
            Hora = (byte?)(asesoria?.Hora),
            EstadoInscripcion = entity.Estado.ToString(),

            // Los campos nuevos que agregamos:
            Lugar = asesoria?.Lugar,
            Descripcion = asesoria?.Descripcion
        };
    }
}