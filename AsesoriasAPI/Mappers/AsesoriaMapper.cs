using AsesoriasAPI.Models.Entities;
using AsesoriasCore.Common;
using AsesoriasCore.DTOs;

namespace AsesoriasAPI.Mappers;

public static class AsesoriaMapper
{
    public static AsesoriaDTO ToDTO(this Asesoria entity, int userId)
    {
        return Base<AsesoriaDTO>(entity, userId);
    }

    //detalle de la asesoria cambia segun qn la consulta 
    public static DetallesAsesoriaDTO ToDetallesDTO(this Asesoria entity, int userId)
    {
        if (entity.IdTutor == userId)
        {
            return entity.ToDetallesTutorDTO(userId);
        }

        var dto = Base<DetallesAsesoriaDTO>(entity, userId);
        dto.Descripcion = entity.Descripcion;
        dto.Lugar = entity.Lugar;

        // si el alumno ya pidió lugar, se agrega su solicitud
        var mia = entity.Inscripcion.FirstOrDefault(i => i.IdAlumno == userId);
        if (mia is not null)
        {
            dto.MiInscripcion = new MiInscripcionDTO
            {
                Id = mia.Id,
                EstadoInscripcion = mia.Estado
            };
        }

        return dto;
    }

    public static DetallesAsesoriaTutorDTO ToDetallesTutorDTO(this Asesoria entity, int userId)
    {
        var dto = Base<DetallesAsesoriaTutorDTO>(entity, userId);
        dto.Descripcion = entity.Descripcion;
        dto.Lugar = entity.Lugar;

        // Todos los alumnos con inscripcion pendiente o aceptada.
        dto.ListaAlumnos = entity.Inscripcion
            .Where(i => i.Estado == EstadoInscripcion.Pendiente || i.Estado == EstadoInscripcion.Aceptada)
            .OrderBy(i => i.Id)
            .Select(i => i.ToAlumnoInscritoDTO())
            .ToList();

        return dto;
    }

    public static Asesoria ToEntity(this CreateEditAsesoriaDTO dto)
    {
        return new Asesoria
        {
            //Materia = CatalogoMaterias.Normalizar(dto.Materia)!,
            Materia = dto.Materia,
            Fecha = dto.Fecha!.Value,
            Hora = dto.Hora!.Value,
            Lugar = dto.Lugar!.Trim(),
            Cupo = dto.Cupo,
            Descripcion = dto.Descripcion!.Trim(),
            Estado = EstadoAsesoria.Publicada
        };
    }

    public static void UpdateEntity(this CreateEditAsesoriaDTO dto, Asesoria entity)
    {
        entity.Materia = CatalogoMaterias.Normalizar(dto.Materia)!;
        entity.Fecha = dto.Fecha!.Value;
        entity.Hora = dto.Hora!.Value;
        entity.Lugar = dto.Lugar!.Trim();
        entity.Cupo = dto.Cupo;
        entity.Descripcion = dto.Descripcion!.Trim();
    }

    private static T Base<T>(Asesoria entity, int userId) where T : AsesoriaDTO, new()
    {
        return new T
        {
            Id = entity.Id,
            Materia = entity.Materia,
            Tutor = entity.IdTutorNavigation.Nombre,
            // cuenta solo los aceptados
            NumeroAlumnos = entity.Inscripcion.Count(i => i.Estado == EstadoInscripcion.Aceptada),
            Cupo = entity.Cupo,
            Fecha = entity.Fecha,
            Hora = (byte)entity.Hora,
            Estado = entity.Estado,
            // dice si soy el tutor, si ya pedí lugar o si no tengo relación
            Relacion = entity.IdTutor == userId
                ? Relacion.Oferente
                : entity.Inscripcion.Any(i => i.IdAlumno == userId)
                    ? Relacion.Solicitante
                    : Relacion.Ninguna
        };
    }
}
